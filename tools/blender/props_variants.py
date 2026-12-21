"""Variants of common props, named <prop>_b / <prop>_c: chairs, a side table, picture frames and candles.

Unity space, front towards +Z, back against the wall at -Z; `us.settle` puts each floor centre on the origin.
Only art-role materials, so every part takes the haunted shader and its wear colours.
"""
import math

import unity_space as us

WOOD = "wood_dark"
GILT = "brass"
WAX = "porcelain"


def chair_b():
    parts = [
        us.box("Seat", (0.45, 0.07, 0.42), (0.0, 0.46, 0.02), "fabric_velvet", bevel=0.025),
        us.box("Apron", (0.42, 0.06, 0.4), (0.0, 0.4, 0.02), WOOD),
        us.ring("Balloon", 0.17, 0.018, (0.0, 0.76, -0.2), WOOD, axis="z", segments=(28, 6)),
        us.box("Splat", (0.26, 0.03, 0.02), (0.0, 0.7, -0.2), WOOD),
    ]
    for i, side in enumerate((-1, 1)):
        parts += [
            us.rod(f"Front{i}", 0.02, 0.4, (side * 0.18, 0.2, 0.17), WOOD, segments=12),
            us.ball(f"Turn{i}", 0.026, (side * 0.18, 0.3, 0.17), WOOD, segments=(12, 6)),
            us.tilted_box(f"Back{i}", (0.035, 0.44, 0.035), (side * 0.18, 0.22, -0.17), WOOD, pitch=-0.12),
            us.box(f"Upright{i}", (0.035, 0.2, 0.03), (side * 0.17, 0.57, -0.2), WOOD),
        ]
    return us.settle(parts)


def chair_c():
    parts = [
        us.box("Seat", (0.44, 0.035, 0.42), (0.0, 0.45, 0.02), "fabric_jacquard", bevel=0.01),
        us.box("SeatFrame", (0.45, 0.04, 0.43), (0.0, 0.42, 0.02), WOOD),
    ]
    for i, side in enumerate((-1, 1)):
        parts += [
            us.rod(f"Front{i}", 0.018, 0.42, (side * 0.19, 0.21, 0.19), WOOD, segments=10),
            us.rod(f"Back{i}", 0.02, 0.98, (side * 0.19, 0.49, -0.18), WOOD, segments=10),
            us.ball(f"Finial{i}", 0.024, (side * 0.19, 0.99, -0.18), WOOD, segments=(10, 6)),
            us.rod(f"Side{i}", 0.009, 0.36, (side * 0.19, 0.14, 0.0), WOOD, axis="z", segments=8),
        ]
    parts += [us.box(f"Slat{i}", (0.36, 0.05, 0.018), (0.0, y, -0.18), WOOD) for i, y in enumerate((0.6, 0.72, 0.84))]
    parts.append(us.rod("Stretcher", 0.009, 0.36, (0.0, 0.14, 0.19), WOOD, axis="x", segments=8))
    return us.settle(parts)


def side_table_b():
    parts = [
        us.rod("Top", 0.25, 0.024, (0.0, 0.638, 0.0), WOOD, segments=32),
        us.ring("PieCrust", 0.245, 0.01, (0.0, 0.652, 0.0), WOOD, segments=(32, 5)),
        us.rod("Column", 0.026, 0.44, (0.0, 0.4, 0.0), WOOD, segments=12),
        us.ball("Urn", 0.05, (0.0, 0.26, 0.0), WOOD, scale=(1.0, 1.6, 1.0), segments=(14, 8)),
        us.ball("Collar", 0.038, (0.0, 0.58, 0.0), WOOD, scale=(1.0, 0.5, 1.0), segments=(14, 6)),
    ]
    for i in range(3):
        angle = math.tau * i / 3
        x, z = math.sin(angle) * 0.12, math.cos(angle) * 0.12
        parts.append(us.rolled_box(f"Leg{i}", (0.035, 0.05, 0.2), (x, 0.08, z), WOOD, yaw=-angle))
        parts.append(us.ball(f"Pad{i}", 0.02, (x * 1.85, 0.02, z * 1.85), WOOD, segments=(8, 5)))
    return us.settle(parts)


