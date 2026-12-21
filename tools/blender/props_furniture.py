"""Seats, tables and lamps. Each builder returns parts in Unity space: floor centre on the origin, front towards +Z.

Sizes match RoomDressing.Size in the game code (RoomDressingTests checks the exported bounds).
"""
import unity_space as us

WOOD = "wood_dark"
IRON = "metal_old"


def legs(size, height, half_x, half_z, spec=WOOD):
    return [us.box(f"Leg{i}", (size, height, size), (sx * half_x, height / 2, sz * half_z), spec)
            for i, (sx, sz) in enumerate(((-1, -1), (1, -1), (-1, 1), (1, 1)))]


def chair():
    return legs(0.04, 0.43, 0.2, 0.19) + [
        us.box("Seat", (0.45, 0.04, 0.43), (0.0, 0.45, 0.01), WOOD),
        us.box("Back", (0.45, 0.5, 0.03), (0.0, 0.7, -0.21), WOOD),
        us.box("Rail", (0.37, 0.06, 0.02), (0.0, 0.85, -0.2), WOOD),
    ]


def armchair():
    return legs(0.06, 0.1, 0.35, 0.35) + [
        us.box("Base", (0.64, 0.25, 0.7), (0.0, 0.225, 0.05), "leather"),
        us.box("ArmL", (0.08, 0.55, 0.8), (-0.36, 0.375, 0.0), "leather", bevel=0.02),
        us.box("ArmR", (0.08, 0.55, 0.8), (0.36, 0.375, 0.0), "leather", bevel=0.02),
        us.box("Back", (0.8, 0.85, 0.15), (0.0, 0.525, -0.325), "leather", bevel=0.03),
        us.box("Cushion", (0.64, 0.1, 0.6), (0.0, 0.4, 0.08), "fabric", bevel=0.02),
    ]


def side_table():
    return legs(0.04, 0.56, 0.21, 0.21) + [
        us.box("Top", (0.5, 0.04, 0.5), (0.0, 0.58, 0.0), WOOD),
        us.box("Shelf", (0.42, 0.02, 0.42), (0.0, 0.2, 0.0), WOOD),
    ]


def dining_table():
    return legs(0.08, 0.71, 1.1, 0.42) + [
        us.box("Top", (2.4, 0.05, 1.0), (0.0, 0.735, 0.0), WOOD),
        us.box("Apron", (2.2, 0.1, 0.9), (0.0, 0.66, 0.0), WOOD),
    ]


def floor_lamp():
    return [
        us.cone("Base", 0.18, 0.06, 0.04, (0.0, 0.02, 0.0), IRON),
        us.rod("Pole", 0.015, 1.26, (0.0, 0.67, 0.0), IRON),
        us.cone("Shade", 0.2, 0.12, 0.3, (0.0, 1.45, 0.0), "fabric"),
    ]


def table_lamp():
    return [
        us.cone("Base", 0.08, 0.06, 0.03, (0.0, 0.015, 0.0), IRON),
        us.ball("Body", 0.07, (0.0, 0.12, 0.0), ("porcelain", (0.88, 0.86, 0.8)), scale=(1.0, 1.2, 1.0)),
        us.rod("Neck", 0.01, 0.12, (0.0, 0.25, 0.0), IRON),
        us.cone("Shade", 0.125, 0.07, 0.15, (0.0, 0.375, 0.0), "fabric"),
    ]


def rocking_chair():
    parts = legs(0.04, 0.4, 0.25, 0.18) + [
        us.box("RockerL", (0.04, 0.05, 0.9), (-0.28, 0.025, 0.0), WOOD),
        us.box("RockerR", (0.04, 0.05, 0.9), (0.28, 0.025, 0.0), WOOD),
        us.box("Seat", (0.54, 0.04, 0.45), (0.0, 0.42, 0.0), WOOD),
        us.tilted_box("Back", (0.5, 0.65, 0.04), (0.0, 0.72, -0.25), WOOD, pitch=-0.25),
    ]
    for i, x in enumerate((-0.25, 0.25)):
        parts.append(us.box(f"Arm{i}", (0.04, 0.04, 0.45), (x, 0.64, -0.02), WOOD))
        parts.append(us.box(f"ArmPost{i}", (0.03, 0.2, 0.03), (x, 0.53, 0.17), WOOD))
    return parts


def sewing_table():
    return legs(0.05, 0.74, 0.45, 0.22, IRON) + [
        us.box("Top", (1.0, 0.04, 0.55), (0.0, 0.76, 0.0), WOOD),
        us.box("Treadle", (0.6, 0.03, 0.25), (0.0, 0.08, 0.0), IRON),
        us.box("Plate", (0.42, 0.03, 0.2), (0.0, 0.795, 0.0), ("machine_black", (0.03, 0.03, 0.035))),
        us.box("Pillar", (0.08, 0.22, 0.12), (0.15, 0.92, 0.0), ("machine_black", (0.03, 0.03, 0.035))),
        us.box("Arm", (0.36, 0.07, 0.12), (0.0, 1.025, 0.0), ("machine_black", (0.03, 0.03, 0.035))),
        us.box("Head", (0.06, 0.12, 0.08), (-0.16, 0.94, 0.0), ("machine_black", (0.03, 0.03, 0.035))),
        us.rod("Wheel", 0.06, 0.02, (0.2, 0.96, 0.0), IRON, axis="x"),
    ]


MODELS = {
    "chair": chair, "armchair": armchair, "side_table": side_table, "dining_table": dining_table,
    "floor_lamp": floor_lamp, "table_lamp": table_lamp, "rocking_chair": rocking_chair, "sewing_table": sewing_table,
}
