"""Shapes for held things that spend triangles on the outline only: turned pieces and blocks without hidden faces."""
import math
import os
import sys

import bmesh
import bpy

sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

import blender_common as bc  # noqa: E402

CREASE = math.radians(40)
TILE = 0.25


def turned(name, segments, start, bands, center=(0.0, 0.0, 0.0)):
    """A piece turned on a lathe along +Y. start: (y, radius); bands: (y, radius, material) from there on."""
    edit, slots = bmesh.new(), []
    for *_, spec in bands:
        if spec not in slots:
            slots.append(spec)

    def ring(y, radius):
        if radius == 0:
            return [edit.verts.new((0.0, y, 0.0))] * segments
        turns = [2 * math.pi * (i + 0.5) / segments for i in range(segments)]
        return [edit.verts.new((radius * math.sin(a), y, radius * math.cos(a))) for a in turns]

    low = ring(*start)
    for y, radius, spec in bands:
        high = ring(y, radius)
        for i in range(segments):
            j = (i + 1) % segments
            corners = dict.fromkeys((low[i], low[j], high[j], high[i]))
            edit.faces.new(corners).material_index = slots.index(spec)
        low = high
    edit.normal_update()
    return _finish(name, edit, slots, center)


def block(name, size, center, spec, bevel=0.0, open_side=None):
    """A box with one-step bevels; open_side, such as (0, 0, -1), is left out because something covers it."""
    edit = bmesh.new()
    bmesh.ops.create_cube(edit, size=1.0)
    for vertex in edit.verts:
        vertex.co = [c * s for c, s in zip(vertex.co, size)]
    if bevel:
        bmesh.ops.bevel(edit, geom=edit.edges[:], offset=bevel, segments=1, affect="EDGES", profile=0.5)
    edit.normal_update()
    if open_side:
        hidden = [f for f in edit.faces if sum(a * b for a, b in zip(f.normal, open_side)) > 0.99]
        bmesh.ops.delete(edit, geom=hidden, context="FACES")
    return _finish(name, edit, [spec], center)


def _finish(name, edit, slots, center):
    mesh = bpy.data.meshes.new(name)
    edit.to_mesh(mesh)
    edit.free()
    bc.metric_uv(mesh, tile=TILE)
    for spec in slots:
        mesh.materials.append(bc.material(spec))
    for polygon in mesh.polygons:
        polygon.use_smooth = True
    mesh.set_sharp_from_angle(angle=CREASE)
    made = bpy.data.objects.new(name, mesh)
    made.location = center
    bpy.context.scene.collection.objects.link(made)
    return made
