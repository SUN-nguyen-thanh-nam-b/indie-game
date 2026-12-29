"""Fits what the first face was made with to other faces: the back of the mouth, splinters in the skin, the left palm."""
import bmesh
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from mathutils.geometry import barycentric_transform

from face_textures import HANDS_MIRROR, MOUTH

SPLINTER, FLAT = 0.7, 0.8  # cosines
SAME = 0.0001
SUNK = 0.0013
TORN = 0.03
ROOF = (0.04, 0.07)  # metres behind the lips: the edge of MPFB's own mouth, which comes near the eyes


def painted(face, layer):
    return all((loop[layer].uv - Vector(MOUTH)).length < SAME for loop in face.loops)


def flatten_slivers(skin):
    """Collapsing leaves a splinter here and there that stands up from flat skin: a torch shows it as a black cut."""
    skin.normal_update()
    edges = set()
    for face in skin.faces:
        around = [other.normal for edge in face.edges for other in edge.link_faces if other is not face]
        if len(around) == 3 and all(n.dot(face.normal) < SPLINTER for n in around) and min(a.dot(b) for a in around for b in around) > FLAT:
            edges.add(min(face.edges, key=lambda edge: edge.calc_length()))
    bmesh.ops.collapse(skin, edges=list(edges), uvs=False)


def loose(skin, layer):
    """Every piece in the colour of the mouth that is not sewn to skin: the curtain, and scraps of sockets."""
    todo, found = set(skin.faces), []
    while todo:
        piece, stack = [], [todo.pop()]
        while stack:
            face = stack.pop()
            piece.append(face)
            near = {other for vertex in face.verts for other in vertex.link_faces} & todo
            todo -= near
            stack += near
        if all(painted(face, layer) for face in piece):
            found += piece
    return found


def mend_palm(hands, whole):
    """Part of the left palm lies on the head's piece of the skin map, and collapsing smears faces between the two. They take
    their places from the right hand, its mirror image. whole: the mesh with the most detail."""
    flip, spots = Vector((-1, 1, 1)), whole.data.uv_layers.active.data
    whole.data.calc_loop_triangles()
    right = [t for t in whole.data.loop_triangles if t.center.x < 0]
    corners = [[whole.data.vertices[i].co * flip for i in t.vertices] for t in right]
    places = [[Vector((HANDS_MIRROR - spots[i].uv.x, spots[i].uv.y, 0)) for i in t.loops] for t in right]
    tree = BVHTree.FromPolygons([co for three in corners for co in three], [(i, i + 1, i + 2) for i in range(0, 3 * len(right), 3)])
    layer = hands.data.uv_layers.active.data
    for face in (f for f in hands.data.polygons if f.center.x > 0):
        nearest = tree.find_nearest(face.center)[2]
        made = [barycentric_transform(hands.data.vertices[i].co, *corners[nearest], *places[nearest]).to_2d() for i in face.vertices]
        if any((layer[i].uv - uv).length > TORN for i, uv in zip(face.loop_indices, made)):
            for i, uv in zip(face.loop_indices, made):
                layer[i].uv = uv


def refit(person, made, rows, hang_curtain):
    """No splinters, and a new curtain behind the lips. rows: see CURTAIN in face_shapes.py."""
    skin = bmesh.new()
    skin.from_mesh(made.data)
    layer = skin.loops.layers.uv.active
    front = min(v.co.y for v in skin.verts if v.link_loops and (v.link_loops[0][layer].uv - Vector(MOUTH)).length < SAME)
    roof = [f for f in skin.faces if painted(f, layer) and ROOF[0] < f.calc_center_median().y - front < ROOF[1]]
    bmesh.ops.delete(skin, geom=list({*loose(skin, layer), *roof}), context="FACES")
    flatten_slivers(skin)
    hang_curtain(person, skin, made.vertex_groups["head"].index, rows, sunk=SUNK)
    skin.to_mesh(made.data)
    skin.free()
