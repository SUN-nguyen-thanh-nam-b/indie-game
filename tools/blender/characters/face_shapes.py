"""Shape keys that let a face live (LivingFace.cs plays them): lids, brows, mouth, and eyes that turn.

Lids, brows and mouth come from MPFB's expression targets (CC0), measured on the full basemesh and carried over to the lighter
meshes that go into the game.
"""
import math
import os
import statistics

from mathutils import Matrix, Vector
from mathutils.bvhtree import BVHTree
from mathutils.geometry import barycentric_transform

import face_fit
import mpfb_api
from face_textures import MOUTH, TEETH

# shape: MPFB's expression units and how much of each
SKIN_SHAPES = {
    "Blink": (("eye-left-closure", 1.0), ("eye-right-closure", 1.0)),
    "Open": (("mouth-open", 0.42), ("mouth-part-later", 0.25)),
    "Wide": (("mouth-open", 0.16), ("mouth-part-later", 0.45), ("mouth-retraction", 0.55)),
    "Round": (("mouth-open", 0.24), ("mouth-pursing", 0.5), ("mouth-protusion", 0.35)),
    "BrowsUp": (("eyebrows-left-up", 0.75), ("eyebrows-right-up", 0.75), ("eyebrows-left-inner-up", 0.25), ("eyebrows-right-inner-up", 0.25)),
}
FOLLOWS = {"Skin": tuple(SKIN_SHAPES), "Eyelashes": ("Blink",), "Eyebrows": ("BrowsUp",)}
# degrees about the up axis and the axis to the side
LOOKS = {"LookLeft": (18, 0), "LookRight": (-18, 0), "LookUp": (0, 10), "LookDown": (0, -12)}
STILL = 0.00005
ON_SKIN = 0.002
CORNER = 0.0005
AWAY = 0.35  # a face of the lips that hardly looks ahead belongs to the mouth
BEHIND_LIPS = 0.004
TEETH_HEIGHTS, BEFORE_CURTAIN = (0.008, 0.001), 0.002
OVER_LINE = 0.0005  # the teeth end this far over the line where the lips meet, or they would show between closed lips
CURTAIN = ((0.008, 0), (-0.006, 0), (-0.022, 0))  # rows: height over the middle of the lips, how far forward
CHEEK, UNDER_CHEEK = 1.2, 0.0008  # half mouths from the middle; how deep under the skin, close enough to move with it


def offsets(person, race, shape):
    """How far every vertex of the basemesh moves."""
    mesh, target = person.basemesh, mpfb_api.service("targetservice", "TargetService")
    root = mpfb_api.service("locationservice", "LocationService").get_mpfb_data("targets")
    total = [Vector() for _ in mesh.data.vertices]
    for name, weight in SKIN_SHAPES[shape]:
        key = target.load_target(mesh, os.path.join(root, "expression", "units", race, name + ".target.gz"), weight=0.0)
        for index, point in enumerate(key.data):
            total[index] += (point.co - mesh.data.vertices[index].co) * weight
        mesh.shape_key_clear()
    return total


def carry(person, made, moves, shape, fitted):
    """The same movement on another mesh that lies on the skin."""
    source = person.basemesh
    tree, faces = skin_tree(person)
    key = made.shape_key_add(name=shape, from_mix=False)
    key.value = 0.0
    teeth = {loop.vertex_index for loop, spot in zip(made.data.loops, made.data.uv_layers.active.data) if (spot.uv - Vector(TEETH)).length < CORNER}
    for vertex in made.data.vertices:
        spot, _, face, away = tree.find_nearest(vertex.co)
        if made.name == "Skin" and (away > ON_SKIN or fitted and vertex.index in teeth):
            continue
        if made.name == "Skin" and fitted:  # the lip that faces the same way, not the one that lies against it
            spot, _, face, _ = min(tree.find_nearest_range(vertex.co, away + ON_SKIN), key=lambda near: near[3] - near[1].dot(vertex.normal) * ON_SKIN)
        a, b, c = faces[face]
        corners = [source.data.vertices[i].co for i in (a, b, c)]
        move = barycentric_transform(spot, *corners, moves[a], moves[b], moves[c])
        if move.length > STILL:
            key.data[vertex.index].co = vertex.co + move


def skin_tree(person):
    source = person.basemesh
    body = source.vertex_groups["body"].index
    skin = {v.index for v in source.data.vertices if any(g.group == body for g in v.groups)}
    faces = [tuple(t.vertices) for t in triangles(source.data) if skin.issuperset(t.vertices)]
    return BVHTree.FromPolygons([v.co for v in source.data.vertices], faces), faces


def triangles(data):
    data.calc_loop_triangles()
    return data.loop_triangles