def painting_frame_b():
    frame = us.ring("Oval", 0.25, 0.028, (0.0, 0.35, 0.0), GILT, axis="z", segments=(32, 8))
    frame.scale = (0.85, 1.15, 1.0)
    canvas = us.rod("Canvas", 0.24, 0.01, (0.0, 0.35, -0.005), "leather", axis="z", segments=32)
    canvas.scale = (0.85, 1.15, 1.0)
    return us.settle([frame, canvas, us.ball("Bow", 0.025, (0.0, 0.67, -0.005), GILT, scale=(2.0, 1.0, 0.6), segments=(10, 5))])


def border(name, outer, width, depth, center_y, z, spec):
    w, h = outer
    sides = (((w, width, depth), 0.0, (h - width) / 2), ((w, width, depth), 0.0, -(h - width) / 2),
             ((width, h - 2 * width, depth), (w - width) / 2, 0.0), ((width, h - 2 * width, depth), -(w - width) / 2, 0.0))
    return [us.box(f"{name}{i}", size, (x, center_y + y, z), spec, bevel=0.006) for i, (size, x, y) in enumerate(sides)]


def painting_frame_c():
    return us.settle([us.box("Canvas", (1.04, 0.44, 0.01), (0.0, 0.3, 0.0), "leather", bevel=0.0)]
                     + border("Outer", (1.2, 0.6), 0.08, 0.05, 0.3, 0.0, GILT)
                     + border("Inner", (1.06, 0.46), 0.025, 0.03, 0.3, 0.02, GILT))


def candles_b():
    parts = [
        us.rod("Dish", 0.065, 0.01, (0.0, 0.005, 0.0), GILT, segments=20),
        us.ring("Rim", 0.065, 0.005, (0.0, 0.01, 0.0), GILT, segments=(20, 4)),
        us.rod("Socket", 0.016, 0.04, (0.0, 0.03, 0.0), GILT, segments=12),
        us.rod("Taper", 0.011, 0.15, (0.0, 0.125, 0.0), WAX, segments=10),
        us.rod("Wick", 0.0015, 0.012, (0.0, 0.206, 0.0), "leather", segments=4),
        us.ring("Loop", 0.02, 0.004, (0.078, 0.02, 0.0), GILT, axis="z", segments=(12, 4)),
    ]
    parts += [us.ball(f"Drip{i}", 0.006, (math.cos(a) * 0.011, y, math.sin(a) * 0.011), WAX, scale=(1.0, 2.0, 1.0), segments=(6, 4))
              for i, (a, y) in enumerate(((0.3, 0.17), (2.1, 0.15), (4.0, 0.18)))]
    return us.settle(parts)


def candles_c():
    parts = [
        us.ball("Plate", 0.15, (0.0, 0.006, 0.0), "porcelain", scale=(1.0, 0.04, 0.8), segments=(20, 6)),
        us.ball("Pool", 0.09, (0.0, 0.012, 0.0), WAX, scale=(1.2, 0.08, 0.9), segments=(16, 5)),
    ]
    for i, (x, z, radius, height) in enumerate(((0.0, 0.0, 0.03, 0.14), (0.07, 0.03, 0.025, 0.09), (-0.06, 0.04, 0.022, 0.06),
                                                 (-0.04, -0.05, 0.026, 0.11), (0.06, -0.05, 0.02, 0.04))):
        parts.append(us.rod(f"Pillar{i}", radius, height, (x, 0.01 + height / 2, z), WAX, segments=12))
        parts.append(us.ball(f"Melt{i}", radius * 1.1, (x, 0.01 + height, z), WAX, scale=(1.0, 0.35, 1.0), segments=(10, 4)))
        parts.append(us.rod(f"Wick{i}", 0.0015, 0.01, (x, 0.015 + height, z), "leather", segments=4))
    return us.settle(parts)


MODELS = {
    "chair_b": chair_b, "chair_c": chair_c, "side_table_b": side_table_b,
    "painting_frame_b": painting_frame_b, "painting_frame_c": painting_frame_c, "candles_b": candles_b, "candles_c": candles_c,
}
