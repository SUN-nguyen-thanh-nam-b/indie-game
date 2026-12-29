"""One-off acts: being hit, and what the right arm does together with the back and the knees.

A gesture is two clips: the arm, and its "Body" half that turns the back. The game adds the second one to any steps, so
the arm is written as it would be without that turn.
"""
import math

from mathutils import Quaternion

from motion import FORWARD, RIGHT, UP, Motion, blend, turn

BACK = ("spine_01", "spine_02", "spine_03")
BODY = "Body"


def eased(value):
    t = max(0.0, min(1.0, value))
    return t * t * (3 - 2 * t)


def through(points, time):
    """A smooth line through (time, value) points; values may be numbers or vectors."""
    for (a, low), (b, high) in zip(points, points[1:]):
        if time <= b:
            return low + (high - low) * eased((time - a) / (b - a))
    return points[-1][1]


def timed(motion, points):
    """The clip at another pace: (when in ours, where in theirs), in seconds, straight lines between."""
    def source(time):
        for (a, low), (b, high) in zip(points, points[1:]):
            if time <= b:
                return low + (high - low) * (time - a) / (b - a)
        return points[-1][1]
    count, length = round(points[-1][0] * motion.fps), (len(motion.frames) - 1) / motion.fps
    return Motion(motion.skeleton, [motion.at(source(i / motion.fps) / length, False) for i in range(count + 1)], motion.fps)


def sunk(frame, skeleton, depth):
    """The hips lower by this much over feet that stay where they are."""
    ankles = {side: frame.joints(skeleton)[f"foot_{side}"] for side in "lr"}
    frame.hips.z -= depth
    for side, ankle in ankles.items():
        frame.reach(skeleton, f"thigh_{side}", f"calf_{side}", f"foot_{side}", ankle)


def hit(still, seconds=0.8):
    """Thrown back at the right shoulder, the free arm flies out, the knees give; then folds over it and comes up slowly."""
    skeleton, count = still.skeleton, round(seconds * still.fps)
    blow = [(0, 0), (0.08, 1), (0.16, 0.9), (0.40, -0.45), (0.52, -0.4), (seconds, 0)]
    knees = [(0, 0), (0.07, 0.01), (0.22, 0.075), (0.40, 0.06), (seconds, 0)]

    def pose(number):
        frame, time = still.frames[0].copy(), number / still.fps
        size, late = through(blow, time), through(blow, max(0, time - 0.04))
        sunk(frame, skeleton, through(knees, time))
        for bone in BACK:
            frame.rotate(skeleton, bone, turn(UP, -10 * max(size, 0)) @ turn(RIGHT, 9 * size) @ turn(FORWARD, 4 * size))
        thrown, lifted = max(late, 0), max(-late, 0)  # the head goes back with the chest, or the mouth ends up in the scarf
        frame.rotate(skeleton, "neck_01", turn(RIGHT, 20 * lifted + 12 * thrown))
        frame.rotate(skeleton, "head", turn(UP, 16 * late) @ turn(RIGHT, 9 * lifted + 6 * thrown))
        frame.rotate(skeleton, "upperarm_r", turn(FORWARD, -34 * max(late, 0) - 22 * max(-late, 0)) @ turn(RIGHT, 16 * late))
        frame.rotate(skeleton, "lowerarm_r", turn(RIGHT, 46 * abs(late)))
        return frame
    return Motion(skeleton, [pose(i) for i in range(count + 1)], still.fps)


def leant(still, frames, yaw, pitch):
    """How the back stands in each frame of a gesture; yaw brings the right shoulder forward, pitch bends down.
    Points are (share of the clip, degrees)."""
    result = []
    for number in range(frames):
        frame, share = still.copy(), number / (frames - 1)
        result.append((frame, through(yaw, share) / len(BACK), through(pitch, share) / len(BACK)))
    return result


def keyed(poses, times):
    """An arm from pose to pose: times is a list of (seconds, name of the pose), eased in and out between them."""
    def pose(time):
        for (a, low), (b, high) in zip(times, times[1:]):
            if time <= b:
                return blend(poses[low].frames[0], poses[high].frames[0], eased((time - a) / (b - a)))
        return poses[times[-1][1]].frames[0].copy()
    motion = poses[times[0][1]]
    return Motion(motion.skeleton, [pose(i / motion.fps) for i in range(round(times[-1][0] * motion.fps) + 1)], motion.fps)


def gesture(still, source, yaw, pitch, knees=((0, 0), (1, 0))):
    """(arm, body) from the right arm of a clip, a turn of the back and how deep the knees give."""
    skeleton, base = still.skeleton, still.frames[0]
    arm_bones = list(skeleton.below("clavicle_r"))
    arms, bodies = [], []
    for number, (theirs, (body, twist, nod)) in enumerate(zip(source.frames, leant(base, len(source.frames), yaw, pitch))):
        turned = Quaternion()
        sunk(body, skeleton, through(knees, number / (len(source.frames) - 1)))
        for bone in BACK:
            by = turn(UP, twist) @ turn(RIGHT, -nod)
            body.rotate(skeleton, bone, by)
            turned = by @ turned
        body.rotate(skeleton, "neck_01", Quaternion().slerp(turned.inverted(), 0.45))
        body.rotate(skeleton, "head", Quaternion().slerp(turned.inverted(), 0.4))
        arm = base.copy()
        for bone in arm_bones:
            arm.turns[bone] = theirs.turns[bone].copy()
        arms.append(arm)
        bodies.append(body)
    return Motion(skeleton, arms, source.fps), Motion(skeleton, bodies, source.fps)
