"""Every garment as its own FBX on the build's skeleton, with a lighter mesh for a distance.

blender -b -P tools/blender/characters/build_wardrobe.py -- --build f|m --items all|<id[:variant],...> [--out <dir>]
"""
import argparse
import os
import sys

import bpy

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import character_export as ce  # noqa: E402
import garment_mesh as gm  # noqa: E402
import mpfb_api  # noqa: E402
from build_body import as_object  # noqa: E402
from wardrobe_accessories import ACCESSORIES  # noqa: E402
from wardrobe_bottoms import BOTTOMS  # noqa: E402
from wardrobe_hair import HAIR, HAIR_BUILD  # noqa: E402
from wardrobe_skirt import SKIRTS  # noqa: E402
from wardrobe_tops import TOPS  # noqa: E402
from worn_normals import face_as_worn  # noqa: E402

WARDROBE = {**TOPS, **BOTTOMS, **SKIRTS, **ACCESSORIES, **HAIR}
ONLY = {**HAIR_BUILD, **{item: "f" for item in SKIRTS}}  # hair fits the head of the one who has it
ITEMS = os.path.abspath(os.path.join(os.path.dirname(__file__), "../../../Assets/Game/Art/Models/Characters/Items"))
WITH_FAR = ("top_", "bottom_", "hair_", "shoes_")
FAR = 0.3


def fits(build):
    """Everything that is made for this build."""
    return [item for item in WARDROBE if ONLY.get(item.partition(":")[0], build) == build]


def build(person, item):
    """The near mesh, and the far one where the item is big enough to matter."""
    edit, materials = WARDROBE[item](person)
    far = None
    if item.startswith(WITH_FAR):
        triangles = sum(len(f.verts) - 2 for f in edit.faces)
        far = gm.lighten(edit.copy(), int(triangles * FAR))
    if item.startswith("top_"):
        for cloth in (edit, far):
            face_as_worn(person, cloth)
    far = as_object(person, "far", far, materials) if far else None
    return [as_object(person, "near", edit, materials)] + ([far] if far else [])


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--build", choices=("f", "m"), required=True)
    parser.add_argument("--items", default="all")
    parser.add_argument("--out", default=ITEMS)
    options = parser.parse_args(sys.argv[sys.argv.index("--") + 1:])
    items = fits(options.build) if options.items == "all" else options.items.split(",")
    mpfb_api.enable()
    for item in items:
        for obj in list(bpy.data.objects):
            bpy.data.objects.remove(obj, do_unlink=True)
        person = mpfb_api.Person(options.build)
        meshes = build(person, item)
        print("ITEM", item, [(m.name, sum(len(p.vertices) - 2 for p in m.data.polygons)) for m in meshes])
        ce.keep_only([person.rig, *meshes])
        ce.face_unity(person.rig, meshes)
        name, _, variant = item.partition(":")
        ce.export(os.path.join(options.out, "_".join(filter(None, (name, options.build, variant))) + ".fbx"))


if __name__ == "__main__":
    main()
