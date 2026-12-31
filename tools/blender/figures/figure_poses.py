"""The still poses of the figures, from the hips up, as clips on the men's skeleton. The game adds steps and blows from clips_m.fbx.

BLENDER_USER_RESOURCES=.cache/characters/mpfb blender -b --python-exit-code 1 -P tools/blender/figures/figure_poses.py -- <out.fbx>
"""
import os
import sys

import bpy
from mathutils import Quaternion, Vector

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path[:0] = [HERE, os.path.join(HERE, "../characters")]

import character_export as ce  # noqa: E402
import mpfb_api  # noqa: E402
from arm_poses import held  # noqa: E402
from convert_clips import write  # noqa: E402
from hand_poses import LOOSE, OPEN, Hand, with_hands  # noqa: E402
from motion import RIGHT, UP, Frame, Motion, Skeleton, turn  # noqa: E402

BUILD = "m"
UPRIGHT, IN = (0, 0.2, 1), (-1, 0, 0)

# An arm: the wrist from the shoulder joint, which way the elbow bends, where the thumb side of the fist points, where the
# palm looks. All of them out to the side, ahead and up, in metres on the woman's build; arm_poses.py lengthens them.
HANGING = ((0.04, -0.01, -0.45), (0.10, -0.35, -0.2), (0, 1, 0.1), IN)
ON_CHEST = ((-0.13, 0.18, -0.13), (0.20, 0.02, -0.30), UPRIGHT, (0, -1, 0))
AT_WATCH = ((-0.10, 0.18, -0.29), (0.25, -0.10, -0.20), UPRIGHT, (0, -1, 0))
CLASPED = ((-0.10, 0.17, -0.36), (0.25, -0.05, -0.20), UPRIGHT, (0, -1, 0))
ON_HIP = ((0.02, 0.0, -0.34), (0.15, -0.45, -0.15), (0, 1, 0.2), IN)
AT_LAPEL = ((-0.09, 0.14, -0.10), (0.16, -0.03, -0.30), UPRIGHT, (0, -1, 0))

# name: left arm, right arm, degrees the chest turns to the left, degrees the head turns to the left and is raised
POSES = {
    "Portrait1": (HANGING, AT_WATCH, 8, 0, 3),
    "Portrait2": (CLASPED, CLASPED, 0, -14, -4),
    "Portrait3": (ON_HIP, HANGING, -8, 6, 6),
    "Portrait4": (AT_LAPEL, HANGING, 0, 20, 2),
    "PortraitHeld": (HANGING, ON_CHEST, 0, 0, 0),
}


def posed(rest, left, right, chest, head, raised):
    motion = rest
    for side, out, (wrist, elbow, stick, palm) in (("l", -1, left), ("r", 1, right)):
        ways = [(out * x, y, z) for x, y, z in (wrist, elbow, stick, palm)]
        motion = held(motion, side, *ways, 0)
    skeleton = rest.skeleton

    def turned(frame):
        frame.rotate(skeleton, "spine_02", turn(UP, chest))
        frame.rotate(skeleton, "neck_01", turn(UP, head - chest))
        frame.rotate(skeleton, "head", turn(RIGHT, raised))
    return motion.each(turned)


def main():
    out, = sys.argv[sys.argv.index("--") + 1:]
    for obj in list(bpy.data.objects):
        bpy.data.objects.remove(obj, do_unlink=True)
    mpfb_api.enable()
    bpy.context.scene.render.fps = ce.FPS
    rig = mpfb_api.Person(BUILD).rig
    ce.face_unity(rig)
    skeleton = Skeleton(rig)
    rest = Motion(skeleton, [Frame({bone: Quaternion() for bone in skeleton.order}, Vector())], ce.FPS)
    fingers = {side: Hand(skeleton, side) for side in "lr"}
    for name, (left, right, *torso) in POSES.items():
        motion = posed(rest, left, right, *torso)
        write(rig, skeleton, with_hands(motion, *(fingers[s].posed(LOOSE if arm is HANGING else OPEN) for s, arm in (("l", left), ("r", right)))), name)
    rig.animation_data.action = None
    ce.keep_only([rig])
    ce.export(os.path.abspath(out), animated=True)


if __name__ == "__main__":
    main()
