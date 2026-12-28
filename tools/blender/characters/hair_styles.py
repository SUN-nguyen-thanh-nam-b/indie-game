"""MPFB's CC0 hair as a garment, whole or cut down to what shows under a hat."""
import math

import bmesh
import bpy
from mathutils import Vector

import garment_mesh as gm
import mpfb_api

TRIANGLES = 2800


# One loose strand in the hair map: left, right, root, tip. Styles without one get no fringe.
STRAND = {"ponytail01": (0.458, 0.522, 0.47, 0.05)}


def hair(person, style, material, skull, hat=False):
    human = mpfb_api.service("humanservice", "HumanService")
    worn = human.add_mhclo_asset(mpfb_api.asset("hair", style, style + ".mhclo"), person.basemesh, asset_type="Hair", subdiv_levels=0, material_type="GAMEENGINE")
    names = {g.index: g.name for g in worn.vertex_groups}
    groups = {g.name: g.index for g in person.basemesh.vertex_groups}
    edit = bmesh.new()
    edit.from_mesh(worn.data)
    deform = edit.verts.layers.deform.verify()
    for vertex in edit.verts:
        weights = {names[g]: w for g, w in vertex[deform].items() if names[g] in person.bones}
        vertex[deform].clear()
        for name, weight in (weights or {"head": 1.0}).items():
            vertex[deform][groups[name]] = weight
    bpy.data.objects.remove(worn, do_unlink=True)
    for face in edit.faces:
        face.material_index = 0
    gm.push(edit, lambda vertex: 0.003)
    if hat:
        under(edit, skull)
    edit = gm.lighten(edit, TRIANGLES)
    if style in STRAND:
        fringe(edit, skull, STRAND[style], groups["head"], hat)
    return edit, [material]


def fringe(edit, skull, strand, bone, hat):
    """A side-swept fringe and a lock before each ear, as strands lying on the forehead."""
    root = 0.010 if hat else 0.062
    for i in range(12):
        sweep = -1 + 2 * i / 11
        tip = sweep * 0.98
        lock(edit, skull, strand, bone, (0.28 + (tip - 0.28) * 0.35, root), (tip, (-0.032 if hat else -0.024) - 0.022 * abs(sweep) ** 2 + 0.004 * math.sin(i * 2.6)), 0.0125, 0.004 + 0.0015 * (i % 3))
    for side in (1, -1):
        for i, (start, end, drop) in enumerate(((0.55, 1.06, -0.070), (0.72, 1.18, -0.112), (0.90, 1.30, -0.098), (1.08, 1.42, -0.060))):
            lock(edit, skull, strand, bone, (side * start, root), (side * end, drop), 0.0135, 0.007 - 0.001 * i)


def lock(edit, skull, strand, bone, start, end, half, lift, steps=8):
    """One strand from start to end, each (angle round the head, height over the brow line)."""
    deform, layer = edit.verts.layers.deform.active, edit.loops.layers.uv.active
    left, right, top, bottom = strand
    rows = []
    for i in range(steps + 1):
        t = i / steps
        angle = start[0] + (end[0] - start[0]) * t ** 1.4
        height = start[1] + (end[1] - start[1]) * t
        row = []
        for j in (-1, 0, 1):
            around = angle + j * half / skull.half_width * (1 - 0.45 * t)
            spot = skull.at(around, height, lift + 0.010 * math.sin(math.pi * min(1, t * 1.2)) + 0.002 * (j == 0))
            vertex = edit.verts.new(spot)
            vertex[deform][bone] = 1.0
            row.append((vertex, (left + (right - left) * (j + 1) / 2, top + (bottom - top) * t)))
        rows.append(row)
    for upper, lower in zip(rows, rows[1:]):
        for j in range(2):
            corners = (upper[j], upper[j + 1], lower[j + 1], lower[j])
            face = edit.faces.new([vertex for vertex, _ in corners])
            face.smooth = True
            for loop, (_, uv) in zip(face.loops, corners):
                loop[layer].uv = uv
            face.normal_update()
            if face.normal.dot(face.calc_center_median() - Vector((0, skull.y, face.calc_center_median().z))) < 0:
                face.normal_flip()


def under(edit, skull):
    """Drop the crown and press the rest flat, so nothing pokes through the hat's band."""
    hidden = skull.brow + 0.035
    bmesh.ops.delete(edit, geom=[f for f in edit.faces if min(v.co.z for v in f.verts) > hidden], context="FACES")
    bmesh.ops.delete(edit, geom=[v for v in edit.verts if not v.link_faces], context="VERTS")
    for vertex in edit.verts:
        co = vertex.co
        if co.z < skull.brow - 0.05:
            continue
        x, y = co.x / (skull.half_width + 0.004), (co.y - skull.y) / (skull.half_depth + 0.004)
        reach = (x * x + y * y) ** 0.5
        if reach > 1:
            press = min(1.0, (co.z - skull.brow + 0.05) / 0.03)
            shrink = 1 + (1 / reach - 1) * press
            co.x *= shrink
            co.y = skull.y + (co.y - skull.y) * shrink
