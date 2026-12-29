"""MPFB's CC0 hair as a garment, whole or cut down to what shows under a hat."""
import math

import bmesh
import bpy
from mathutils import Vector

import garment_mesh as gm
import mpfb_api

TRIANGLES = 2400
# Loose strands in the hair map: left, right, root, tip. Styles without any get no fringe.
STRANDS = {"ponytail01": ((0.458, 0.522, 0.47, 0.035), (0.100, 0.190, 0.42, 0.030), (0.015, 0.095, 0.45, 0.030), (0.860, 0.925, 0.45, 0.045))}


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
    if style in STRANDS:
        fringe(edit, skull, STRANDS[style], groups["head"], hat)
    return edit, [material]


def fringe(edit, skull, strands, bone, hat):
    """A side-swept fringe and thin locks before each ear, in two layers, no two of them alike."""
    root = 0.010 if hat else 0.062
    count = 20
    for i in range(count):
        sweep = -1 + 2 * i / (count - 1)
        tip = sweep * 0.98 + 0.03 * math.sin(i * 4.1)
        drop = (-0.030 if hat else -0.022) - 0.024 * abs(sweep) ** 2 + 0.005 * math.sin(i * 2.6)
        lock(edit, skull, strands[i % len(strands)], bone, (0.28 + (tip - 0.28) * 0.7, root), (tip, drop), 0.0095 + 0.002 * math.sin(i * 1.7), 0.003 + 0.003 * (i % 2))
    for side in (1, -1):
        for i in range(7):
            k = i / 6
            end = (side * (1.04 + 0.42 * k), -0.062 - 0.050 * math.sin(math.pi * min(1, k + 0.12)) + 0.006 * math.sin(i * 2.3 + side))
            lock(edit, skull, strands[(i + 1) % len(strands)], bone, (side * (0.62 + 0.50 * k), root), end, 0.0085, 0.003 + 0.002 * (i % 3))


def lock(edit, skull, strand, bone, start, end, half, lift, steps=6):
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
            around = angle + j * half / skull.half_width * (1 - 0.35 * t)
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
    hidden = skull.brow + 0.012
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
