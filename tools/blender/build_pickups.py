"""Item and omen models, one FBX per card id, each joined into one mesh resting on its origin.

blender -b --factory-startup -P tools/blender/build_pickups.py -- Assets/Game/Art/Models/Pickups

Every model fits 0.3 x 0.3 m and 0.2 m high so it lies inside the smallest drawer.
"""
import math
import os
import sys

import bmesh

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import blender_common as bc  # noqa: E402
import blender_shapes as bs  # noqa: E402

PLASTIC = ("plastic_black", (0.04, 0.04, 0.045))
GLASS = ("glass_brown", (0.22, 0.1, 0.03))
SCREEN = ("screen_dark", (0.05, 0.08, 0.06))
LED = ("led_red", (0.6, 0.05, 0.03))
PORCELAIN = ("porcelain", (0.88, 0.86, 0.8))
TEA = ("tea", (0.55, 0.38, 0.12))
PETAL = ("petal_white", (0.9, 0.9, 0.85))
YOLK = ("flower_yellow", (0.8, 0.6, 0.1))
WAX = ("wax_black", (0.03, 0.03, 0.03))
SEAL = ("seal_red", (0.4, 0.04, 0.03))
BONE = ("bone", (0.82, 0.77, 0.64))
RIBBON = ("ribbon_red", (0.45, 0.06, 0.05))
CRACK = ("crack_dark", (0.05, 0.04, 0.04))
CORD = ("cord", (0.3, 0.22, 0.12))
LENS = ("glass_clear", (0.55, 0.6, 0.58))
FELT = ("felt_dark", (0.08, 0.06, 0.05))
HALF_PI = math.pi / 2
ALONG_X = (0.0, HALF_PI, 0.0)
ALONG_Y = (HALF_PI, 0.0, 0.0)
SMALL = (12, 8)


def spare_walkie():
    parts = [
        bc.box("Body", (0.07, 0.15, 0.035), (0.0, 0.0, 0.0175), PLASTIC, bevel=0.006),
        bc.box("Screen", (0.045, 0.025, 0.003), (0.0, 0.025, 0.036), SCREEN, bevel=0.001),
        bs.sphere("Led", 0.003, (0.025, 0.05, 0.036), LED, segments=SMALL),
        bc.box("Grip", (0.004, 0.08, 0.02), (0.037, -0.01, 0.0175), PLASTIC, bevel=0.0015),
        bc.box("Ptt", (0.004, 0.03, 0.014), (-0.037, 0.02, 0.0175), PLASTIC, bevel=0.0015),
        bs.cylinder("AntennaBase", 0.009, 0.02, (0.02, 0.085, 0.015), PLASTIC, rotation=ALONG_Y, segments=16),
        bs.cylinder("Antenna", 0.005, 0.06, (0.02, 0.125, 0.015), PLASTIC, rotation=ALONG_Y, segments=12),
        bs.sphere("Tip", 0.006, (0.02, 0.155, 0.015), PLASTIC, segments=SMALL),
    ]
    parts += [bc.box(f"Slot{i}", (0.045, 0.003, 0.002), (0.0, -0.06 + i * 0.008, 0.0355), "metal_old", bevel=0.0) for i in range(6)]
    parts += [bs.cylinder(f"Knob{i}", 0.008, 0.012, (-0.02 + i * 0.016, 0.07, 0.04), "metal_old", segments=16) for i in range(2)]
    return parts


def tonic():
    parts = [
        bs.cylinder("Body", 0.035, 0.11, (0.0, 0.0, 0.055), GLASS, segments=28),
        bs.torus("Base", 0.034, 0.003, (0.0, 0.0, 0.003), GLASS),
        bs.cylinder("Label", 0.0355, 0.05, (0.0, 0.0, 0.055), "paper", segments=28),
        bs.torus("LabelTop", 0.0356, 0.0012, (0.0, 0.0, 0.08), RIBBON, segments=(28, 6)),
        bs.torus("LabelBottom", 0.0356, 0.0012, (0.0, 0.0, 0.03), RIBBON, segments=(28, 6)),
        bs.frustum("Shoulder", 0.035, 0.013, 0.03, (0.0, 0.0, 0.125), GLASS, segments=28),
        bs.cylinder("Neck", 0.012, 0.035, (0.0, 0.0, 0.1575), GLASS),
        bs.torus("Lip", 0.012, 0.003, (0.0, 0.0, 0.173), GLASS),
        bs.cylinder("Cork", 0.011, 0.02, (0.0, 0.0, 0.185), "wood_dark"),
        bs.sphere("Wax", 0.013, (0.0, 0.0, 0.192), SEAL, scale=(1.0, 1.0, 0.45), segments=SMALL),
        bs.torus("String", 0.0125, 0.0012, (0.0, 0.0, 0.15), CORD, segments=(20, 6)),
        bc.box("Tag", (0.018, 0.002, 0.026), (0.016, -0.012, 0.13), "paper", bevel=0.0, rotation=(0.0, 0.3, -0.5)),
    ]
    return parts


