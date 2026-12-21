"""Shared helpers for the Blender model scripts.

Run a model script with:
    blender -b --factory-startup -P tools/blender/<script>.py -- <output.fbx>

1 Blender unit = 1 m in Unity. Blender is Z-up; the FBX export converts to Unity's Y-up.
Material names are art roles (e.g. wood_dark); Unity swaps them for the project materials.
"""
import os
import sys

import bmesh
import bpy

ROLES = (
    "floor_wood", "floor_tiles", "wall_paper", "wall_plaster", "wood_dark",
    "fabric", "leather", "metal_old", "stone", "paper",
)


def output_path():
    argv = sys.argv
    if "--" not in argv or argv.index("--") + 1 >= len(argv):
        raise SystemExit("usage: blender -b --factory-startup -P <script>.py -- <output.fbx>")
    return os.path.abspath(argv[argv.index("--") + 1])


def reset_scene():
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    for collection in (bpy.data.meshes, bpy.data.materials):
        for block in list(collection):
            collection.remove(block)


def material(role):
    if role not in ROLES:
        raise ValueError(f"unknown art role: {role}")
    found = bpy.data.materials.get(role)
    return found if found is not None else bpy.data.materials.new(role)


def metric_uv(mesh, tile=1.0):
    """Project every face onto its dominant axis so 1 UV unit = `tile` metres."""
    bm = bmesh.new()
    bm.from_mesh(mesh)
    layer = bm.loops.layers.uv.verify()
    for face in bm.faces:
        n = face.normal
        axis = max(range(3), key=lambda i: abs(n[i]))
        for loop in face.loops:
            co = loop.vert.co
            u, v = {0: (co.y, co.z), 1: (co.x, co.z), 2: (co.x, co.y)}[axis]
            loop[layer].uv = (u / tile, v / tile)
    bm.to_mesh(mesh)
    bm.free()


def box(name, size, center, role, bevel=0.01, parent=None):
    """Axis-aligned box `size` (x, y, z metres) centred on `center`, bevelled, with metric UVs."""
    mesh = bpy.data.meshes.new(name)
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0)
    for vert in bm.verts:
        vert.co.x = vert.co.x * size[0] + center[0]
        vert.co.y = vert.co.y * size[1] + center[1]
        vert.co.z = vert.co.z * size[2] + center[2]
    bm.to_mesh(mesh)
    bm.free()
    metric_uv(mesh)
    mesh.materials.append(material(role))
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    if parent is not None:
        obj.parent = parent
    if bevel > 0:
        modifier = obj.modifiers.new("Bevel", "BEVEL")
        modifier.width = min(bevel, min(size) / 4)
        modifier.segments = 2
        modifier.limit_method = "ANGLE"
    for poly in mesh.polygons:
        poly.use_smooth = False
    return obj


def empty(name, location=(0.0, 0.0, 0.0), parent=None):
    obj = bpy.data.objects.new(name, None)
    obj.location = location
    bpy.context.scene.collection.objects.link(obj)
    if parent is not None:
        obj.parent = parent
    return obj


def export_fbx(path):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    bpy.ops.export_scene.fbx(
        filepath=path,
        use_selection=False,
        object_types={"EMPTY", "MESH", "ARMATURE"},
        use_mesh_modifiers=True,
        mesh_smooth_type="FACE",
        apply_scale_options="FBX_SCALE_ALL",
        axis_forward="-Z",
        axis_up="Y",
        bake_space_transform=True,
        add_leaf_bones=False,
        path_mode="STRIP",
        embed_textures=False,
    )
    print(f"exported {path}")
