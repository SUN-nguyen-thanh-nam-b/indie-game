"""Convert the Poly Haven models in tools/art/polyhaven_assets.json into game props.

Run python3 tools/art/fetch_polyhaven.py first, then:
    blender -b --factory-startup -P tools/blender/import_polyhaven.py -- [model ids]
Each model is joined into one mesh, turned by its optional "yaw", decimated under its group's triangle cap,
moved so its floor centre sits on the origin, its materials renamed ph_<prop>_<n>, and exported to
Assets/Game/Art/Models/Props/<prop>.fbx. Textures go to Assets/Game/Art/Textures/polyhaven/<id>/ with a
materials.json, and the measured sizes regenerate Assets/Game/Scripts/Core/PropSizes.PolyHaven.cs.
"""
import json
import math
import os
import sys

import bpy
from mathutils import Matrix

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from blender_common import export_fbx  # noqa: E402
from polyhaven_textures import export_maps  # noqa: E402

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
MANIFEST = os.path.join(ROOT, "tools/art/polyhaven_assets.json")
SIZES_JSON = os.path.join(ROOT, "tools/art/polyhaven_sizes.json")
SIZES_CS = os.path.join(ROOT, "Assets/Game/Scripts/Core/PropSizes.PolyHaven.cs")
CACHE = os.path.join(ROOT, ".cache/polyhaven")
PROPS = os.path.join(ROOT, "Assets/Game/Art/Models/Props")
TEXTURES = os.path.join(ROOT, "Assets/Game/Art/Textures/polyhaven")
CAPS = {"hero": 30000, "solid": 15000, "clutter": 4000, "dressing": 3000}


def clear():
    for collection in (bpy.data.objects, bpy.data.meshes, bpy.data.materials, bpy.data.images, bpy.data.armatures):
        for block in list(collection):
            collection.remove(block)


def triangles(obj):
    return sum(len(p.vertices) - 2 for p in obj.data.polygons)


def is_flame(obj):
    """Lamp flames are dropped: nothing burns in the abandoned house."""
    return all(slot.material and "flame" in slot.material.name for slot in obj.material_slots)


def joined_mesh(entry):
    gltf = os.path.join(CACHE, entry["id"], f"{entry['id']}_{entry['res']}.gltf")
    bpy.ops.import_scene.gltf(filepath=gltf)
    for obj in [o for o in bpy.data.objects if o.type == "MESH" and is_flame(o)]:
        bpy.data.objects.remove(obj)
    meshes = [o for o in bpy.data.objects if o.type == "MESH"]
    for obj in meshes:
        for modifier in [m for m in obj.modifiers if m.type == "ARMATURE"]:
            obj.modifiers.remove(modifier)
        world = obj.matrix_world.copy()
        obj.parent = None
        obj.matrix_world = world
    for obj in [o for o in bpy.data.objects if o.type != "MESH"]:
        bpy.data.objects.remove(obj)
    bpy.ops.object.select_all(action="DESELECT")
    for obj in meshes:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = meshes[0]
    bpy.ops.object.make_single_user(object=True, obdata=True)
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    if len(meshes) > 1:
        bpy.ops.object.join()
    obj = bpy.context.view_layer.objects.active
    obj.name = entry["prop"]
    obj.data.transform(Matrix.Rotation(math.radians(entry.get("yaw", 0)), 4, "Z"))
    return obj


def decimate(obj, cap):
    target = cap * 0.97
    for _ in range(4):
        count = triangles(obj)
        if count <= target:
            return
        obj.shape_key_clear()
        modifier = obj.modifiers.new("decimate", "DECIMATE")
        modifier.ratio = target / count
        modifier.use_collapse_triangulate = True
        bpy.ops.object.modifier_apply(modifier=modifier.name)
        if obj.data.has_custom_normals:
            bpy.ops.mesh.customdata_custom_splitnormals_clear()
        bpy.ops.object.shade_smooth_by_angle(angle=math.radians(40))
    if triangles(obj) > cap:
        raise RuntimeError(f"{obj.name}: {triangles(obj)} triangles after decimation, cap {cap}")


def recentre(obj):
    xs, ys, zs = zip(*(v.co[:] for v in obj.data.vertices))
    obj.data.transform(Matrix.Translation((-(min(xs) + max(xs)) / 2, -(min(ys) + max(ys)) / 2, -min(zs))))
    return max(xs) - min(xs), max(zs) - min(zs), max(ys) - min(ys)


def convert(entry):
    clear()
    obj = joined_mesh(entry)
    decimate(obj, CAPS[entry["group"]])
    size = recentre(obj)
    folder = os.path.join(TEXTURES, entry["id"])
    materials = []
    for index, slot in enumerate(obj.material_slots):
        name = f"ph_{entry['prop']}_{index}"
        materials.append({"name": name, **export_maps(slot.material, folder)})
        slot.material.name = name
    with open(os.path.join(folder, "materials.json"), "w", encoding="utf-8") as handle:
        json.dump({"res": entry["res"], "materials": materials}, handle, indent=2)
    export_fbx(os.path.join(PROPS, f"{entry['prop']}.fbx"), wear=False)
    print(f"{entry['prop']}: {triangles(obj)} triangles, size {tuple(round(s, 3) for s in size)}")
    return [round(s, 3) for s in size]


def write_sizes(sizes, entries):
    groups = {e["prop"]: e["group"] for e in entries}
    with open(SIZES_JSON, "w", encoding="utf-8") as handle:
        json.dump(sizes, handle, indent=2, sort_keys=True)
    rows = "\n".join(
        f'            ["{prop}"] = (new Vector3({x}f, {y}f, {z}f), "{groups[prop]}"),'
        for prop, (x, y, z) in sorted(sizes.items()) if prop in groups)
    with open(SIZES_CS, "w", encoding="utf-8") as handle:
        handle.write(
            "// Generated by tools/blender/import_polyhaven.py from tools/art/polyhaven_assets.json; do not edit by hand.\n"
            "using System.Collections.Generic;\nusing UnityEngine;\n\nnamespace Game.Core\n{\n"
            "    public static partial class PropSizes\n    {\n"
            "        static readonly Dictionary<string, (Vector3 size, string group)> PolyHaven = new()\n        {\n"
            f"{rows}\n        }};\n    }}\n}}\n")


if __name__ == "__main__":
    wanted = set(sys.argv[sys.argv.index("--") + 1:]) if "--" in sys.argv else set()
    with open(MANIFEST, encoding="utf-8") as handle:
        models = [e for e in json.load(handle) if e["kind"] == "model"]
    sizes = json.load(open(SIZES_JSON, encoding="utf-8")) if os.path.exists(SIZES_JSON) else {}
    for entry in models:
        if not wanted or entry["id"] in wanted:
            sizes[entry["prop"]] = convert(entry)
    write_sizes(sizes, models)
