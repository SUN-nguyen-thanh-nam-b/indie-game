"""What people carry: a torch and a walkie-talkie, one FBX each, with a lighter mesh for a distance.

blender -b --factory-startup -P tools/blender/characters/build_held_items.py -- Assets/Game/Art/Models/Characters/Held

The fist closes around the origin; +Y comes out on the thumb side, +Z faces away from the palm.
The far mesh is named like the near one plus "Far", as in build_body.py, and has one material.
"""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
sys.path.insert(0, os.path.dirname(HERE))

import blender_common as bc  # noqa: E402
from build_pickups import ALONG_Y as STANDING, LENS, PLASTIC  # noqa: E402
from held_shapes import block, turned  # noqa: E402

METAL = "metal_old"
BACK = (0, 0, -1)
WALKIE_GRIP = 0.0175
RIBS = [(-0.045 + i * 0.0145 + y, radius, PLASTIC) for i in range(5) for y, radius in ((-0.0015, 0.016), (0.0, 0.0173), (0.0015, 0.016))]


def flashlight():
    return [
        turned("Barrel", 16, (-0.076, 0.0), [
            (-0.076, 0.0155, PLASTIC), (-0.074, 0.0175, PLASTIC), (-0.062, 0.0175, PLASTIC), (-0.062, 0.016, PLASTIC),
            *RIBS, (0.068, 0.016, PLASTIC)]),
        turned("Head", 32, (0.065, 0.0165), [
            (0.095, 0.0255, PLASTIC), (0.119, 0.0255, PLASTIC), (0.1195, 0.0273, PLASTIC), (0.127, 0.0273, PLASTIC),
            (0.1288, 0.0258, PLASTIC), (0.1288, 0.024, PLASTIC), (0.1262, 0.0225, LENS), (0.1262, 0.0, LENS)]),
        block("Switch", (0.009, 0.02, 0.006), (0.0, 0.05, 0.017), LENS, bevel=0.0015, open_side=BACK),
    ]


def flashlight_far():
    return [
        turned("Barrel", 14, (-0.076, 0.0), [(-0.076, 0.0172, PLASTIC), (0.068, 0.0165, PLASTIC)]),
        turned("Head", 22, (0.065, 0.0165), [
            (0.095, 0.026, PLASTIC), (0.119, 0.0273, PLASTIC), (0.1288, 0.0265, PLASTIC), (0.1265, 0.0225, LENS), (0.1265, 0.0, LENS)]),
    ]


def walkie():
    """With a clip on its back, which hides in the palm while someone talks."""
    front = 0.035
    return laid_in_hand([
        bc.box("Body", (0.07, 0.15, front), (0.0, 0.0, front / 2), PLASTIC, bevel=0.006),
        block("Frame", (0.048, 0.028, 0.002), (0.0, 0.025, front + 0.001), METAL, bevel=0.0007, open_side=BACK),
        block("Screen", (0.043, 0.023, 0.001), (0.0, 0.025, front + 0.0025), PLASTIC, open_side=BACK),
        *(block(f"Slot{i}", (0.045, 0.004, 0.0015), (0.0, -0.06 + i * 0.008, front + 0.0007), METAL, bevel=0.0006, open_side=BACK) for i in range(6)),
        block("Grip", (0.004, 0.08, 0.02), (0.037, -0.01, front / 2), PLASTIC, bevel=0.0015, open_side=(-1, 0, 0)),
        block("Ptt", (0.004, 0.03, 0.014), (-0.037, 0.02, front / 2), PLASTIC, bevel=0.0015, open_side=(1, 0, 0)),
        turned("Aerial", 14, (0.074, 0.009), [
            (0.093, 0.009, PLASTIC), (0.096, 0.0055, PLASTIC), (0.149, 0.005, PLASTIC), (0.151, 0.0062, PLASTIC), (0.157, 0.0062, PLASTIC),
            (0.161, 0.003, PLASTIC), (0.161, 0.0, PLASTIC)], center=(0.02, 0.0, 0.015)),
        *(knob(i, 14, METAL) for i in range(2)),
        block("ClipFoot", (0.022, 0.014, 0.010), (0.0, 0.045, -0.004), METAL, bevel=0.001, open_side=(0, 0, 1)),
        block("Clip", (0.022, 0.07, 0.003), (0.0, 0.017, -0.0095), METAL, bevel=0.001),
    ])


def walkie_far():
    front = 0.035
    return laid_in_hand([
        block("Body", (0.07, 0.15, front), (0.0, 0.0, front / 2), PLASTIC, bevel=0.005),
        turned("Aerial", 8, (0.074, 0.008), [(0.096, 0.007, PLASTIC), (0.161, 0.0055, PLASTIC), (0.161, 0.0, PLASTIC)], center=(0.02, 0.0, 0.015)),
        *(knob(i, 8, PLASTIC) for i in range(2)),
        block("Clip", (0.022, 0.07, 0.011), (0.0, 0.017, -0.0055), PLASTIC, open_side=(0, 0, 1)),
    ])


def knob(index, segments, spec):
    made = turned(f"Knob{index}", segments, (0.0, 0.008), [(0.0102, 0.008, spec), (0.0115, 0.0068, spec), (0.0115, 0.0, spec)])
    made.rotation_euler = STANDING
    made.location = (-0.02 + index * 0.018, 0.069, 0.0345)
    return made


def laid_in_hand(parts):
    for part in parts:
        part.location.z -= WALKIE_GRIP
    return parts


if __name__ == "__main__":
    folder = bc.output_path()
    for name, near, far in (("flashlight", flashlight, flashlight_far), ("walkie", walkie, walkie_far)):
        bc.reset_scene()
        bc.join(name, near())
        bc.join(name + "Far", far())
        bc.export_fbx(os.path.join(folder, f"{name}.fbx"))
