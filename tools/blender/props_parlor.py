"""Parlour pieces Poly Haven lacks: fire screen, coal scuttle, fire irons, gramophone, birdcage on a stand.

Unity space, front towards +Z, back against the wall at -Z; `us.settle` puts each floor centre on the origin.
Only art-role materials, so every part takes the haunted shader and its wear colours.
"""
import math

import blender_shapes as bs
import unity_space as us

WOOD = "wood_dark"
GILT = "brass"
IRON = "metal_old"


def fire_screen():
    parts = [
        us.box("Panel", (0.56, 0.56, 0.012), (0.0, 0.46, 0.0), "fabric_jacquard", bevel=0.0),
        us.rod("TopRail", 0.014, 0.66, (0.0, 0.79, 0.0), GILT, axis="x", segments=10),
        us.rod("LowRail", 0.012, 0.66, (0.0, 0.16, 0.0), GILT, axis="x", segments=10),
        us.ball("Crest", 0.03, (0.0, 0.81, 0.0), GILT, scale=(2.0, 1.0, 0.5), segments=(12, 6)),
    ]
    parts += [us.box(f"Bead{i}", size, center, GILT, bevel=0.0) for i, (size, center) in enumerate((
        ((0.6, 0.02, 0.02), (0.0, 0.75, 0.0)), ((0.6, 0.02, 0.02), (0.0, 0.17, 0.0)),
        ((0.02, 0.6, 0.02), (-0.29, 0.46, 0.0)), ((0.02, 0.6, 0.02), (0.29, 0.46, 0.0))))]
    for i, side in enumerate((-1, 1)):
        parts += [
            us.rod(f"Post{i}", 0.016, 0.8, (side * 0.33, 0.42, 0.0), GILT, segments=10),
            us.ball(f"Finial{i}", 0.026, (side * 0.33, 0.84, 0.0), GILT, segments=(10, 6)),
            us.box(f"Foot{i}", (0.04, 0.03, 0.24), (side * 0.33, 0.015, 0.0), GILT, bevel=0.008),
        ]
    return us.settle(parts)


def coal_scuttle():
    parts = [
        us.cone("Foot", 0.13, 0.11, 0.03, (0.0, 0.015, 0.0), GILT, segments=20),
        us.cone("Pail", 0.12, 0.16, 0.28, (0.0, 0.17, 0.0), IRON, segments=20),
        us.ring("Lip", 0.16, 0.01, (0.0, 0.31, 0.0), GILT, segments=(24, 6)),
        us.ball("Coal", 0.15, (0.0, 0.3, 0.0), "stone", scale=(1.0, 0.25, 1.0), segments=(14, 6)),
        us.ring("Bail", 0.15, 0.007, (0.0, 0.31, 0.0), GILT, axis="x", segments=(24, 5)),
    ]
    parts += [us.ball(f"Lump{i}", 0.035, (x, 0.34, z), "stone", segments=(8, 5)) for i, (x, z) in enumerate(((0.04, 0.03), (-0.05, -0.02), (0.0, -0.06)))]
    return us.settle(parts)


def fire_irons():
    parts = [
        us.ball("Base", 0.1, (0.0, 0.015, 0.0), GILT, scale=(1.0, 0.15, 1.0), segments=(20, 6)),
        us.rod("Post", 0.011, 0.66, (0.0, 0.35, 0.0), GILT, segments=10),
        us.ball("Finial", 0.025, (0.0, 0.7, 0.0), GILT, segments=(10, 6)),
        us.box("Hanger", (0.19, 0.012, 0.012), (0.0, 0.64, 0.0), GILT, bevel=0.0),
        us.box("HangerZ", (0.012, 0.012, 0.15), (0.0, 0.64, 0.0), GILT, bevel=0.0),
    ]
    tools = ((0.085, 0.0), (-0.085, 0.0), (0.0, 0.065), (0.0, -0.065))
    for i, (x, z) in enumerate(tools):
        parts.append(us.rod(f"Shaft{i}", 0.005, 0.52, (x, 0.36, z), IRON, segments=6))
        parts.append(us.ball(f"Grip{i}", 0.014, (x, 0.635, z), GILT, scale=(1.0, 1.6, 1.0), segments=(8, 5)))
    parts += [
        us.box("Shovel", (0.07, 0.08, 0.006), (0.085, 0.09, 0.0), IRON, bevel=0.0),
        us.cone("Brush", 0.03, 0.012, 0.09, (-0.085, 0.075, 0.0), "fabric", segments=10),
        us.box("Tongs", (0.02, 0.06, 0.004), (0.0, 0.08, 0.065), IRON, bevel=0.0),
        us.cone("Poker", 0.002, 0.006, 0.04, (0.0, 0.08, -0.065), IRON, segments=6),
    ]
    return us.settle(parts)


