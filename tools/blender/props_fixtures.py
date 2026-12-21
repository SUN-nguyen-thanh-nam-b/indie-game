"""Large room pieces: bed, stove, bath, chapel pieces, crib, fireplace, rug, painting and the kitchen counter.

Same conventions as props_furniture: Unity space, floor centre on the origin, back against the wall at -Z.
The kitchen counter is a frame around the kitchen's six drawers (x +-1.8 m, 0.8-1.0 m high).
"""
import unity_space as us
from props_furniture import legs

WOOD = "wood_dark"
IRON = "metal_old"
PORCELAIN = ("porcelain", (0.88, 0.86, 0.8))
LINEN = ("linen", (0.78, 0.76, 0.7))
CLOTH_RED = ("cloth_red", (0.3, 0.05, 0.05))
SOOT = ("soot", (0.03, 0.03, 0.03))


def bed():
    parts = [
        us.box("Headboard", (1.6, 1.0, 0.06), (0.0, 0.5, -1.02), WOOD),
        us.box("Footboard", (1.6, 0.6, 0.06), (0.0, 0.3, 1.02), WOOD),
        us.box("RailL", (0.05, 0.2, 2.0), (-0.775, 0.3, 0.0), WOOD),
        us.box("RailR", (0.05, 0.2, 2.0), (0.775, 0.3, 0.0), WOOD),
        us.box("Mattress", (1.5, 0.22, 1.95), (0.0, 0.46, 0.0), LINEN, bevel=0.03),
        us.box("Blanket", (1.52, 0.04, 1.2), (0.0, 0.585, 0.35), "fabric", bevel=0.01),
    ]
    parts += [us.box(f"Pillow{i}", (0.6, 0.1, 0.35), (x, 0.62, -0.75), LINEN, bevel=0.04) for i, x in enumerate((-0.35, 0.35))]
    return parts


def stove():
    return legs(0.06, 0.05, 0.35, 0.27, IRON) + [
        us.box("Body", (0.8, 0.8, 0.6), (0.0, 0.45, -0.025), IRON),
        us.box("Plate", (0.8, 0.05, 0.65), (0.0, 0.875, 0.0), SOOT),
        us.box("Door", (0.5, 0.35, 0.02), (0.0, 0.35, 0.285), SOOT),
        us.rod("Handle", 0.012, 0.3, (0.0, 0.56, 0.3), IRON, axis="x"),
        us.rod("BurnerL", 0.11, 0.02, (-0.2, 0.9, 0.0), SOOT),
        us.rod("BurnerR", 0.11, 0.02, (0.2, 0.9, 0.0), SOOT),
    ]


def bathtub():
    parts = [
        us.box("Floor", (1.6, 0.05, 0.7), (0.0, 0.125, 0.0), PORCELAIN),
        us.box("Front", (1.7, 0.5, 0.05), (0.0, 0.35, 0.375), PORCELAIN, bevel=0.02),
        us.box("Back", (1.7, 0.5, 0.05), (0.0, 0.35, -0.375), PORCELAIN, bevel=0.02),
        us.box("EndL", (0.05, 0.5, 0.8), (-0.825, 0.35, 0.0), PORCELAIN, bevel=0.02),
        us.box("EndR", (0.05, 0.5, 0.8), (0.825, 0.35, 0.0), PORCELAIN, bevel=0.02),
        us.rod("Tap", 0.015, 0.15, (-0.76, 0.56, 0.0), IRON, axis="x"),
    ]
    parts += [us.ball(f"Foot{i}", 0.05, (x, 0.05, z), IRON) for i, (x, z) in enumerate(((-0.7, -0.3), (0.7, -0.3), (-0.7, 0.3), (0.7, 0.3)))]
    return parts


def pew():
    return [
        us.box("Seat", (2.28, 0.06, 0.45), (0.0, 0.45, 0.07), WOOD),
        us.box("Back", (2.28, 0.5, 0.05), (0.0, 0.7, -0.275), WOOD),
        us.box("EndL", (0.06, 0.95, 0.6), (-1.17, 0.475, 0.0), WOOD),
        us.box("EndR", (0.06, 0.95, 0.6), (1.17, 0.475, 0.0), WOOD),
        us.box("Kneeler", (2.28, 0.06, 0.12), (0.0, 0.12, 0.2), WOOD),
    ]


