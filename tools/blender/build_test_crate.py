"""A 1 m wooden crate with two metal bands, used to check the Blender -> Unity pipeline.

blender -b --factory-startup -P tools/blender/build_test_crate.py -- Assets/Game/Art/Models/test_crate.fbx
"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import blender_common as bc  # noqa: E402


def build():
    bc.reset_scene()
    root = bc.empty("test_crate")
    bc.box("Body", (1.0, 1.0, 1.0), (0.0, 0.0, 0.5), "wood_dark", bevel=0.02, parent=root)
    for i, height in enumerate((0.2, 0.8)):
        bc.box(f"Band{i}", (1.02, 1.02, 0.06), (0.0, 0.0, height), "metal_old", bevel=0.005, parent=root)


if __name__ == "__main__":
    out = bc.output_path()
    build()
    bc.export_fbx(out)
