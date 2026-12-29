"""Pictures of dressed characters, to look for clothes that sink into each other or gape.

blender -b -P tools/blender/characters/render_combos.py -- --build f --character linh --out <dir> [--wear a,b,c] [--faces] [--part 1/3]
Without --wear: every top with every bottom, every bottom with every pair of shoes, every hat with the hair under it.
"""
import argparse
import math
import os
import sys

import bpy
from mathutils import Matrix, Vector

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import mpfb_api  # noqa: E402
from build_body import dressed_body  # noqa: E402
from build_wardrobe import build, fits  # noqa: E402
from wardrobe_hair import OWNER  # noqa: E402

POSES = {
    "stand": {"upperarm_l": ("y", 26), "upperarm_r": ("y", -26)},
    "stride": {"upperarm_l": ("y", 26), "upperarm_r": ("y", -26), "thigh_l": ("x", -34), "calf_l": ("x", 14), "thigh_r": ("x", 22), "calf_r": ("x", 34),
               "lowerarm_l": ("x", -25), "lowerarm_r": ("x", -45)},
    "reach": {"upperarm_l": ("x", -75), "lowerarm_l": ("x", -20), "upperarm_r": ("y", 45), "lowerarm_r": ("y", 30), "spine_02": ("x", 12), "neck_01": ("z", 25)},
}
AXES = {"x": Vector((1, 0, 0)), "y": Vector((0, 1, 0)), "z": Vector((0, 0, 1))}


def pose(rig, name):
    for bone in rig.pose.bones:
        bone.matrix_basis = Matrix.Identity(4)
    turns = dict(POSES[name])
    for bone, (axis, degrees) in POSES[name].items():
        if bone.startswith("thigh_"):  # the same rule as HangingHem in the game
            turns["hem_front" + bone[-2:]], turns["hem_back" + bone[-2:]] = (axis, min(degrees, 0)), (axis, max(degrees, 0))
    for bone, (axis, degrees) in turns.items():
        target = rig.pose.bones[bone]
        local = target.bone.matrix_local.to_3x3().inverted() @ AXES[axis]
        target.rotation_mode = "QUATERNION"
        target.rotation_quaternion = Matrix.Rotation(math.radians(degrees), 3, local).to_quaternion()


def aim(thing, spot, target):
    thing.location = spot
    thing.rotation_euler = (Vector(target) - Vector(spot)).to_track_quat("-Z", "Y").to_euler()


def studio(size):
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE"
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.view_settings.view_transform = "AgX"
    scene.world = bpy.data.worlds.new("studio")
    scene.world.color = (0.05, 0.06, 0.08)
    for spot, power, width, color in (((-1.8, -2.6, 2.6), 120, 1.0, (1, 0.93, 0.82)), ((2.4, -1.4, 1.8), 45, 1.5, (0.65, 0.78, 1)), ((0.6, 2.4, 2.6), 110, 1, (0.7, 0.82, 1))):
        light = bpy.data.objects.new("light", bpy.data.lights.new("light", "AREA"))
        light.data.energy, light.data.size, light.data.color = power, width, color
        scene.collection.objects.link(light)
        aim(light, spot, (0, 0, 0.9))
    scene.camera = bpy.data.objects.new("camera", bpy.data.cameras.new("camera"))
    scene.collection.objects.link(scene.camera)
    return scene


def shoot(scene, path, turn, middle=0.86, distance=4.4, lens=70):
    a = math.radians(turn)
    aim(scene.camera, (distance * math.sin(a), -distance * math.cos(a), middle + 0.12 * distance / 4), (0, 0, middle))
    scene.camera.data.lens = lens
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)


def outfits(names):
    def kind(prefix):
        return [n for n in names if n.startswith(prefix) and ":" not in n]
    base = {"top": kind("top_")[0], "bottom": kind("bottom_")[0], "shoes": kind("shoes_")[0], "hair": kind("hair_")[0]}
    yield from ({**base, "top": t, "bottom": b} for t in kind("top_") for b in kind("bottom_"))
    yield from ({**base, "bottom": b, "shoes": s} for b in kind("bottom_") for s in kind("shoes_"))
    yield from ({**base, "hat": h, "hair": hair, "scarf": kind("scarf_")[0], "gloves": kind("gloves_")[0]} for h in kind("hat_") for hair in kind("hair_"))


def variants(worn):
    """The same rules as Outfit.Variant in the game."""
    bottom = worn["bottom"]
    if worn["shoes"].startswith("shoes_high_") and not bottom.startswith("bottom_skirt_"):
        worn = {**worn, "bottom": bottom + ":tucked"}
    if worn.get("hat") and worn.get("hair"):
        worn = {**worn, "hair": worn["hair"] + ":underhat"}
    return list(worn.values())


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--build", choices=("f", "m"), required=True)
    parser.add_argument("--character", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--wear")
    parser.add_argument("--faces", action="store_true")
    parser.add_argument("--size", type=int, default=420)
    parser.add_argument("--part", default="1/1", help="2/3 renders the second third of the outfits")
    options = parser.parse_args(sys.argv[sys.argv.index("--") + 1:])
    for obj in list(bpy.data.objects):
        bpy.data.objects.remove(obj, do_unlink=True)
    mpfb_api.enable()
    tailor = mpfb_api.Person(options.build)
    names = [name for name in fits(options.build) if OWNER.get(name.partition(":")[0], options.character) == options.character]
    pieces = {name: build(tailor, name)[0] for name in names if not options.wear or name in options.wear.split(",")}
    model = mpfb_api.Person(options.build, options.character)
    body = {m.name: m for m in dressed_body(model, options.character) if not m.name.endswith("Far")}
    for obj in list(bpy.data.objects):
        if obj not in (tailor.rig, model.rig, *pieces.values(), *body.values()):
            bpy.data.objects.remove(obj, do_unlink=True)
    scene = studio((options.size, options.size * 3 // 2))
    looks = [options.wear.split(",")] if options.wear else [variants(worn) for worn in outfits(names)]
    part, parts = map(int, options.part.split("/"))
    for look in looks[part - 1::parts]:
        for name, piece in pieces.items():
            piece.hide_render = name not in look
        body["Hands"].hide_render = any(name.startswith("gloves_") for name in look)
        label = "+".join(name.replace(":", "_") for name in look)
        for name, turn in (("stand", 0), ("stride", 35), ("reach", -30), ("stride", 180)):
            pose(tailor.rig, name)
            pose(model.rig, name)
            shoot(scene, os.path.join(options.out, f"{label}__{name}{turn}.png"), turn)
        if options.faces:
            pose(tailor.rig, "stand")
            pose(model.rig, "stand")
            for turn in (0, 50):
                shoot(scene, os.path.join(options.out, f"{label}__face{turn}.png"), turn, middle=1.5, distance=1.7)
        print("LOOK", label)


if __name__ == "__main__":
    main()
