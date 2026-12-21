"""The shade and the boss, one rigid mesh each, standing on their origin and facing Unity +Z.

blender -b --factory-startup -P tools/blender/build_monsters.py -- Assets/Game/Art/Models/Monsters

Both stay under the 2.2 m x 1.2 m doors even at the top of their bob (MonsterLook), so neither is
taller than 2.1 m nor wider than 1.05 m. Material names: `shade`, `flesh` and `monster_eyes` are
swapped for project materials in Unity; `wood_dark` is an art role.
"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import blender_common as bc  # noqa: E402
import unity_space as us  # noqa: E402

SHADE = ("shade", (0.05, 0.05, 0.06))
FLESH = ("flesh", (0.35, 0.06, 0.07))
EYES = ("monster_eyes", (1.0, 0.85, 0.5))
WOOD = "wood_dark"


def shade():
    parts = [
        us.cone("Robe", 0.32, 0.16, 1.45, (0.0, 0.725, 0.0), SHADE),
        us.box("Chest", (0.42, 0.45, 0.24), (0.0, 1.55, 0.0), SHADE, bevel=0.03),
        us.tilted_box("Shoulders", (0.5, 0.1, 0.22), (0.0, 1.76, 0.02), SHADE, pitch=0.15, bevel=0.03),
        us.rod("Neck", 0.05, 0.12, (0.0, 1.83, 0.04), SHADE),
        us.ball("Head", 0.125, (0.0, 1.93, 0.06), SHADE, scale=(0.85, 1.2, 0.95)),
    ]
    for i in range(8):
        x, z = [(0.28, 0.0), (0.2, 0.2), (0.0, 0.28), (-0.2, 0.2), (-0.28, 0.0), (-0.2, -0.2), (0.0, -0.28), (0.2, -0.2)][i]
        height = 0.3 + 0.05 * (i % 3)
        parts.append(us.box(f"Rag{i}", (0.1, height, 0.03), (x * 1.08, height / 2, z * 1.08), SHADE, bevel=0.0))
    for side in (1, -1):
        x = 0.3 * side
        parts += [
            us.ball(f"Eye{side}", 0.02, (0.045 * side, 1.95, 0.165), EYES),
            us.tilted_box(f"UpperArm{side}", (0.08, 0.6, 0.08), (x, 1.45, 0.0), SHADE, pitch=-0.05, bevel=0.02),
            us.tilted_box(f"Forearm{side}", (0.07, 0.62, 0.07), (x, 0.88, 0.08), SHADE, pitch=-0.25, bevel=0.02),
        ]
        for f in (-1, 0, 1):
            parts.append(us.tilted_box(f"Claw{side}{f}", (0.015, 0.22, 0.015), (x + 0.025 * f, 0.5, 0.2), SHADE, pitch=-0.4, bevel=0.0))
    return parts


def boss():
    parts = [
        us.box("Pelvis", (0.7, 0.3, 0.5), (0.0, 0.85, 0.0), FLESH, bevel=0.06),
        us.tilted_box("Torso", (0.9, 0.85, 0.6), (0.0, 1.35, 0.05), FLESH, pitch=0.25, bevel=0.08),
        us.ball("Hump", 0.35, (0.0, 1.72, -0.05), FLESH, scale=(1.2, 0.8, 1.0)),
        us.box("Head", (0.36, 0.34, 0.38), (0.0, 1.72, 0.32), FLESH, bevel=0.06),
        us.tilted_box("Jaw", (0.38, 0.08, 0.3), (0.0, 1.55, 0.38), WOOD, pitch=0.2, bevel=0.01),
    ]
    for i, y in enumerate((1.12, 1.3, 1.48)):
        parts.append(us.tilted_box(f"Rib{i}", (0.95, 0.08, 0.1), (0.0, y, 0.3 + 0.08 * i), WOOD, pitch=0.25, bevel=0.01))
        parts.append(us.tilted_box(f"Back{i}", (0.85, 0.08, 0.1), (0.0, y + 0.1, -0.25), WOOD, pitch=0.25, bevel=0.01))
    for i, (x, h) in enumerate(((-0.2, 0.25), (0.0, 0.32), (0.18, 0.22))):
        parts.append(us.cone(f"Splinter{i}", 0.05, 0.005, h, (x, 1.78 + h / 2, -0.12), WOOD, segments=6))
    for side in (1, -1):
        x = 0.38 * side
        parts += [
            us.rod(f"Leg{side}", 0.14, 0.7, (0.22 * side, 0.4, 0.0), WOOD),
            us.box(f"Foot{side}", (0.3, 0.1, 0.36), (0.22 * side, 0.05, 0.06), FLESH, bevel=0.03),
            us.tilted_box(f"UpperArm{side}", (0.22, 0.6, 0.26), (x, 1.35, 0.1), FLESH, pitch=-0.2, bevel=0.05),
            us.tilted_box(f"Forearm{side}", (0.24, 0.65, 0.28), (x, 0.8, 0.25), WOOD, pitch=-0.35, bevel=0.03),
            us.ball(f"Fist{side}", 0.14, (x, 0.45, 0.36), FLESH),
            us.ball(f"Eye{side}", 0.025, (0.08 * side, 1.78, 0.51), EYES),
        ]
    return parts


if __name__ == "__main__":
    folder = bc.output_path()
    for name, build in (("shade", shade), ("boss", boss)):
        bc.reset_scene()
        bc.join(name, build())
        bc.export_fbx(os.path.join(folder, f"{name}.fbx"))
