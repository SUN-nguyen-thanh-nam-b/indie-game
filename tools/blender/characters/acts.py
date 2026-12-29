"""One-off acts: falling, being hit, and what the right arm does together with the back.

A gesture is two clips: the arm, and its "Body" half that turns the back. The game adds the second one to any steps, so
the arm is written as it would be without that turn.
"""
import math

from mathutils import Quaternion

from motion import FORWARD, RIGHT, UP, Motion, blend, turn

BACK = ("spine_01", "spine_02", "spine_03")
BODY = "Body"
SITTING, DROP = 0.92, 0.36  # where theirs has the hips near the floor, and how long ours takes to get there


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


def fall(still, source):
    """Theirs squats down with both feet first. Ours drops: straight from standing into the part where they go over
    backwards, the right knee a moment ahead of the left, so that shoulder and hip go first."""
    skeleton, base, fps = still.skeleton, still.frames[0], still.fps
    sole = skeleton.head["foot_r"].z
    landing = timed(source, [(0, SITTING), (0.4, 1.3), (0.75, 1.65)])
    drop = round(DROP * fps)
    frames = []
    for number in range(drop + len(landing.frames)):
        time = number / fps
        if number < drop:
            share = number / drop
            frame = blend(base, landing.frames[0], eased(share))
            frame.hips = base.hips.lerp(landing.frames[0].hips, share * share)
            early = blend(base, landing.frames[0], eased(share * 1.5))
            for bone in skeleton.below("thigh_r"):
                frame.turns[bone] = early.turns[bone]
        else:
            frame = landing.frames[number - drop].copy()
        side = through([(0, 0), (DROP * 0.8, 24), (DROP + 0.2, 12), (DROP + 0.5, 4)], time)
        for bone in skeleton.below("spine_01"):
            frame.turns[bone] = turn(FORWARD, side) @ frame.turns[bone]
        frame.turns["pelvis"] = turn(FORWARD, side * 0.6) @ frame.turns["pelvis"]
        frame.hips.x += side * 0.006
        frame.rotate(skeleton, "spine_02", turn(UP, through([(0, 0), (DROP * 0.8, -25), (DROP + 0.4, 0)], time)))
        frame.rotate(skeleton, "head", turn(FORWARD, through([(DROP, 0), (DROP + 0.45, 28), (DROP + 0.55, 21), (DROP + 0.7, 24)], time)))
        for foot in "lr":
            ankle = frame.joints(skeleton)[f"foot_{foot}"]
            if ankle.z < sole or number < drop:
                ankle.z = max(ankle.z, sole) if number >= drop else sole
                frame.reach(skeleton, f"thigh_{foot}", f"calf_{foot}", f"foot_{foot}", ankle)
        frames.append(frame)
    return Motion(skeleton, frames, fps)


def hit(still, seconds=0.6):
    """Thrown back at the right shoulder, the free arm flies out. Fast in, slow out."""
    skeleton, count = still.skeleton, round(seconds * still.fps)
    blow = [(0, 0), (0.09, 1), (0.17, 0.85), (0.36, -0.12), (seconds, 0)]

    def pose(number):
        frame = still.frames[0].copy()
        size = through(blow, number / still.fps)
        late = through(blow, max(0, number / still.fps - 0.04))
        for bone in BACK:
            frame.rotate(skeleton, bone, turn(UP, -8 * size) @ turn(RIGHT, 7 * size) @ turn(FORWARD, 2 * size))
        frame.rotate(skeleton, "neck_01", turn(RIGHT, -16 * late))
        frame.rotate(skeleton, "head", turn(UP, 14 * late) @ turn(RIGHT, -8 * late))
        frame.rotate(skeleton, "upperarm_r", turn(FORWARD, -30 * late) @ turn(RIGHT, 14 * late))
        frame.rotate(skeleton, "lowerarm_r", turn(RIGHT, 42 * late))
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


def gesture(still, source, yaw, pitch):
    """(arm, body) from the right arm of a clip and a turn of the back."""
    skeleton, base = still.skeleton, still.frames[0]
    arm_bones = list(skeleton.below("clavicle_r"))
    arms, bodies = [], []
    for theirs, (body, twist, nod) in zip(source.frames, leant(base, len(source.frames), yaw, pitch)):
        turned = Quaternion()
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


def joined(*motions):
    """One clip after the other."""
    frames = [f.copy() for f in motions[0].frames]
    skeleton, fps = motions[0].skeleton, motions[0].fps
    for following in motions[1:]:
        frames += [f.copy() for f in following.frames[1:]]
    return Motion(skeleton, frames, fps)


def held_at(motion, seconds):
    """Its last pose for a while."""
    return Motion(motion.skeleton, [motion.frames[-1].copy() for _ in range(round(seconds * motion.fps) + 1)], motion.fps)

