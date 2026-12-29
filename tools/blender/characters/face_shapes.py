"""Shape keys that let a face live (LivingFace.cs plays them): lids, brows, mouth, and eyes that turn.

Lids, brows and mouth come from MPFB's expression targets (CC0), measured on the full basemesh and carried over to the lighter
meshes that go into the game.
"""
import math
import os

from mathutils import Matrix, Vector
from mathutils.bvhtree import BVHTree
from mathutils.geometry import barycentric_transform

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
BEHIND_LIPS = 0.004
TEETH_HEIGHTS, BEFORE_CURTAIN = (0.008, -0.0015), 0.002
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


def carry(person, made, moves, shape):
    """The same movement on another mesh that lies on the skin."""
    source = person.basemesh
    tree, faces = skin_tree(person)
    key = made.shape_key_add(name=shape, from_mix=False)
    key.value = 0.0
    for vertex in made.data.vertices:
        spot, _, face, away = tree.find_nearest(vertex.co)
        if made.name == "Skin" and away > ON_SKIN:
            continue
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
    group = person.basemesh.vertex_groups["lips"].index
    lips = [v.co for v in person.basemesh.data.vertices if any(g.group == group for g in v.groups)]
    centre, half = middle(lips), max(v.x for v in lips)
    inner = max(v.y for v in lips if abs(v.x) < half * 0.2) + BEHIND_LIPS
    corner = max(v.y for v in lips) + BEHIND_LIPS

    skin = skin_tree(person)[0]

    def spot(x, z, forward):
        if abs(x) < CHEEK:
            return x * half, inner + (corner - inner) * x * x - forward, z
        cheek = skin.ray_cast(Vector((x * half, -1.0, z)), Vector((0, 1, 0)))[0]
        return x * half, cheek.y + UNDER_CHEEK, z

    def curtain(across, heights, forward, paint):
        hang(person, head, [[spot(x, centre.z + z, forward) for x in across] for z in heights], paint)
    curtain((-CHEEK, -1.1, -0.6, 0, 0.6, 1.1, CHEEK), (0.008, -0.006, -0.022), 0, MOUTH)
    curtain((-0.7, -0.35, 0, 0.35, 0.7), TEETH_HEIGHTS, BEFORE_CURTAIN, TEETH)
    return head


def hang(person, head, rows, paint):
    """A strip of faces that moves with the head bone, all in one colour of the skin map."""
    deform, layer = head.verts.layers.deform.active, head.loops.layers.uv.active
    bone = person.basemesh.vertex_groups["head"].index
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
    for mesh in meshes:
        if mesh.name in (*FOLLOWS, "Eyes"):
            mesh.shape_key_add(name="Basis", from_mix=False)
    for shape in SKIN_SHAPES:
        moves = offsets(person, race, shape)
        for name, shapes in FOLLOWS.items():
            if shape in shapes:
                carry(person, by_name[name], moves, shape)
    turn_eyes(by_name["Eyes"])