def old_map():
    parts = [
        bs.cylinder("Roll", 0.025, 0.24, (0.0, 0.0, 0.0265), "paper", rotation=ALONG_X, segments=32),
        bs.cylinder("CoreL", 0.012, 0.002, (-0.1205, 0.0, 0.0265), CRACK, rotation=ALONG_X, segments=16),
        bs.cylinder("CoreR", 0.012, 0.002, (0.1205, 0.0, 0.0265), CRACK, rotation=ALONG_X, segments=16),
        bs.cylinder("Ribbon", 0.0265, 0.015, (0.0, 0.0, 0.0265), RIBBON, rotation=ALONG_X, segments=32),
        bs.torus("LoopL", 0.012, 0.003, (-0.012, -0.022, 0.05), RIBBON, rotation=(0.0, 0.6, 0.0)),
        bs.torus("LoopR", 0.012, 0.003, (0.012, -0.022, 0.05), RIBBON, rotation=(0.0, -0.6, 0.0)),
        bs.cylinder("Seal", 0.009, 0.004, (0.0, -0.027, 0.03), SEAL, rotation=ALONG_Y, segments=16),
    ]
    for i, (y, pitch) in enumerate(((0.045, 0.0), (0.085, 0.12), (0.118, 0.35))):
        parts.append(bc.box(f"Flap{i}", (0.2, 0.04, 0.002), (0.0, y, 0.001 + i * 0.004), "paper", bevel=0.0, rotation=(pitch, 0.0, 0.0)))
    parts += [bc.box(f"Ink{i}", (0.05, 0.002, 0.0005), (-0.05 + i * 0.05, 0.05 + i * 0.012, 0.0023), CRACK, bevel=0.0, rotation=(0.0, 0.0, 0.4 * i)) for i in range(3)]
    return parts


def chamomile_tea():
    parts = [
        bs.frustum("Saucer", 0.06, 0.075, 0.012, (0.0, 0.0, 0.006), PORCELAIN, segments=32),
        bs.torus("SaucerRim", 0.074, 0.003, (0.0, 0.0, 0.012), PORCELAIN, segments=(32, 6)),
        bs.frustum("Foot", 0.03, 0.033, 0.006, (0.0, 0.0, 0.015), PORCELAIN, segments=24),
        bs.frustum("Cup", 0.035, 0.045, 0.065, (0.0, 0.0, 0.0445), PORCELAIN, segments=32),
        bs.torus("CupRim", 0.045, 0.0025, (0.0, 0.0, 0.077), PORCELAIN, segments=(32, 6)),
        bs.cylinder("Tea", 0.042, 0.002, (0.0, 0.0, 0.07), TEA, segments=32),
        bs.torus("Handle", 0.018, 0.005, (0.052, 0.0, 0.045), PORCELAIN, rotation=ALONG_Y),
        bc.box("SpoonHandle", (0.006, 0.07, 0.002), (-0.035, -0.035, 0.014), "metal_old", bevel=0.0, rotation=(0.0, 0.0, 0.5)),
        bs.sphere("SpoonBowl", 0.01, (-0.012, -0.072, 0.014), "metal_old", scale=(1.0, 1.4, 0.3), segments=SMALL),
    ]
    for i, (x, y) in enumerate(((0.012, 0.01), (-0.016, 0.004), (0.002, -0.018))):
        parts.append(bs.cylinder(f"Petals{i}", 0.008, 0.001, (x, y, 0.0715), PETAL, segments=10))
        parts.append(bs.sphere(f"Heart{i}", 0.003, (x, y, 0.0725), YOLK, scale=(1.0, 1.0, 0.6), segments=(8, 6)))
    return parts


