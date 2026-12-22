"""Wear colours for the HauntedLit shader (_WEAR_VERTEX), stored per face corner in the "Col" attribute.

R marks worn edges. A convex edge is sharp when it turns at least 60 degrees, or turns fast for the size of its faces
(a bevel strip, the side of a thin rod). Broad faces along a sharp edge are first inset by BAND, so R = 1 on the corners
that touch a sharp edge fades to 0 within BAND instead of spreading across the face.
G marks cavities: the share of short rays from a vertex that hit the model (corners, gaps, under trim).
"""
import math

import bmesh
import bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree

SHARP = math.radians(60)
CURVE = math.radians(3) / 0.001
BAND = 0.012
RAYS = 16
REACH = 0.12
LIFT = 0.002


def _width(face):
    longest = max(edge.calc_length() for edge in face.edges)
    return face.calc_area() / longest if longest > 0 else 0.0


def _sharp_edges(bm, soft=frozenset()):
    width = {face: _width(face) for face in bm.faces}
    sharp = set()
    for edge in bm.edges:
        if len(edge.link_faces) != 2 or any(f in soft for f in edge.link_faces):
            continue
        a, b = edge.link_faces
        angle = a.normal.angle(b.normal, 0.0)
        convex = (b.calc_center_median() - a.calc_center_median()).dot(a.normal) < -1e-6
        if convex and (angle >= SHARP or angle / max(min(width[a], width[b]), 1e-4) >= CURVE):
            sharp.add(edge)
    return sharp


def _inset_broad_faces(bm, soft):
    sharp = _sharp_edges(bm, soft)
    broad = [f for f in bm.faces if f not in soft and _width(f) > 4 * BAND and any(e in sharp for e in f.edges)]
    if broad:
        bmesh.ops.inset_individual(bm, faces=broad, thickness=BAND, depth=0.0, use_even_offset=True)


def _hemisphere():
    """Even directions over the +Z hemisphere (Fibonacci spiral)."""
    golden = math.pi * (3.0 - math.sqrt(5.0))
    directions = []
    for i in range(RAYS):
        z = 1.0 - (i + 0.5) / RAYS
        radius = math.sqrt(1.0 - z * z)
        directions.append(Vector((math.cos(golden * i) * radius, math.sin(golden * i) * radius, z)))
    return directions


def _cavity(bm):
    tree = BVHTree.FromBMesh(bm)
    directions = _hemisphere()
    cavity = {}
    for vert in bm.verts:
        normal = vert.normal
        if normal.length < 1e-6:
            cavity[vert] = 0.0
            continue
        turn = Vector((0.0, 0.0, 1.0)).rotation_difference(normal)
        origin = vert.co + normal * LIFT
        hits = sum(1 for d in directions if tree.ray_cast(origin, turn @ d, REACH)[0] is not None)
        cavity[vert] = min(max((hits / RAYS - 0.15) / 0.6, 0.0), 1.0)
    return cavity


def _bake_modifiers(obj):
    if not obj.modifiers:
        return
    depsgraph = bpy.context.evaluated_depsgraph_get()
    baked = bpy.data.meshes.new_from_object(obj.evaluated_get(depsgraph))
    obj.modifiers.clear()
    obj.data = baked


def bake_wear_colors(obj):
    """Write the "Col" corner colours (R edge wear, G cavity) on a mesh object; modifiers are applied first.

    Cloth has no hard edges to wear: faces of a `soft` object, or with a `soft` material, keep their shape and get
    cavity only."""
    _bake_modifiers(obj)
    mesh = obj.data
    soft_slots = {i for i, m in enumerate(mesh.materials) if m is not None and m.get("soft")}
    for attribute in [a for a in mesh.color_attributes if a.name == "Col"]:
        mesh.color_attributes.remove(attribute)
    bm = bmesh.new()
    bm.from_mesh(mesh)

    def soft():
        return {f for f in bm.faces if obj.get("soft") or f.material_index in soft_slots}

    _inset_broad_faces(bm, soft())
    bm.normal_update()
    sharp = _sharp_edges(bm, soft())
    cavity = _cavity(bm)
    layer = bm.loops.layers.float_color.new("Col")
    for face in bm.faces:
        for loop in face.loops:
            worn = loop.edge in sharp or loop.link_loop_prev.edge in sharp
            loop[layer] = Vector((1.0 if worn else 0.0, cavity[loop.vert], 0.0, 1.0))
    bm.to_mesh(mesh)
    bm.free()
    mesh.color_attributes.active_color = mesh.color_attributes["Col"]


def rigged(obj):
    return obj.parent is not None and obj.parent.type == "ARMATURE" or any(m.type == "ARMATURE" for m in obj.modifiers)


def bake_scene():
    for obj in bpy.context.scene.objects:
        if obj.type == "MESH" and not rigged(obj):
            bake_wear_colors(obj)
