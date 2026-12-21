"""Item and omen models, one FBX per card id, each joined into one mesh resting on its origin.

blender -b --factory-startup -P tools/blender/build_pickups.py -- Assets/Game/Art/Models/Pickups

Every model fits 0.3 x 0.3 m and 0.2 m high so it lies inside the smallest drawer.
"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import blender_common as bc  # noqa: E402
import blender_shapes as bs  # noqa: E402

PLASTIC = ("plastic_black", (0.04, 0.04, 0.045))
GLASS = ("glass_brown", (0.22, 0.1, 0.03))
PORCELAIN = ("porcelain", (0.88, 0.86, 0.8))
TEA = ("tea", (0.55, 0.38, 0.12))
WAX = ("wax_black", (0.03, 0.03, 0.03))
BONE = ("bone", (0.82, 0.77, 0.64))
RIBBON = ("ribbon_red", (0.45, 0.06, 0.05))
CRACK = ("crack_dark", (0.05, 0.04, 0.04))
HALF_PI = math.pi / 2


def spare_walkie():
    return [
        bc.box("Body", (0.07, 0.15, 0.035), (0.0, 0.0, 0.0175), PLASTIC, bevel=0.006),
        bc.box("Grille", (0.05, 0.05, 0.004), (0.0, -0.035, 0.036), "metal_old", bevel=0.001),
        bs.cylinder("Antenna", 0.006, 0.07, (0.02, 0.11, 0.012), PLASTIC, rotation=(HALF_PI, 0.0, 0.0)),
        bs.cylinder("Knob", 0.008, 0.01, (-0.02, 0.06, 0.04), "metal_old"),
    ]


def tonic():
    return [
        bs.cylinder("Body", 0.035, 0.11, (0.0, 0.0, 0.055), GLASS),
        bs.cylinder("Label", 0.0355, 0.05, (0.0, 0.0, 0.055), "paper"),
        bs.frustum("Shoulder", 0.035, 0.013, 0.03, (0.0, 0.0, 0.125), GLASS),
        bs.cylinder("Neck", 0.012, 0.035, (0.0, 0.0, 0.1575), GLASS),
        bs.cylinder("Cork", 0.011, 0.02, (0.0, 0.0, 0.185), "wood_dark"),
    ]


def old_map():
    return [
        bs.cylinder("Roll", 0.025, 0.24, (0.0, 0.0, 0.0265), "paper", rotation=(0.0, HALF_PI, 0.0)),
        bs.cylinder("Ribbon", 0.0265, 0.015, (0.0, 0.0, 0.0265), RIBBON, rotation=(0.0, HALF_PI, 0.0)),
        bc.box("Flap", (0.2, 0.05, 0.002), (0.0, 0.045, 0.001), "paper", bevel=0.0),
    ]


def chamomile_tea():
    return [
        bs.frustum("Saucer", 0.06, 0.075, 0.012, (0.0, 0.0, 0.006), PORCELAIN),
        bs.frustum("Cup", 0.035, 0.045, 0.065, (0.0, 0.0, 0.0445), PORCELAIN),
        bs.cylinder("Tea", 0.042, 0.002, (0.0, 0.0, 0.07), TEA),
        bs.torus("Handle", 0.018, 0.005, (0.052, 0.0, 0.045), PORCELAIN, rotation=(HALF_PI, 0.0, 0.0)),
    ]


def cracked_doll():
    return [
        bs.frustum("Dress", 0.045, 0.02, 0.09, (0.0, 0.0, 0.045), "fabric"),
        bs.cylinder("Torso", 0.018, 0.03, (0.0, 0.0, 0.105), PORCELAIN),
        bs.sphere("Head", 0.035, (0.0, 0.0, 0.155), PORCELAIN),
        bs.sphere("Hair", 0.037, (0.0, 0.006, 0.168), "wood_dark", scale=(1.0, 1.0, 0.6)),
        bs.cylinder("ArmL", 0.008, 0.06, (-0.03, 0.0, 0.09), PORCELAIN, rotation=(0.0, 0.4, 0.0)),
        bs.cylinder("ArmR", 0.008, 0.06, (0.03, 0.0, 0.09), PORCELAIN, rotation=(0.0, -0.4, 0.0)),
        bc.box("Crack", (0.003, 0.004, 0.045), (0.008, -0.033, 0.158), CRACK, bevel=0.0, rotation=(0.0, 0.3, 0.0)),
    ]


def black_candle():
    return [
        bs.cylinder("Dish", 0.05, 0.012, (0.0, 0.0, 0.006), "metal_old"),
        bs.cylinder("Candle", 0.018, 0.12, (0.0, 0.0, 0.072), WAX),
        bs.cylinder("Wick", 0.002, 0.012, (0.0, 0.0, 0.138), CRACK),
        bs.sphere("Drip", 0.006, (0.017, 0.0, 0.11), WAX, scale=(0.6, 1.0, 2.0)),
    ]


def rusted_key():
    return [
        bs.torus("Bow", 0.03, 0.008, (-0.08, 0.0, 0.008), "metal_old"),
        bs.cylinder("Shaft", 0.007, 0.14, (0.02, 0.0, 0.008), "metal_old", rotation=(0.0, HALF_PI, 0.0)),
        bc.box("Bit0", (0.012, 0.03, 0.01), (0.07, -0.018, 0.008), "metal_old", bevel=0.002),
        bc.box("Bit1", (0.012, 0.02, 0.01), (0.086, -0.013, 0.008), "metal_old", bevel=0.002),
    ]


def bone_whistle():
    return [
        bs.cylinder("Tube", 0.011, 0.11, (0.0, 0.0, 0.016), BONE, rotation=(0.0, HALF_PI, 0.0)),
        bs.sphere("KnobL", 0.016, (-0.055, 0.0, 0.016), BONE),
        bs.sphere("KnobR", 0.016, (0.055, 0.0, 0.016), BONE),
        bc.box("Hole0", (0.006, 0.004, 0.004), (-0.02, 0.0, 0.027), CRACK, bevel=0.0),
        bc.box("Hole1", (0.006, 0.004, 0.004), (0.01, 0.0, 0.027), CRACK, bevel=0.0),
    ]


MODELS = {
    "spare_walkie": spare_walkie, "tonic": tonic, "old_map": old_map, "chamomile_tea": chamomile_tea,
    "cracked_doll": cracked_doll, "black_candle": black_candle, "rusted_key": rusted_key,
    "bone_whistle": bone_whistle,
}

if __name__ == "__main__":
    folder = bc.output_path()
    for card_id, build in MODELS.items():
        bc.reset_scene()
        bc.join(card_id, build())
        bc.export_fbx(os.path.join(folder, f"{card_id}.fbx"))
