"""Floor rugs: two oriental rugs whose painted texture covers the whole rug, and a tiled carpet runner.

Unity space, centred on the origin, lying on y = 0 with the length along X. One rug corner curls up and the
short ends carry a fringe. Every UV stays inside 0..1 so the oriental pattern is shown once, whole.
"""
import math
import random

import bmesh
import bpy

import blender_common as bc
import unity_space as us

FRINGE = ("rug_fringe", (0.5, 0.45, 0.35))
THICKNESS = 0.01
CURL = 0.035
CURL_REACH = 0.32


def _uv_over(obj, length, across):
    """Map Unity x, z onto 0..1 across the rug (clamped), for every face of `obj`."""
    mesh = obj.data
    layer = mesh.uv_layers.get("UVMap") or mesh.uv_layers.new(name="UVMap")
    for loop in mesh.loops:
        co = mesh.vertices[loop.vertex_index].co
        x, z = -co.x, -co.y
        layer.data[loop.index].uv = (min(1.0, max(0.0, x / length + 0.5)), min(1.0, max(0.0, z / across + 0.5)))


def _lift(x, z, length, across, rng_wave):
    corner = math.hypot(length / 2 - x, across / 2 - z)
    t = max(0.0, 1.0 - corner / CURL_REACH)
    return THICKNESS + CURL * t * t * (3 - 2 * t) + 0.002 * math.sin(x * 4.1 + rng_wave) * math.sin(z * 3.3)


def _pile(name, length, across, spec, cells, seed):
    rng = random.Random(seed)
    wave = rng.uniform(0, math.pi)
    nx, nz = cells, max(4, round(cells * across / length))
    bm = bmesh.new()
    rows = []
    for j in range(nz + 1):
        z = -across / 2 + across * j / nz
        rows.append([bm.verts.new(us.point(-length / 2 + length * i / nx, _lift(-length / 2 + length * i / nx, z, length, across, wave), z))
                     for i in range(nx + 1)])
    for j in range(nz):
        for i in range(nx):
            bm.faces.new((rows[j][i], rows[j + 1][i], rows[j + 1][i + 1], rows[j][i + 1]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    mesh.materials.append(bc.material(spec))
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    for face in mesh.polygons:
        if face.normal.z < 0:
            face.flip()
    solidify = obj.modifiers.new("Thickness", "SOLIDIFY")
    solidify.thickness = THICKNESS
    solidify.offset = -1.0
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.modifier_apply(modifier=solidify.name)
    return obj


def _fringe(name, length, across, seed):
    rng = random.Random(seed)
    bm = bmesh.new()
    for side in (-1, 1):
        z = -across / 2 + 0.01
        while z < across / 2 - 0.01:
            reach = rng.uniform(0.05, 0.09)
            drift = rng.uniform(-0.012, 0.012)
            x0, x1 = side * length / 2, side * (length / 2 + reach)
            corners = [(x0, 0.004, z - 0.0025), (x1, 0.002, z + drift - 0.0025), (x1, 0.002, z + drift + 0.0025), (x0, 0.004, z + 0.0025)]
            verts = [bm.verts.new(us.point(*c)) for c in corners]
            bm.faces.new(verts)
            bm.faces.new([bm.verts.new(us.point(*c)) for c in reversed(corners)])
            z += 0.012
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    mesh.materials.append(bc.material(FRINGE))
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def _rug(length, across, spec, cells, seed, whole_pattern=True):
    pile = _pile("Pile", length, across, spec, cells, seed)
    fringe = _fringe("Fringe", length, across, seed + 1)
    if whole_pattern:
        for part in (pile, fringe):
            _uv_over(part, length, across)
    else:
        bc.metric_uv(pile.data)
        _uv_over(fringe, length, across)
    return [pile, fringe]


def rug_medallion_red():
    return _rug(3.0, 2.0, "rug_medallion_red", 40, 3)


def rug_medallion_green():
    return _rug(2.2, 1.5, "rug_medallion_green", 32, 5)


def runner_carpet():
    return _rug(2.8, 0.8, "carpet_dirty", 40, 7, whole_pattern=False)


MODELS = {"rug_medallion_red": rug_medallion_red, "rug_medallion_green": rug_medallion_green, "runner_carpet": runner_carpet}
