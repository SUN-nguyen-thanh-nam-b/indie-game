"""Seats, tables, a standard lamp and a treadle sewing table, in the Victorian style of the variants.

Unity space, front towards +Z, back against the wall at -Z; `us.settle` puts each floor centre on the origin.
Only art-role materials, so every part takes the haunted shader and its wear colours.
The side table keeps its old top (0.5 x 0.5 at 0.6 m) because the draped tablecloth was simulated on it.
"""
import math

import furniture_parts as fp
import unity_space as us

WOOD = fp.WOOD
GILT = fp.GILT
IRON = fp.IRON


def chair():
    parts = fp.turned_leg("FrontL", -0.19, 0.17, 0.43, 0.02) + fp.turned_leg("FrontR", 0.19, 0.17, 0.43, 0.02)
    parts += [
        us.box("SeatFrame", (0.45, 0.05, 0.42), (0.0, 0.42, 0.0), WOOD),
        fp.cushion("Seat", (0.4, 0.05, 0.38), (0.0, 0.465, 0.01), "leather", puff=0.3),
        us.box("Crest", (0.43, 0.07, 0.035), (0.0, 0.91, -0.19), WOOD, bevel=0.012),
        us.ball("CrestCarve", 0.035, (0.0, 0.93, -0.175), WOOD, scale=(1.6, 0.8, 0.4), segments=(12, 6)),
        us.box("LowRail", (0.37, 0.04, 0.03), (0.0, 0.52, -0.19), WOOD),
        us.rod("Stretcher", 0.01, 0.36, (0.0, 0.14, 0.0), WOOD, axis="x", segments=8),
    ]
    for i, side in enumerate((-1, 1)):
        parts.append(us.tilted_box(f"Stile{i}", (0.035, 0.95, 0.035), (side * 0.19, 0.475, -0.19), WOOD, pitch=-0.06))
        parts.append(us.rod(f"SideRail{i}", 0.009, 0.34, (side * 0.19, 0.16, 0.0), WOOD, axis="z", segments=8))
    parts += [us.rod(f"Spindle{i}", 0.011, 0.33, (x, 0.715, -0.19), WOOD, segments=8) for i, x in enumerate((-0.1, -0.035, 0.035, 0.1))]
    parts += [us.ball(f"SpindleBead{i}", 0.017, (x, 0.715, -0.19), WOOD, segments=(8, 5)) for i, x in enumerate((-0.1, -0.035, 0.035, 0.1))]
    return us.settle(parts)


def side_table():
    parts = fp.four_legs("Leg", 0.52, 0.2, 0.2, 0.019) + [
        us.box("Top", (0.5, 0.04, 0.5), (0.0, 0.58, 0.0), WOOD, bevel=0.012),
        us.box("Apron", (0.44, 0.08, 0.44), (0.0, 0.52, 0.0), WOOD),
        us.box("Drawer", (0.3, 0.055, 0.012), (0.0, 0.52, 0.225), WOOD, bevel=0.004),
        fp.knob("Knob", (0.0, 0.52, 0.235)),
        us.box("Shelf", (0.42, 0.02, 0.42), (0.0, 0.17, 0.0), WOOD, bevel=0.005),
    ]
    return us.settle(parts)


def dining_table():
    parts = []
    for i, (x, z) in enumerate(((-1.08, -0.4), (1.08, -0.4), (-1.08, 0.4), (1.08, 0.4), (0.0, -0.4), (0.0, 0.4))):
        parts += fp.turned_leg(f"Leg{i}", x, z, 0.66, 0.042)
    parts += [
        us.box("Top", (2.4, 0.05, 1.0), (0.0, 0.735, 0.0), WOOD, bevel=0.015),
        us.box("Edge", (2.36, 0.02, 0.96), (0.0, 0.7, 0.0), WOOD, bevel=0.008),
        us.box("Apron", (2.24, 0.1, 0.88), (0.0, 0.64, 0.0), WOOD),
    ]
    parts += fp.moulding("ApronBeadF", 2.24, (0.0, 0.6, 0.44)) + fp.moulding("ApronBeadB", 2.24, (0.0, 0.6, -0.44))
    return us.settle(parts)


