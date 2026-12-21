"""Victorian furniture with colliders: seats, clock, piano, cases, mirror, hall stand and parlour pieces.

Same conventions as props_furniture: Unity space, floor centre on the origin, back against the wall at -Z.
Sizes match PropSizes in the game code (RoomDressingTests checks the exported bounds).
"""
import random

import unity_space as us
from props_clutter import book_row, flat
from props_furniture import legs

WOOD = "wood_dark"
IRON = "metal_old"
PORCELAIN = ("porcelain", (0.88, 0.86, 0.8))
MARBLE = ("marble", (0.8, 0.79, 0.75))
GLASS = ("mirror_glass", (0.5, 0.55, 0.58))
LINEN = ("linen", (0.78, 0.76, 0.7))
VELVET = ("velvet_green", (0.1, 0.18, 0.1))


def sofa():
    parts = legs(0.06, 0.1, 0.88, 0.36) + [
        us.box("Back", (1.9, 0.8, 0.18), (0.0, 0.5, -0.335), VELVET, bevel=0.03),
        us.box("Base", (1.66, 0.25, 0.67), (0.0, 0.225, 0.08), VELVET, bevel=0.02),
    ]
    parts += [us.box(f"Arm{i}", (0.12, 0.6, 0.85), (x, 0.4, 0.0), VELVET, bevel=0.03) for i, x in enumerate((-0.89, 0.89))]
    parts += [us.box(f"Cushion{i}", (0.54, 0.1, 0.6), (x, 0.4, 0.1), "fabric", bevel=0.02) for i, x in enumerate((-0.56, 0.0, 0.56))]
    return parts


def wingback_chair():
    parts = legs(0.05, 0.12, 0.33, 0.33) + [
        us.box("Seat", (0.65, 0.3, 0.75), (0.0, 0.27, 0.05), "leather", bevel=0.02),
        us.box("Back", (0.75, 1.08, 0.16), (0.0, 0.66, -0.345), "leather", bevel=0.03),
        us.box("Cushion", (0.6, 0.1, 0.6), (0.0, 0.47, 0.1), "fabric", bevel=0.02),
    ]
    for i, x in enumerate((-0.375, 0.375)):
        parts.append(us.box(f"Wing{i}", (0.1, 0.55, 0.35), (x, 0.9, -0.25), "leather", bevel=0.02))
        parts.append(us.box(f"Arm{i}", (0.1, 0.35, 0.7), (x, 0.47, 0.075), "leather", bevel=0.02))
    return parts


def grandfather_clock():
    return [
        us.box("Plinth", (0.55, 0.3, 0.35), (0.0, 0.15, 0.0), WOOD),
        us.box("Trunk", (0.42, 1.2, 0.28), (0.0, 0.9, -0.035), WOOD),
        us.box("Window", (0.2, 0.6, 0.01), (0.0, 0.95, 0.11), ("clock_glass", (0.06, 0.07, 0.08)), bevel=0.0),
        us.box("Hood", (0.52, 0.5, 0.32), (0.0, 1.75, -0.015), WOOD),
        us.box("Crown", (0.55, 0.1, 0.35), (0.0, 2.05, 0.0), WOOD),
        us.rod("Face", 0.18, 0.02, (0.0, 1.75, 0.155), PORCELAIN, axis="z", segments=24),
        flat("HandHour", (0.02, 0.1, 0.005), (0.0, 1.79, 0.168), IRON),
        flat("HandMinute", (0.13, 0.015, 0.005), (0.05, 1.75, 0.17), IRON),
    ]


def upright_piano():
    parts = [
        us.box("Body", (1.5, 1.3, 0.4), (0.0, 0.65, -0.1), WOOD),
        us.box("Keybed", (1.4, 0.08, 0.25), (0.0, 0.75, 0.175), WOOD),
        flat("Keys", (1.3, 0.03, 0.15), (0.0, 0.805, 0.2), PORCELAIN),
        us.box("Desk", (1.0, 0.3, 0.04), (0.0, 1.0, 0.12), WOOD),
    ]
    parts += [us.box(f"Leg{i}", (0.08, 0.71, 0.08), (x, 0.355, 0.26), WOOD) for i, x in enumerate((-0.65, 0.65))]
    parts += [flat(f"Black{i}", (0.012, 0.012, 0.08), (-0.6 + i * 0.06, 0.825, 0.16), ("ebony", (0.03, 0.03, 0.03))) for i in range(21)]
    return parts


