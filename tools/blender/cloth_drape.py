"""Drape cloth with Blender's cloth simulation and bake it into a still mesh.

Coordinates are Unity metres (Y up). A flat sheet starts at height `drop_from`, falls for `frames` frames onto the
`colliders` (usually a host prop imported with `import_host`), and is then frozen, thickened and decimated.
UVs are laid out on the flat sheet before it falls, so the fabric weave follows the folds.
"""
import math
import os
import random

import bmesh
import bpy

import blender_common as bc
import unity_space as us

PROPS = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "Game", "Art", "Models", "Props")
THICKNESS = 0.003


def import_host(prop):
    """The host prop's FBX as mesh objects, in the same space the props are authored in."""
    before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=os.path.abspath(os.path.join(PROPS, f"{prop}.fbx")), axis_forward="-Z", axis_up="Y")
    return [o for o in bpy.data.objects if o not in before and o.type == "MESH"]


def remove(objects):
    for obj in objects:
        bpy.data.objects.remove(obj, do_unlink=True)
    for obj in [o for o in bpy.data.objects if o.type == "EMPTY"]:
        bpy.data.objects.remove(obj, do_unlink=True)


def proxy(name, size, center):
    """An invisible collider box (removed before export)."""
    return us.box(name, size, center, ("collider", (1.0, 0.0, 1.0)), bevel=0.0)


def _sheet_mesh(name, size, cells, place, holes, rng, trim=None, rows=None):
    """A grid over the flat sheet `size` (metres); `place(a, b)` puts flat point (a, b) in Unity space.

    UVs are the flat coordinates, so the weave keeps its scale however the sheet is folded. A cell whose centre fails
    `trim(a, b)` is cut away (a ragged hem)."""
    sa, sb = size
    na = cells
    nb = rows or max(2, round(cells * sb / sa))
    bm = bmesh.new()
    uv = bm.loops.layers.uv.new("UVMap")
    flat = {}
    grid = []
    for j in range(nb + 1):
        row = []
        for i in range(na + 1):
            a, b = sa * i / na - sa / 2, sb * j / nb - sb / 2
            vert = bm.verts.new(us.point(*place(a, b)))
            flat[vert] = (a, b)
            row.append(vert)
        grid.append(row)
    cuts = [(rng.uniform(-sa * 0.4, sa * 0.4), rng.uniform(-sb * 0.4, sb * 0.4), rng.uniform(0.015, 0.04)) for _ in range(holes)]
    for j in range(nb):
        for i in range(na):
            corners = (grid[j][i], grid[j][i + 1], grid[j + 1][i + 1], grid[j + 1][i])
            ca = sum(flat[v][0] for v in corners) / 4
            cb = sum(flat[v][1] for v in corners) / 4
            if any(math.hypot(ca - x, cb - y) < r for x, y, r in cuts) or (trim is not None and not trim(ca, cb)):
                continue
            face = bm.faces.new(corners)
            for loop in face.loops:
                loop[uv].uv = flat[loop.vert]
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS")
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def drape(name, size_xz, drop_from, colliders, spec, cells=64, frames=40, pinned=None, holes=0, seed=0,
          center_xz=(0.0, 0.0), stiffness=1.0, max_triangles=None, air=1.5):
    """A flat sheet dropped from `drop_from` onto the colliders."""
    cx, cz = center_xz
    sheet = _sheet_mesh(name, size_xz, cells, lambda a, b: (cx + a, drop_from, cz + b), holes, random.Random(seed))
    return _simulate(sheet, spec, colliders, frames, pinned, stiffness, air, max_triangles)


def hang(name, size_xy, top, z, colliders, spec, cells=40, frames=60, pleat=(0.0, 0.2), holes=0, seed=0, pinned=None,
         stiffness=1.0, air=3.0, max_triangles=None, place=None, trim=None, rows=None):
    """A sheet hung in the x-y plane from `top`, its width gathered into pleats of depth/period `pleat`.

    `place(a, b)` replaces the plain pleated layout; b runs from -height/2 at the top edge to +height/2 at the hem."""
    depth, period = pleat
    height = size_xy[1]

    def pleated(a, b):
        fall = (b + height / 2) / height
        return a, top - fall * height, z + depth * math.sin(2 * math.pi * a / period) * (1 - 0.5 * fall)

    sheet = _sheet_mesh(name, size_xy, cells, place or pleated, holes, random.Random(seed), trim, rows)
    return _simulate(sheet, spec, colliders, frames, pinned, stiffness, air, max_triangles)


def _simulate(sheet, spec, colliders, frames, pinned, stiffness, air, max_triangles):
    fabric = bc.material(spec)
    fabric["soft"] = True
    sheet.data.materials.append(fabric)
    if pinned is not None:
        group = sheet.vertex_groups.new(name="Pin")
        group.add([v.index for v in sheet.data.vertices if pinned(-v.co.x, v.co.z, -v.co.y)], 1.0, "REPLACE")
    for collider in colliders:
        collider.modifiers.new("Collision", "COLLISION")
        collider.collision.thickness_outer = 0.004
        collider.collision.cloth_friction = 8.0
    cloth = sheet.modifiers.new("Cloth", "CLOTH")
    settings = cloth.settings
    settings.quality = 10
    settings.mass = 0.25
    settings.tension_stiffness = 12.0 * stiffness
    settings.compression_stiffness = 12.0 * stiffness
    settings.shear_stiffness = 6.0 * stiffness
    settings.bending_stiffness = 0.4 * stiffness
    settings.air_damping = air
    if pinned is not None:
        settings.vertex_group_mass = "Pin"
    cloth.collision_settings.distance_min = 0.004
    cloth.point_cache.frame_start = 1
    cloth.point_cache.frame_end = frames
    scene = bpy.context.scene
    scene.frame_start, scene.frame_end = 1, frames
    for frame in range(1, frames + 1):
        scene.frame_set(frame)
    _apply(sheet, cloth)
    for collider in colliders:
        collider.modifiers.clear()
    thicken = sheet.modifiers.new("Thickness", "SOLIDIFY")
    thicken.thickness = THICKNESS
    thicken.offset = 0.0
    _apply(sheet, thicken)
    if max_triangles:
        decimate(sheet, max_triangles)
    for polygon in sheet.data.polygons:
        polygon.use_smooth = True
    sheet["soft"] = True
    return sheet


def _apply(obj, modifier):
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.modifier_apply(modifier=modifier.name)


def triangles(obj):
    return sum(len(p.vertices) - 2 for p in obj.data.polygons)


def decimate(obj, max_triangles):
    count = triangles(obj)
    if count <= max_triangles:
        return
    modifier = obj.modifiers.new("Decimate", "DECIMATE")
    modifier.ratio = max_triangles * 0.97 / count
    _apply(obj, modifier)