def cracked_doll():
    parts = [
        bs.frustum("Dress", 0.045, 0.02, 0.09, (0.0, 0.0, 0.045), "fabric", segments=24),
        bs.torus("Frill", 0.044, 0.004, (0.0, 0.0, 0.006), "fabric", segments=(24, 6)),
        bs.torus("Sash", 0.027, 0.003, (0.0, 0.0, 0.07), RIBBON, segments=(20, 6)),
        bs.cylinder("Torso", 0.018, 0.03, (0.0, 0.0, 0.105), PORCELAIN),
        bs.torus("Collar", 0.017, 0.003, (0.0, 0.0, 0.12), "fabric", segments=(20, 6)),
        bs.sphere("Head", 0.035, (0.0, 0.0, 0.155), PORCELAIN),
        bs.sphere("Hair", 0.037, (0.0, 0.006, 0.168), "wood_dark", scale=(1.0, 1.0, 0.6)),
        bs.sphere("EyeL", 0.004, (-0.012, -0.032, 0.16), CRACK, segments=SMALL),
        bs.sphere("EyeR", 0.004, (0.012, -0.032, 0.16), CRACK, segments=SMALL),
        bs.cylinder("ArmL", 0.008, 0.06, (-0.03, 0.0, 0.09), PORCELAIN, rotation=(0.0, 0.4, 0.0)),
        bs.cylinder("ArmR", 0.008, 0.06, (0.03, 0.0, 0.09), PORCELAIN, rotation=(0.0, -0.4, 0.0)),
        bs.sphere("HandL", 0.009, (-0.042, 0.0, 0.063), PORCELAIN, segments=SMALL),
        bs.sphere("HandR", 0.009, (0.042, 0.0, 0.063), PORCELAIN, segments=SMALL),
        bc.box("Crack", (0.003, 0.004, 0.045), (0.008, -0.033, 0.158), CRACK, bevel=0.0, rotation=(0.0, 0.3, 0.0)),
        bc.box("CrackBranch", (0.002, 0.004, 0.02), (0.016, -0.031, 0.168), CRACK, bevel=0.0, rotation=(0.0, -0.5, 0.0)),
    ]
    parts += [bs.sphere(f"Curl{i}", 0.011, (math.cos(a) * 0.034, 0.01 + math.sin(a) * 0.012, 0.14), "wood_dark", segments=SMALL)
              for i, a in enumerate((0.2, 1.2, 1.94, 2.94))]
    return parts


def black_candle():
    parts = [
        bs.cylinder("Dish", 0.05, 0.008, (0.0, 0.0, 0.004), "metal_old", segments=32),
        bs.torus("DishRim", 0.05, 0.004, (0.0, 0.0, 0.009), "metal_old", segments=(32, 8)),
        bs.torus("Ring", 0.014, 0.003, (0.062, 0.0, 0.018), "metal_old", rotation=ALONG_Y),
        bs.frustum("Socket", 0.022, 0.02, 0.02, (0.0, 0.0, 0.018), "metal_old", segments=24),
        bs.cylinder("Candle", 0.018, 0.12, (0.0, 0.0, 0.072), WAX, segments=24),
        bs.torus("Crater", 0.016, 0.003, (0.0, 0.0, 0.131), WAX, segments=(24, 6)),
        bs.cylinder("Wick", 0.002, 0.012, (0.0, 0.0, 0.138), CRACK, rotation=(0.0, 0.25, 0.0)),
    ]
    drips = ((0.017, 0.0, 0.11, 2.0), (-0.012, 0.012, 0.115, 1.6), (0.0, -0.017, 0.1, 2.4), (-0.016, -0.006, 0.09, 1.4), (0.01, 0.014, 0.08, 2.0))
    parts += [bs.sphere(f"Drip{i}", 0.006, (x, y, z), WAX, scale=(0.6, 1.0, s), segments=SMALL) for i, (x, y, z, s) in enumerate(drips)]
    return parts


def rusted_key():
    parts = [
        bs.torus("BowL", 0.016, 0.005, (-0.095, 0.014, 0.008), "metal_old"),
        bs.torus("BowR", 0.016, 0.005, (-0.095, -0.014, 0.008), "metal_old"),
        bs.torus("BowTop", 0.016, 0.005, (-0.118, 0.0, 0.008), "metal_old"),
        bs.sphere("BowHub", 0.008, (-0.1, 0.0, 0.008), "metal_old", segments=SMALL),
        bs.torus("Collar0", 0.0068, 0.0015, (-0.075, 0.0, 0.008), "metal_old", rotation=ALONG_X, segments=(16, 6)),
        bs.torus("Collar1", 0.0068, 0.0015, (-0.065, 0.0, 0.008), "metal_old", rotation=ALONG_X, segments=(16, 6)),
        bs.cylinder("Shaft", 0.007, 0.15, (0.0, 0.0, 0.008), "metal_old", rotation=ALONG_X, segments=16),
        bs.sphere("Tip", 0.0075, (0.075, 0.0, 0.008), "metal_old", segments=SMALL),
        bs.torus("Hanger", 0.02, 0.0025, (-0.135, 0.0, 0.003), "metal_old", segments=(20, 6)),
    ]
    parts += [bc.box(f"Bit{i}", (0.01, 0.03 - 0.008 * (i % 2), 0.01), (0.05 + i * 0.011, -0.016 + 0.004 * (i % 2), 0.008), "metal_old", bevel=0.002) for i in range(3)]
    return parts