def turn_eyes(eyes):
    """Each eyeball turns about its own middle. People face -Y here, so their left is +X."""
    halves = {side: [v.index for v in eyes.data.vertices if v.co.x * side > 0] for side in (1, -1)}
    middles = {side: middle([eyes.data.vertices[i].co for i in spots]) for side, spots in halves.items()}
    for shape, (yaw, pitch) in LOOKS.items():
        key = eyes.shape_key_add(name=shape, from_mix=False)
        key.value = 0.0
        turned = Matrix.Rotation(math.radians(yaw), 3, "Z") @ Matrix.Rotation(math.radians(-pitch), 3, "X")
        for side, spots in halves.items():
            for index in spots:
                key.data[index].co = middles[side] + turned @ (eyes.data.vertices[index].co - middles[side])


def back_of_mouth(person, head):
    """MPFB's lips open onto nothing: a dark curtain behind them, bent like the lips and closed against the cheeks, and the
    edge of the upper teeth."""
    lips = lips_of(person)
    raised = max(0.0, shade_lip_edge(head, lips) - middle(lips).z + OVER_LINE - TEETH_HEIGHTS[1])
    bone = person.basemesh.vertex_groups["head"].index
    hang_curtain(person, head, bone, CURTAIN)
    hang_curtain(person, head, bone, [(z + raised, BEFORE_CURTAIN) for z in TEETH_HEIGHTS], (-0.7, -0.35, 0, 0.35, 0.7), TEETH)
    return head


def lips_of(person):
    group = person.basemesh.vertex_groups["lips"].index
    return [v.co for v in person.basemesh.data.vertices if any(g.group == group for g in v.groups)]


def hang_curtain(person, head, bone, rows, across=(-CHEEK, -1.1, -0.6, 0, 0.6, 1.1, CHEEK), paint=MOUTH, sunk=None):
    """sunk: how deep the ends lie, square to the skin; a cheek that slopes away needs that."""
    lips = lips_of(person)
    centre, half = middle(lips), max(v.x for v in lips)
    inner = max(v.y for v in lips if abs(v.x) < half * 0.2) + BEHIND_LIPS
    corner = max(v.y for v in lips) + BEHIND_LIPS
    skin = skin_tree(person)[0]

    def spot(x, z, forward):
        if abs(x) < CHEEK:
            return x * half, inner + (corner - inner) * x * x - forward, z
        cheek, normal, _, _ = skin.ray_cast(Vector((x * half, -1.0, z)), Vector((0, 1, 0)))
        return (x * half, cheek.y + UNDER_CHEEK, z) if sunk is None else cheek - normal * sunk
    hang(head, bone, [[spot(x, centre.z + z, forward) for x in across] for z, forward in rows], paint)


def shade_lip_edge(head, lips):
    """The lips' inner edge takes the colour of the mouth: shadows are too coarse to keep a torch from lighting it.
    Returns the height at which the lips meet."""
    layer = head.loops.layers.uv.active
    low, high = (Vector(f(p[i] for p in lips) for i in range(3)) for f in (min, max))
    edge = {v for e in head.edges if e.is_boundary for v in e.verts if all(low[i] <= v.co[i] <= high[i] for i in range(3))}
    corner_of_mouth = max(abs(v.co.x) for v in edge)
    inner = set(edge)
    head.normal_update()
    edge |= {v for corner in edge for face in corner.link_faces for v in face.verts}
    for face in {face for corner in edge for face in corner.link_faces}:
        if -face.normal.y < AWAY or abs(face.calc_center_median().x) > corner_of_mouth - CORNER:
            for loop in face.loops:
                loop[layer].uv = MOUTH
    return statistics.median(v.co.z for v in inner if abs(v.co.x) < corner_of_mouth / 2)


def hang(head, bone, rows, paint):
    """A strip of faces that moves with the head bone, all in one colour of the skin map."""
    deform, layer = head.verts.layers.deform.active, head.loops.layers.uv.active
    made = [[head.verts.new(spot) for spot in row] for row in rows]
    for vertex in (v for row in made for v in row):
        vertex[deform][bone] = 1.0
    for top, bottom in zip(made, made[1:]):
        for i in range(len(top) - 1):
            face = head.faces.new((top[i], bottom[i], bottom[i + 1], top[i + 1]))
            for loop in face.loops:
                loop[layer].uv = paint


def middle(points):
    low, high = (Vector(f(p[i] for p in points) for i in range(3)) for f in (min, max))
    return (low + high) / 2


def add(person, face, meshes):
    race = max(face["race"], key=face["race"].get)
    by_name = {mesh.name: mesh for mesh in meshes}
    fitted = "mouth" in face
    if fitted:
        for distance in ("", "Far"):
            face_fit.refit(person, by_name["Skin" + distance], face["mouth"], hang_curtain)
            face_fit.mend_palm(by_name["Hands" + distance], by_name["Hands"])
    for mesh in meshes:
        if mesh.name in (*FOLLOWS, "Eyes"):
            mesh.shape_key_add(name="Basis", from_mix=False)
    for shape in SKIN_SHAPES:
        moves = offsets(person, race, shape)
        for name, shapes in FOLLOWS.items():
            if shape in shapes:
                carry(person, by_name[name], moves, shape, fitted)
    turn_eyes(by_name["Eyes"])
