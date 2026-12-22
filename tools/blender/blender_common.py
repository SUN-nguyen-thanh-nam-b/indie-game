"""Shared helpers for the Blender model scripts.

Run a model script with:
    blender -b --factory-startup -P tools/blender/<script>.py -- <output.fbx>

1 Blender unit = 1 m in Unity. Blender is Z-up; the FBX export converts to Unity's Y-up:
Blender X -> Unity -X, Blender -Y -> Unity +Z, Blender Z -> Unity Y.
Material names are art roles (e.g. wood_dark); Unity swaps them for the project materials.
"""
import os
import sys

import bmesh
import bpy

ROLES = (
    "floor_wood", "floor_tiles", "wall_paper", "wall_plaster", "wood_dark",
    "fabric", "leather", "metal_old", "stone", "paper",
    "wall_plaster_stained", "window_glow",
    "wall_damask_red", "wall_damask_green", "wall_damask_navy",
    "floor_parquet", "fabric_velvet", "fabric_jacquard", "brass", "porcelain",
    "linen", "fabric_floral", "carpet_dirty", "wool_herringbone", "rug_medallion_red", "rug_medallion_green",
    "burlap", "soil", "sand", "rubble",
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


def material(spec):
    """An art role name (Unity swaps it for the project material), or (name, (r, g, b)) for a plain colour."""
    name, color = (spec, None) if isinstance(spec, str) else spec
    if color is None and name not in ROLES:
        raise ValueError(f"unknown art role: {name}")
    found = bpy.data.materials.get(name)
    if found is None:
        found = bpy.data.materials.new(name)
        if color is not None:
            found.diffuse_color = (*color, 1.0)
            bsdf = found.node_tree.nodes.get("Principled BSDF") if found.node_tree else None
            if bsdf is not None:
                bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    return found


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


def box(name, size, center, role, bevel=0.01, parent=None, rotation=(0.0, 0.0, 0.0)):
    """Box `size` (x, y, z metres) centred on `center`, turned by `rotation` (radians), bevelled, metric UVs."""
    mesh = bpy.data.meshes.new(name)
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0)
    for vert in bm.verts:
        vert.co.x *= size[0]
        vert.co.y *= size[1]
        vert.co.z *= size[2]
    bm.to_mesh(mesh)
    bm.free()
    metric_uv(mesh)
    mesh.materials.append(material(role))
    obj = bpy.data.objects.new(name, mesh)
    obj.location = center
    obj.rotation_euler = rotation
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


def cone(name, radius_bottom, radius_top, height, center, role, segments=16, parent=None):
    """Open-ended frustum along Z (a lamp shade), centred on `center`."""
    mesh = bpy.data.meshes.new(name)
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=False, segments=segments, radius1=radius_bottom, radius2=radius_top, depth=height)
    bm.to_mesh(mesh)
    bm.free()
    metric_uv(mesh, tile=0.5)
    mesh.materials.append(material(role))
    obj = bpy.data.objects.new(name, mesh)
    obj.location = center
    bpy.context.scene.collection.objects.link(obj)
    if parent is not None:
        obj.parent = parent
    solidify = obj.modifiers.new("Solidify", "SOLIDIFY")
    solidify.thickness = 0.01
    return obj


def join(name, parts, parent=None):
    """Apply each part's modifiers and merge the parts into one mesh object (material slots kept in order)."""
    depsgraph = bpy.context.evaluated_depsgraph_get()
    for part in parts:
        baked = bpy.data.meshes.new_from_object(part.evaluated_get(depsgraph))
        part.modifiers.clear()
        part.data = baked
    bpy.ops.object.select_all(action="DESELECT")
    for part in parts:
        part.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    with bpy.context.temp_override(active_object=parts[0], selected_editable_objects=parts):
        bpy.ops.object.join()
    merged = parts[0]
    merged.data.transform(merged.matrix_world)
    merged.matrix_world.identity()
    merged.name = name
    merged.data.name = name
    if parent is not None:
        merged.parent = parent
    return merged


def empty(name, location=(0.0, 0.0, 0.0), parent=None):
    obj = bpy.data.objects.new(name, None)
    obj.location = location
    bpy.context.scene.collection.objects.link(obj)
    if parent is not None:
        obj.parent = parent
    return obj


def export_fbx(path, wear=True):
    """Export the scene; with `wear`, every unrigged mesh first gets its wear colours (see wear_colors.py)."""
    os.makedirs(os.path.dirname(path), exist_ok=True)
    if wear:
        import wear_colors

        wear_colors.bake_scene()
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
        colors_type="LINEAR" if wear else "NONE",
    )
    print(f"exported {path}")