def floor_lamp():
    parts = [
        us.ball("Base", 0.09, (0.0, 0.05, 0.0), GILT, scale=(1.0, 0.45, 1.0), segments=(16, 8)),
        us.cone("Column", 0.018, 0.012, 1.15, (0.0, 0.66, 0.0), GILT, segments=12),
        us.ball("Knop", 0.032, (0.0, 0.42, 0.0), GILT, scale=(1.0, 1.3, 1.0), segments=(12, 6)),
        us.ring("Collar", 0.03, 0.007, (0.0, 1.0, 0.0), GILT, segments=(16, 5)),
        us.ball("Font", 0.07, (0.0, 1.29, 0.0), GILT, scale=(1.0, 0.85, 1.0), segments=(16, 8)),
        us.rod("Burner", 0.03, 0.04, (0.0, 1.37, 0.0), GILT, segments=12),
        us.cone("Shade", 0.2, 0.09, 0.22, (0.0, 1.47, 0.0), "fabric_velvet", segments=24),
        us.ring("ShadeRim", 0.2, 0.008, (0.0, 1.36, 0.0), GILT, segments=(28, 4)),
        us.ball("Finial", 0.022, (0.0, 1.6, 0.0), GILT, segments=(10, 6)),
    ]
    for i in range(3):
        angle = math.tau * i / 3
        c, s = math.cos(angle), math.sin(angle)
        parts.append(us.rolled_box(f"Foot{i}", (0.03, 0.025, 0.16), (s * 0.1, 0.025, c * 0.1), GILT, yaw=-angle))
        parts.append(us.ball(f"Paw{i}", 0.022, (s * 0.18, 0.015, c * 0.18), GILT, segments=(8, 5)))
    parts += [us.rod(f"Fringe{i}", 0.004, 0.06, (math.sin(a) * 0.2, 1.33, math.cos(a) * 0.2), "fabric_velvet", segments=4)
              for i, a in enumerate(math.tau * k / 24 for k in range(24))]
    return us.settle(parts)


def treadle_frame(name, x):
    return [
        us.rod(f"{name}Post", 0.02, 0.62, (x, 0.42, 0.0), IRON, segments=8),
        us.ring(f"{name}Scroll", 0.13, 0.014, (x, 0.48, 0.0), IRON, axis="x", segments=(20, 5)),
        us.ring(f"{name}Heart", 0.06, 0.01, (x, 0.48, 0.0), IRON, axis="x", segments=(14, 4)),
        us.box(f"{name}Foot", (0.05, 0.04, 0.5), (x, 0.03, 0.0), IRON, bevel=0.01),
        us.box(f"{name}Head", (0.05, 0.04, 0.46), (x, 0.72, 0.0), IRON, bevel=0.01),
    ]


def sewing_table():
    parts = treadle_frame("FrameL", -0.42) + treadle_frame("FrameR", 0.42) + [
        us.box("Top", (1.0, 0.035, 0.55), (0.0, 0.76, 0.0), WOOD, bevel=0.01),
        us.box("DrawerL", (0.2, 0.12, 0.45), (-0.36, 0.68, 0.0), WOOD),
        us.box("DrawerR", (0.2, 0.12, 0.45), (0.36, 0.68, 0.0), WOOD),
        fp.knob("KnobL", (-0.36, 0.68, 0.23)), fp.knob("KnobR", (0.36, 0.68, 0.23)),
        us.box("Treadle", (0.5, 0.025, 0.24), (0.0, 0.1, 0.05), IRON, bevel=0.006),
        us.rod("Axle", 0.012, 0.84, (0.0, 0.1, -0.08), IRON, axis="x", segments=8),
        us.ring("Flywheel", 0.17, 0.012, (0.37, 0.36, 0.0), IRON, axis="x", segments=(24, 5)),
        us.box("Bed", (0.4, 0.03, 0.18), (0.0, 0.79, 0.0), IRON, bevel=0.008),
        us.box("Pillar", (0.08, 0.2, 0.1), (0.14, 0.9, 0.0), IRON, bevel=0.025),
        us.box("Arm", (0.34, 0.07, 0.1), (-0.01, 1.02, 0.0), IRON, bevel=0.03),
        us.box("Head", (0.07, 0.14, 0.09), (-0.16, 0.95, 0.0), IRON, bevel=0.02),
        us.rod("Needle", 0.003, 0.06, (-0.17, 0.85, 0.02), GILT, segments=4),
        us.rod("HandWheel", 0.055, 0.02, (0.2, 0.98, 0.0), GILT, axis="x", segments=16),
        us.rod("Spool", 0.012, 0.03, (0.04, 1.07, 0.0), "linen", segments=8),
        us.box("Decal", (0.12, 0.03, 0.002), (-0.02, 1.02, 0.051), GILT, bevel=0.0),
    ]
    return us.settle(parts)


MODELS = {
    "chair": chair, "side_table": side_table, "dining_table": dining_table,
    "floor_lamp": floor_lamp, "sewing_table": sewing_table,
}
