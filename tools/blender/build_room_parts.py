"""Room shell parts: door, door frame, staircase and ceiling lamp, one FBX each.

blender -b --factory-startup -P tools/blender/build_room_parts.py -- Assets/Game/Art/Models/RoomParts

Origins sit on the floor (the lamp: on the ceiling). Blender X = Unity -X, Blender -Y = Unity +Z, Z = up.
Sizes follow HouseGrid: door opening 1.2 x 2.2 m, wall 0.2 m, ramp 6 m run x 4 m rise x 2 m wide.
"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import blender_common as bc  # noqa: E402

DOOR_WIDTH = 1.2
DOOR_HEIGHT = 2.2
WALL = 0.2
RAMP_RUN = 6.0
RAMP_RISE = 4.0
RAMP_WIDTH = 2.0
STEPS = 20


def door():
    width, height, thick = DOOR_WIDTH - 0.004, DOOR_HEIGHT - 0.004, 0.05
    parts = [bc.box("Leaf", (width, thick, height), (0.0, 0.0, height / 2), "wood_dark", bevel=0.01)]
    for face in (-1, 1):
        y = face * (thick / 2 + 0.01)
        for z in (0.55, 1.5):
            parts.append(bc.box("Panel", (width - 0.3, 0.02, 0.7), (0.0, y, z), "wood_dark", bevel=0.008))
        parts.append(bc.box("Knob", (0.06, 0.05, 0.06), (width / 2 - 0.12, face * (thick / 2 + 0.03), 1.0),
                            "metal_old", bevel=0.01))
    bc.join("door", parts)


def door_frame():
    depth, side = WALL + 0.06, 0.1
    x = DOOR_WIDTH / 2 + side / 2
    for i, sign in enumerate((-1, 1)):
        bc.box(f"Jamb{i}", (side, depth, DOOR_HEIGHT + side), (sign * x, 0.0, (DOOR_HEIGHT + side) / 2), "wood_dark")
    bc.box("Head", (DOOR_WIDTH + 2 * side, depth, side), (0.0, 0.0, DOOR_HEIGHT + side / 2), "wood_dark")


def staircase():
    """Climbs towards Unity +Z (Blender -Y), matching the greybox ramp: bottom at z = -3, top at z = +3."""
    run, rise = RAMP_RUN / STEPS, RAMP_RISE / STEPS
    start = RAMP_RUN / 2
    for i in range(STEPS):
        top = rise * (i + 0.5)
        y = start - run * (i + 0.5)
        bc.box(f"Step{i:02d}", (RAMP_WIDTH, run, top), (0.0, y, top / 2), "wood_dark", bevel=0.01)
    slope = -math.atan2(RAMP_RISE, RAMP_RUN)
    length = math.hypot(RAMP_RUN, RAMP_RISE)
    for i, sign in enumerate((-1, 1)):
        x = sign * (RAMP_WIDTH / 2 + 0.04)
        bc.box(f"Stringer{i}", (0.06, length, 0.3), (x, 0.0, RAMP_RISE / 2), "wood_dark", rotation=(slope, 0.0, 0.0))
        bc.box(f"Rail{i}", (0.06, length, 0.06), (x, 0.0, RAMP_RISE / 2 + 0.9), "wood_dark", rotation=(slope, 0.0, 0.0))
        for j in range(5):
            y = start - 0.3 - j * (RAMP_RUN - 0.6) / 4
            floor = (start - y) * RAMP_RISE / RAMP_RUN
            bc.box(f"Post{i}{j}", (0.05, 0.05, 0.9), (x, y, floor + 0.45), "wood_dark")


def ceiling_lamp():
    bc.box("Rod", (0.02, 0.02, 0.5), (0.0, 0.0, -0.25), "metal_old", bevel=0.0)
    bc.box("Cap", (0.12, 0.12, 0.04), (0.0, 0.0, -0.02), "metal_old", bevel=0.005)
    bc.cone("Shade", 0.28, 0.08, 0.22, (0.0, 0.0, -0.6), "fabric")


PARTS = {"door": door, "door_frame": door_frame, "staircase": staircase, "ceiling_lamp": ceiling_lamp}

if __name__ == "__main__":
    folder = bc.output_path()
    for name, build in PARTS.items():
        bc.reset_scene()
        build()
        bc.export_fbx(os.path.join(folder, f"{name}.fbx"))
