"""Victorian nursery toys: porcelain doll, music box, doll pram, pull-along horse, dollhouse, drum, top, child's chair.

Unity space, front towards +Z; `us.settle` puts each model's floor centre on the origin.
Only art-role materials, so every part takes the haunted shader and its wear colours.
The seated, bonneted doll is meant to read apart from the standing cracked_doll pickup.
"""
import math

import unity_space as us

WOOD = "wood_dark"
PAINT = "porcelain"
GOWN = "fabric_jacquard"
TRIM = "fabric_velvet"
HAIR = "leather"
DARK = "leather"


def wheel(name, radius, center, spokes=8, spec="metal_old"):
    x, y, z = center
    parts = [us.ring(f"{name}Rim", radius, radius * 0.07, center, spec, axis="z", segments=(24, 6)),
             us.rod(f"{name}Hub", radius * 0.14, 0.03, center, spec, axis="z", segments=10)]
    parts += [us.rolled_box(f"{name}Spoke{i}", (0.008, radius * 2, 0.008), (x, y, z), spec, roll=math.pi * i / spokes, bevel=0.0)
              for i in range(spokes // 2)]
    return parts


def porcelain_doll():
    parts = [
        us.ball("Skirt", 0.1, (0.0, 0.06, 0.02), GOWN, scale=(1.0, 0.6, 1.2), segments=(12, 6)),
        us.cone("Bodice", 0.07, 0.048, 0.12, (0.0, 0.16, -0.01), GOWN, segments=14),
        us.ring("Lace", 0.045, 0.008, (0.0, 0.22, -0.01), "fabric", segments=(12, 3)),
        us.rod("Neck", 0.02, 0.03, (0.0, 0.235, -0.005), PAINT, segments=10),
        us.ball("Head", 0.05, (0.0, 0.28, 0.0), PAINT, scale=(0.95, 1.05, 0.95), segments=(12, 8)),
        us.ball("Bonnet", 0.06, (0.0, 0.292, -0.014), "fabric", scale=(1.0, 1.0, 0.85), segments=(12, 6)),
        us.ring("Brim", 0.054, 0.012, (0.0, 0.287, 0.02), "fabric", axis="z", segments=(12, 4)),
        us.box("Bow", (0.05, 0.02, 0.012), (0.0, 0.232, 0.043), TRIM, bevel=0.0),
    ]
    for i, side in enumerate((-1, 1)):
        parts += [
            us.rod(f"Leg{i}", 0.018, 0.1, (side * 0.04, 0.02, 0.15), PAINT, axis="z", segments=8),
            us.ball(f"Boot{i}", 0.022, (side * 0.04, 0.022, 0.205), DARK, scale=(1.0, 1.0, 1.4), segments=(6, 4)),
            us.rod(f"Sleeve{i}", 0.017, 0.1, (side * 0.076, 0.15, 0.015), GOWN, segments=8),
            us.ball(f"Hand{i}", 0.016, (side * 0.076, 0.094, 0.03), PAINT, segments=(8, 5)),
            us.ball(f"Eye{i}", 0.006, (side * 0.017, 0.287, 0.045), DARK, segments=(6, 3)),
            us.ball(f"Curl{i}", 0.016, (side * 0.045, 0.255, 0.0), HAIR, segments=(8, 5)),
        ]
    return us.settle(parts)


def music_box():
    parts = [
        us.box("Case", (0.2, 0.08, 0.14), (0.0, 0.05, 0.0), WOOD, bevel=0.004),
        us.box("Plinth", (0.21, 0.012, 0.15), (0.0, 0.006, 0.0), WOOD, bevel=0.002),
        us.box("Lining", (0.18, 0.004, 0.12), (0.0, 0.088, 0.0), TRIM, bevel=0.0),
        us.tilted_box("Lid", (0.2, 0.14, 0.012), (0.0, 0.158, -0.08), WOOD, pitch=-0.22, bevel=0.003),
        us.tilted_box("LidPanel", (0.17, 0.11, 0.004), (0.0, 0.158, -0.072), TRIM, pitch=-0.22, bevel=0.0),
        us.rod("Cylinder", 0.012, 0.1, (0.0, 0.1, -0.02), "brass", axis="x", segments=12),
        us.box("Comb", (0.1, 0.004, 0.03), (0.0, 0.094, 0.015), "brass", bevel=0.0),
        us.box("Escutcheon", (0.02, 0.025, 0.004), (0.0, 0.06, 0.071), "brass", bevel=0.0),
        us.rod("Key", 0.004, 0.025, (0.112, 0.05, 0.0), "brass", axis="x", segments=8),
        us.box("KeyBow", (0.004, 0.03, 0.018), (0.126, 0.05, 0.0), "brass", bevel=0.0),
    ]
    parts += [us.ball(f"Foot{i}", 0.009, (sx * 0.09, 0.006, sz * 0.06), "brass", segments=(8, 4))
              for i, (sx, sz) in enumerate(((-1, -1), (1, -1), (-1, 1), (1, 1)))]
    return us.settle(parts)


def doll_pram():
    parts = [
        us.box("Body", (0.56, 0.2, 0.36), (0.0, 0.5, 0.0), DARK, bevel=0.04),
        us.box("Blanket", (0.4, 0.03, 0.3), (-0.05, 0.6, 0.0), GOWN, bevel=0.012),
        us.ball("Pillow", 0.08, (-0.18, 0.62, 0.0), "fabric", scale=(0.8, 0.4, 1.4)),
        us.arch("Hood", 0.2, 0.18, 0.2, (-0.17, 0.6, 0.0), DARK, segments=14),
        us.ring("HoodRib", 0.18, 0.008, (-0.07, 0.6, 0.0), DARK, axis="x", segments=(24, 4)),
        us.rolled_box("HandleL", (0.03, 0.42, 0.02), (0.36, 0.68, -0.15), WOOD, roll=-0.75),
        us.rolled_box("HandleR", (0.03, 0.42, 0.02), (0.36, 0.68, 0.15), WOOD, roll=-0.75),
        us.rod("Grip", 0.016, 0.36, (0.5, 0.83, 0.0), WOOD, axis="z", segments=10),
    ]
    for i, z in enumerate((-0.15, 0.15)):
        parts.append(us.rod(f"Chassis{i}", 0.01, 0.62, (0.0, 0.33, z), "metal_old", axis="x", segments=8))
        parts += [us.ring(f"Spring{i}{j}", 0.05, 0.007, (x, 0.37, z), "metal_old", axis="z", segments=(14, 5))
                  for j, x in enumerate((-0.22, 0.22))]
    for name, x, radius in (("Back", -0.2, 0.2), ("Front", 0.22, 0.14)):
        parts.append(us.rod(f"{name}Axle", 0.008, 0.42, (x, radius, 0.0), "metal_old", axis="z", segments=8))
        for side in (-1, 1):
            parts += wheel(f"{name}{side}", radius, (x, radius, side * 0.2))
    return us.settle(parts)


def pull_horse():
    parts = [
        us.box("Platform", (0.36, 0.025, 0.14), (0.0, 0.05, 0.0), WOOD, bevel=0.004),
        us.ball("Body", 0.1, (0.0, 0.25, 0.0), PAINT, scale=(1.2, 0.55, 0.5), segments=(14, 8)),
        us.ball("Neck", 0.05, (0.1, 0.32, 0.0), PAINT, scale=(0.7, 1.4, 0.8), segments=(10, 6)),
        us.ball("Head", 0.045, (0.155, 0.38, 0.0), PAINT, scale=(1.5, 0.8, 0.75), segments=(12, 7)),
        us.box("Mane", (0.09, 0.025, 0.014), (0.085, 0.37, 0.0), HAIR, bevel=0.0),
        us.ball("Tail", 0.03, (-0.13, 0.24, 0.0), HAIR, scale=(0.8, 2.0, 0.6), segments=(8, 5)),
        us.box("Saddle", (0.09, 0.012, 0.11), (-0.005, 0.303, 0.0), TRIM, bevel=0.0),
        us.ring("PullRing", 0.016, 0.003, (0.195, 0.05, 0.0), "brass", axis="x", segments=(10, 4)),
    ]
    for i, side in enumerate((-1, 1)):
        parts.append(us.cone(f"Ear{i}", 0.01, 0.002, 0.03, (0.13, 0.425, side * 0.015), PAINT, segments=8))
        parts.append(us.ball(f"Eye{i}", 0.005, (0.185, 0.39, side * 0.03), DARK, segments=(8, 4)))
        for j, x in enumerate((-0.09, 0.09)):
            parts.append(us.rod(f"Leg{i}{j}", 0.014, 0.15, (x, 0.135, side * 0.035), PAINT, segments=8))
            parts.append(us.rod(f"Wheel{i}{j}", 0.032, 0.014, (x * 1.45, 0.032, side * 0.077), "metal_old", axis="z", segments=10))
    return us.settle(parts)


def dollhouse():
    paper = "wall_paper"
    parts = [
        us.box("Plinth", (0.8, 0.06, 0.45), (0.0, 0.03, 0.0), WOOD),
        us.box("Back", (0.74, 0.66, 0.02), (0.0, 0.39, -0.205), paper, bevel=0.0),
        us.box("Ground", (0.74, 0.02, 0.42), (0.0, 0.07, 0.0), "floor_wood", bevel=0.0),
        us.box("Upper", (0.74, 0.02, 0.42), (0.0, 0.4, 0.0), "floor_wood", bevel=0.0),
        us.box("Ceiling", (0.78, 0.025, 0.44), (0.0, 0.73, 0.0), WOOD),
        us.rolled_box("RoofL", (0.5, 0.02, 0.46), (-0.2, 0.86, 0.0), "stone", roll=0.6),
        us.rolled_box("RoofR", (0.5, 0.02, 0.46), (0.2, 0.86, 0.0), "stone", roll=-0.6),
        us.box("Chimney", (0.06, 0.14, 0.06), (0.22, 0.95, -0.1), "stone"),
        us.box("Bed", (0.16, 0.05, 0.1), (-0.2, 0.44, -0.12), GOWN, bevel=0.008),
        us.box("Headboard", (0.02, 0.1, 0.1), (-0.29, 0.46, -0.12), WOOD),
        us.box("Table", (0.12, 0.01, 0.08), (0.18, 0.13, -0.08), WOOD, bevel=0.0),
        us.rod("TableLeg", 0.008, 0.05, (0.18, 0.105, -0.08), WOOD, segments=8),
        us.box("Sofa", (0.14, 0.05, 0.05), (-0.18, 0.105, -0.16), TRIM, bevel=0.01),
    ]
    for i, x in enumerate((-0.38, 0.38)):
        parts.append(us.box(f"Side{i}", (0.02, 0.66, 0.43), (x, 0.39, 0.0), WOOD))
        parts.append(us.box(f"Window{i}", (0.022, 0.12, 0.1), (x, 0.56, 0.0), PAINT, bevel=0.0))
    parts += [us.box(f"Wall{i}", (0.015, 0.31, 0.39), (0.04, y, -0.01), paper, bevel=0.0) for i, y in enumerate((0.235, 0.565))]
    return us.settle(parts)


def toy_drum():
    parts = [
        us.rod("Shell", 0.11, 0.12, (0.0, 0.08, 0.0), "brass", segments=24),
        us.rod("Head", 0.106, 0.124, (0.0, 0.08, 0.0), "paper", segments=24),
    ]
    parts += [us.ring(f"Hoop{i}", 0.112, 0.01, (0.0, y, 0.0), TRIM, segments=(24, 6)) for i, y in enumerate((0.022, 0.138))]
    parts += [us.rod(f"Cord{i}", 0.003, 0.11, (math.cos(a) * 0.114, 0.08, math.sin(a) * 0.114), "fabric", segments=4)
              for i, a in enumerate(math.tau * k / 10 for k in range(10))]
    for i, (z, yaw) in enumerate(((-0.03, 0.4), (0.03, -0.3))):
        parts.append(us.rolled_box(f"Stick{i}", (0.24, 0.008, 0.008), (0.0, 0.15 + i * 0.008, z), WOOD, yaw=yaw, bevel=0.0))
    return us.settle(parts)


def spinning_top():
    return us.settle([
        us.cone("Point", 0.004, 0.045, 0.06, (0.0, 0.03, 0.0), WOOD, segments=16),
        us.cone("Crown", 0.045, 0.012, 0.03, (0.0, 0.075, 0.0), WOOD, segments=16),
        us.ring("Band", 0.044, 0.004, (0.0, 0.058, 0.0), TRIM, segments=(16, 4)),
        us.rod("Stem", 0.006, 0.035, (0.0, 0.105, 0.0), "brass", segments=8),
    ])


def child_chair():
    parts = [
        us.box("Seat", (0.3, 0.025, 0.28), (0.0, 0.31, 0.01), WOOD, bevel=0.006),
        us.box("TopRail", (0.3, 0.045, 0.025), (0.0, 0.575, -0.13), WOOD, bevel=0.006),
        us.box("Stretcher", (0.26, 0.015, 0.015), (0.0, 0.1, 0.12), WOOD, bevel=0.0),
    ]
    for i, (sx, sz) in enumerate(((-1, -1), (1, -1), (-1, 1), (1, 1))):
        height = 0.6 if sz < 0 else 0.3
        parts.append(us.rod(f"Leg{i}", 0.014, height, (sx * 0.13, height / 2, sz * 0.12), WOOD, segments=10))
    parts += [us.rod(f"Spindle{i}", 0.007, 0.24, (x, 0.44, -0.13), WOOD, segments=8) for i, x in enumerate((-0.07, -0.023, 0.023, 0.07))]
    return us.settle(parts)


MODELS = {
    "porcelain_doll": porcelain_doll, "music_box": music_box, "doll_pram": doll_pram, "pull_horse": pull_horse,
    "dollhouse": dollhouse, "toy_drum": toy_drum, "spinning_top": spinning_top, "child_chair": child_chair,
}