def altar():
    return [
        us.box("Base", (1.4, 0.92, 0.6), (0.0, 0.46, 0.0), "stone"),
        us.box("Slab", (1.6, 0.08, 0.7), (0.0, 0.96, 0.0), "stone"),
        us.box("Cloth", (0.5, 0.6, 0.01), (0.0, 0.6, 0.305), CLOTH_RED, bevel=0.0),
    ]


def crib():
    parts = [us.box(f"Post{i}", (0.05, 1.0, 0.05), (x, 0.5, z), WOOD)
             for i, (x, z) in enumerate(((-0.625, -0.325), (0.625, -0.325), (-0.625, 0.325), (0.625, 0.325)))]
    parts += [
        us.box("EndL", (0.03, 0.7, 0.6), (-0.625, 0.6, 0.0), WOOD),
        us.box("EndR", (0.03, 0.7, 0.6), (0.625, 0.6, 0.0), WOOD),
        us.box("Mattress", (1.2, 0.1, 0.6), (0.0, 0.35, 0.0), LINEN, bevel=0.02),
    ]
    for side, z in (("F", 0.325), ("B", -0.325)):
        parts.append(us.box(f"Top{side}", (1.2, 0.04, 0.03), (0.0, 0.98, z), WOOD))
        parts.append(us.box(f"Low{side}", (1.2, 0.04, 0.03), (0.0, 0.3, z), WOOD))
        parts += [us.rod(f"Bar{side}{i}", 0.01, 0.66, (-0.5 + i * 0.1, 0.64, z), WOOD, segments=6) for i in range(11)]
    return parts


def fireplace():
    return [
        us.box("PillarL", (0.3, 1.1, 0.5), (-0.65, 0.55, 0.0), "stone"),
        us.box("PillarR", (0.3, 1.1, 0.5), (0.65, 0.55, 0.0), "stone"),
        us.box("Lintel", (1.0, 0.25, 0.5), (0.0, 0.975, 0.0), "stone"),
        us.box("Mantel", (1.6, 0.08, 0.5), (0.0, 1.14, 0.0), WOOD),
        us.box("Breast", (1.4, 0.12, 0.45), (0.0, 1.24, -0.025), "stone"),
        us.box("Hearth", (1.0, 0.04, 0.5), (0.0, 0.02, 0.0), "stone"),
        us.box("Firebox", (1.0, 0.85, 0.05), (0.0, 0.425, -0.225), SOOT),
        us.rod("LogA", 0.05, 0.6, (0.0, 0.09, 0.0), WOOD, axis="x"),
        us.rod("LogB", 0.045, 0.5, (0.05, 0.17, -0.03), WOOD, axis="x"),
    ]


def rug():
    return [
        us.box("Rug", (3.0, 0.008, 2.0), (0.0, 0.004, 0.0), CLOTH_RED, bevel=0.0),
        us.box("Field", (2.6, 0.002, 1.6), (0.0, 0.009, 0.0), ("rug_field", (0.18, 0.1, 0.06)), bevel=0.0),
    ]


def painting_frame():
    return [
        us.box("Frame", (1.0, 0.8, 0.04), (0.0, 0.4, -0.005), WOOD),
        us.box("Canvas", (0.84, 0.64, 0.01), (0.0, 0.4, 0.02), ("canvas_dark", (0.12, 0.1, 0.08)), bevel=0.0),
    ]


def kitchen_counter():
    parts = [
        us.box("Base", (3.6, 0.8, 0.5), (0.0, 0.4, -0.01), WOOD),
        us.box("EndL", (0.04, 1.0, 0.5), (-1.82, 0.5, -0.01), WOOD),
        us.box("EndR", (0.04, 1.0, 0.5), (1.82, 0.5, -0.01), WOOD),
        us.box("Top", (3.68, 0.04, 0.52), (0.0, 1.02, 0.0), "stone"),
    ]
    for i in range(6):
        x = -1.5 + i * 0.6
        parts.append(us.box(f"Door{i}", (0.54, 0.62, 0.01), (x, 0.42, 0.245), WOOD))
        parts.append(us.rod(f"Knob{i}", 0.012, 0.02, (x + 0.2, 0.62, 0.255), IRON, axis="z"))
    return parts


MODELS = {
    "bed": bed, "stove": stove, "bathtub": bathtub, "pew": pew, "altar": altar, "crib": crib,
    "fireplace": fireplace, "rug": rug, "painting_frame": painting_frame, "kitchen_counter": kitchen_counter,
}
