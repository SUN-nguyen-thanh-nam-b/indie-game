"""What people carry: a torch and a walkie-talkie, one FBX each.

blender -b --factory-startup -P tools/blender/characters/build_held_items.py -- Assets/Game/Art/Models/Characters/Held

The fist closes around the origin; +Y comes out on the thumb side, +Z faces away from the palm.
"""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))

import blender_common as bc  # noqa: E402
import blender_shapes as bs  # noqa: E402
from build_pickups import ALONG_Y, LENS, PLASTIC, spare_walkie  # noqa: E402

FACES_FORWARD = (-ALONG_Y[0], 0.0, 0.0)
WALKIE_GRIP = 0.0175


def flashlight():
    parts = [
        bs.cylinder("Barrel", 0.016, 0.13, (0.0, 0.0, 0.0), PLASTIC, rotation=ALONG_Y, segments=20),
        bs.cylinder("Cap", 0.0175, 0.014, (0.0, -0.069, 0.0), "metal_old", rotation=ALONG_Y, segments=20),
        bs.frustum("Neck", 0.0165, 0.026, 0.03, (0.0, 0.08, 0.0), PLASTIC, rotation=FACES_FORWARD, segments=24),
        bs.cylinder("Head", 0.026, 0.03, (0.0, 0.11, 0.0), PLASTIC, rotation=ALONG_Y, segments=24),
        bs.torus("Bezel", 0.0245, 0.0028, (0.0, 0.126, 0.0), "metal_old", rotation=ALONG_Y),
        bs.cylinder("Lens", 0.0225, 0.002, (0.0, 0.1255, 0.0), LENS, rotation=ALONG_Y, segments=24),
        bc.box("Switch", (0.009, 0.02, 0.006), (0.0, 0.05, 0.017), "metal_old", bevel=0.002),
    ]
    return parts + [bs.torus(f"Rib{i}", 0.016, 0.0012, (0.0, -0.045 + i * 0.012, 0.0), PLASTIC, rotation=ALONG_Y) for i in range(6)]


def walkie():
    """With a clip on its back, which hides in the palm while someone talks."""
    parts = spare_walkie() + [
        bc.box("ClipFoot", (0.022, 0.014, 0.010), (0.0, 0.045, -0.004), "metal_old", bevel=0.001),
        bc.box("Clip", (0.022, 0.07, 0.003), (0.0, 0.017, -0.0095), "metal_old", bevel=0.001),
    ]
    for part in parts:
        part.location.z -= WALKIE_GRIP
    return parts


if __name__ == "__main__":
    folder = bc.output_path()
    for name, build in {"flashlight": flashlight, "walkie": walkie}.items():
        bc.reset_scene()
        bc.join(name, build())
        bc.export_fbx(os.path.join(folder, f"{name}.fbx"))