def gramophone():
    tilt, start = 1.2, (0.24, -0.1)

    def along(t):
        return us.point(0.0, start[0] + math.cos(tilt) * t, start[1] + math.sin(tilt) * t)

    parts = [
        us.box("Case", (0.32, 0.13, 0.32), (0.0, 0.075, 0.0), WOOD, bevel=0.006),
        us.box("Plinth", (0.34, 0.012, 0.34), (0.0, 0.006, 0.0), WOOD, bevel=0.003),
        us.rod("Platter", 0.13, 0.008, (0.0, 0.144, 0.02), "fabric_velvet", segments=18),
        us.rod("Record", 0.12, 0.004, (0.0, 0.15, 0.02), "leather", segments=18),
        us.rod("Spindle", 0.004, 0.02, (0.0, 0.155, 0.02), GILT, segments=6),
        us.rod("Crank", 0.005, 0.06, (0.19, 0.08, 0.0), GILT, axis="x", segments=6),
        us.box("CrankArm", (0.006, 0.05, 0.006), (0.22, 0.1, 0.0), GILT, bevel=0.0),
        us.rod("Support", 0.012, 0.12, (0.0, 0.2, -0.1), GILT, segments=10),
        bs.cylinder("Throat", 0.16, 0.004, along(0.403), WOOD, rotation=(tilt, 0.0, 0.0), segments=16),
        bs.torus("Bell", 0.17, 0.007, along(0.4), GILT, rotation=(tilt, 0.0, 0.0), segments=(20, 4)),
    ]
    for i, (a, b, r0, r1) in enumerate(((0.0, 0.2, 0.015, 0.035), (0.2, 0.32, 0.035, 0.08), (0.32, 0.4, 0.08, 0.17))):
        parts.append(bs.frustum(f"Horn{i}", r0, r1, b - a, along((a + b) / 2), GILT, rotation=(tilt, 0.0, 0.0), segments=16))
    return us.settle(parts)


def birdcage_stand():
    parts = [
        us.rod("Pole", 0.014, 1.12, (0.0, 0.6, 0.0), GILT, segments=10),
        us.ball("Knop", 0.03, (0.0, 0.62, 0.0), GILT, scale=(1.0, 1.5, 1.0), segments=(10, 6)),
        us.rod("Tray", 0.17, 0.03, (0.0, 1.18, 0.0), GILT, segments=24),
        us.ring("Band", 0.15, 0.005, (0.0, 1.32, 0.0), GILT, segments=(24, 4)),
        us.ring("DomeX", 0.15, 0.005, (0.0, 1.43, 0.0), GILT, axis="x", segments=(24, 4)),
        us.ring("DomeZ", 0.15, 0.005, (0.0, 1.43, 0.0), GILT, axis="z", segments=(24, 4)),
        us.ball("Finial", 0.025, (0.0, 1.59, 0.0), GILT, segments=(10, 6)),
        us.ring("Hook", 0.03, 0.005, (0.0, 1.63, 0.0), GILT, axis="z", segments=(12, 4)),
        us.rod("Perch", 0.006, 0.26, (0.0, 1.3, 0.0), WOOD, axis="x", segments=6),
    ]
    parts += [us.rod(f"Bar{i}", 0.003, 0.26, (math.cos(a) * 0.15, 1.32, math.sin(a) * 0.15), GILT, segments=4)
              for i, a in enumerate(math.tau * k / 14 for k in range(14))]
    for i in range(3):
        angle = math.tau * i / 3
        x, z = math.sin(angle) * 0.11, math.cos(angle) * 0.11
        parts.append(us.rolled_box(f"Leg{i}", (0.03, 0.04, 0.2), (x, 0.06, z), GILT, yaw=-angle))
        parts.append(us.ball(f"Toe{i}", 0.018, (x * 1.95, 0.018, z * 1.95), GILT, segments=(8, 5)))
    return us.settle(parts)


MODELS = {
    "fire_screen": fire_screen, "coal_scuttle": coal_scuttle, "fire_irons": fire_irons, "gramophone": gramophone,
    "birdcage_stand": birdcage_stand,
}