def bookcase():
    rng = random.Random(5)
    parts = [us.box(f"End{i}", (0.04, 2.0, 0.4), (x, 1.0, 0.0), WOOD) for i, x in enumerate((-0.58, 0.58))]
    parts.append(us.box("Back", (1.12, 2.0, 0.02), (0.0, 1.0, -0.19), WOOD))
    shelves = (0.0, 0.42, 0.82, 1.22, 1.62)
    parts += [us.box(f"Board{i}", (1.12, 0.03, 0.38), (0.0, y + 0.015, 0.01), WOOD) for i, y in enumerate(shelves)]
    parts.append(us.box("Cornice", (1.2, 0.06, 0.4), (0.0, 1.97, 0.0), WOOD))
    for i, floor in enumerate(shelves[:-1]):
        parts += book_row(f"Row{i}_", -0.55, 0.55, floor + 0.03, 0.34, 0.24, rng, z=-0.04)
    return parts


def standing_mirror():
    parts = [
        us.box("Frame", (0.5, 1.2, 0.04), (0.0, 1.15, 0.0), WOOD),
        flat("Glass", (0.44, 1.12, 0.01), (0.0, 1.15, 0.022), GLASS),
    ]
    for i, x in enumerate((-0.325, 0.325)):
        parts.append(us.box(f"Foot{i}", (0.06, 0.05, 0.5), (x, 0.025, 0.0), WOOD))
        parts.append(us.box(f"Post{i}", (0.05, 1.69, 0.05), (x, 0.895, 0.0), WOOD))
        parts.append(us.ball(f"Finial{i}", 0.03, (x, 1.77, 0.0), WOOD))
    return parts


def coat_rack():
    parts = [
        us.box("FootX", (0.5, 0.04, 0.06), (0.0, 0.02, 0.0), WOOD),
        us.box("FootZ", (0.06, 0.04, 0.5), (0.0, 0.02, 0.0), WOOD),
        us.rod("Pole", 0.025, 1.75, (0.0, 0.915, 0.0), WOOD),
        us.ball("Top", 0.04, (0.0, 1.81, 0.0), WOOD),
        us.box("Coat", (0.4, 0.9, 0.15), (0.0, 1.2, 0.1), ("coat_wool", (0.15, 0.13, 0.12)), bevel=0.04),
    ]
    parts += [flat(f"Hook{i}", size, (0.0, 1.7, 0.0), IRON) for i, size in enumerate(((0.3, 0.03, 0.03), (0.03, 0.03, 0.3)))]
    return parts


def pedestal_bust():
    return [
        us.box("Plinth", (0.4, 0.08, 0.4), (0.0, 0.04, 0.0), MARBLE),
        us.rod("Column", 0.12, 1.0, (0.0, 0.58, 0.0), MARBLE, segments=16),
        us.box("Capital", (0.36, 0.06, 0.36), (0.0, 1.11, 0.0), MARBLE),
        us.box("Shoulders", (0.34, 0.14, 0.18), (0.0, 1.21, 0.0), MARBLE, bevel=0.04),
        us.rod("NeckBust", 0.05, 0.08, (0.0, 1.32, 0.0), MARBLE, segments=12),
        us.ball("Head", 0.11, (0.0, 1.47, 0.0), MARBLE, scale=(0.85, 1.15, 0.95)),
    ]


def potted_palm():
    leaf = ("leaf_green", (0.12, 0.22, 0.08))
    parts = [
        us.cone("Pot", 0.2, 0.25, 0.4, (0.0, 0.2, 0.0), ("terracotta", (0.45, 0.24, 0.15))),
        us.rod("Trunk", 0.03, 0.8, (0.0, 0.8, 0.0), ("bark", (0.3, 0.22, 0.12)), segments=10),
        us.ball("Crown", 0.2, (0.0, 1.6, 0.0), leaf, scale=(0.6, 0.5, 0.6)),
    ]
    for i, (x, z, y) in enumerate(((0.2, 0.0, 1.35), (-0.2, 0.0, 1.4), (0.0, 0.2, 1.45), (0.0, -0.2, 1.3))):
        scale = (1.0, 0.15, 0.3) if x else (0.3, 0.15, 1.0)
        parts.append(us.ball(f"Leaf{i}", 0.2, (x, y, z), leaf, scale=scale))
    return parts


def covered_chair():
    return [
        us.box("Seat", (0.75, 0.5, 0.75), (0.0, 0.25, 0.0), LINEN, bevel=0.06),
        us.box("Back", (0.7, 0.5, 0.2), (0.0, 0.75, -0.275), LINEN, bevel=0.06),
        us.box("Fold", (0.5, 0.06, 0.4), (0.05, 0.53, 0.1), LINEN, bevel=0.03),
    ]


MODELS = {
    "sofa": sofa, "wingback_chair": wingback_chair, "grandfather_clock": grandfather_clock, "upright_piano": upright_piano,
    "bookcase": bookcase, "standing_mirror": standing_mirror, "coat_rack": coat_rack, "pedestal_bust": pedestal_bust,
    "potted_palm": potted_palm, "covered_chair": covered_chair,
}