def bone_whistle():
    parts = [
        bs.cylinder("Tube", 0.011, 0.11, (0.0, 0.0, 0.016), BONE, rotation=ALONG_X, segments=24),
        bs.sphere("KnobL", 0.016, (-0.055, 0.0, 0.016), BONE),
        bs.sphere("KnobR", 0.016, (0.055, 0.0, 0.016), BONE),
        bc.box("Mouth", (0.012, 0.014, 0.004), (-0.068, 0.0, 0.026), CRACK, bevel=0.0),
        bs.torus("Cord", 0.03, 0.0015, (0.0, 0.03, 0.002), CORD, segments=(24, 6)),
        bs.sphere("BeadL", 0.004, (-0.012, 0.058, 0.003), "wood_dark", segments=SMALL),
        bs.sphere("BeadR", 0.004, (0.012, 0.058, 0.003), "wood_dark", segments=SMALL),
    ]
    parts += [bs.torus(f"Carve{i}", 0.0112, 0.0015, (x, 0.0, 0.016), CRACK, rotation=ALONG_X, segments=(24, 6)) for i, x in enumerate((-0.035, 0.0, 0.035))]
    parts += [bc.box(f"Hole{i}", (0.006, 0.004, 0.004), (x, 0.0, 0.027), CRACK, bevel=0.0) for i, x in enumerate((-0.02, 0.01, 0.025))]
    return parts


def heart_slab(name, width, length, thickness, bottom, spec, points=48):
    """Flat heart with its point toward +Y, standing on `bottom`; caps are fans from an inner point."""
    bm = bmesh.new()
    rings = ([], [])
    for i in range(points):
        t = 2 * math.pi * i / points
        x = 16 * math.sin(t) ** 3 * width / 32
        y = -(13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t) + 2.5) * length / 29
        rings[0].append(bm.verts.new((x, y, 0.0)))
        rings[1].append(bm.verts.new((x, y, thickness)))
    low, high = bm.verts.new((0.0, 0.0, 0.0)), bm.verts.new((0.0, 0.0, thickness))
    for i in range(points):
        j = (i + 1) % points
        bm.faces.new((low, rings[0][j], rings[0][i]))
        bm.faces.new((high, rings[1][i], rings[1][j]))
        bm.faces.new((rings[0][i], rings[0][j], rings[1][j], rings[1][i]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return bs._finish(name, bm, (0.0, 0.0, bottom), spec, (0.0, 0.0, 0.0), False, 0.25)


def planchette():
    parts = [
        heart_slab("Board", 0.1, 0.125, 0.01, 0.008, "wood_dark"),
        bs.torus("Inlay", 0.024, 0.0012, (0.0, 0.0, 0.018), "metal_old", segments=(32, 6)),
        bs.torus("Rim", 0.014, 0.0025, (0.0, 0.0, 0.0195), "metal_old"),
        bs.sphere("Lens", 0.013, (0.0, 0.0, 0.0195), LENS, scale=(1.0, 1.0, 0.15)),
    ]
    parts += [bs.cylinder(f"Leg{i}", 0.005, 0.008, (x, y, 0.004), FELT, segments=16)
              for i, (x, y) in enumerate(((-0.03, -0.035), (0.03, -0.035), (0.0, 0.04)))]
    parts += [bs.sphere(f"Stud{i}", 0.003, (x, y, 0.0185), "metal_old", segments=SMALL)
              for i, (x, y) in enumerate(((-0.03, -0.035), (0.03, -0.035), (0.0, 0.04)))]
    return parts


MODELS = {
    "spare_walkie": spare_walkie, "tonic": tonic, "old_map": old_map, "chamomile_tea": chamomile_tea,
    "cracked_doll": cracked_doll, "black_candle": black_candle, "rusted_key": rusted_key,
    "bone_whistle": bone_whistle, "planchette": planchette,
}

if __name__ == "__main__":
    folder = bc.output_path()
    for card_id, build in MODELS.items():
        bc.reset_scene()
        bc.join(card_id, build())
        bc.export_fbx(os.path.join(folder, f"{card_id}.fbx"))
