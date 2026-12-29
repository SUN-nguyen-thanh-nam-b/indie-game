"""Walking and running at the speeds of the game, with the standing foot nailed to the floor."""
import math

from mathutils import Quaternion, Vector

from motion import FORWARD, UP, Motion, turn

ON_FLOOR = 0.06
HEEL = 0.05  # behind the ankle
SWING = 0.04  # how much higher a foot passes when it has to be down for longer
HIP_YAW, FOOT_YAW = 32, 45
STRAIGHT, BOBS = 0.6, 0.5


def straightened(motion, share=STRAIGHT):
    """Theirs stoop and stick the head out like fighters; this takes back part of it. Arms keep hanging from the back."""
    skeleton = motion.skeleton

    def change(frame):
        for bone in ("spine_01", "spine_02", "spine_03", "neck_01", "head"):
            frame.rotate(skeleton, bone, Quaternion().slerp(frame.turns[bone].inverted(), share))
    return motion.each(change)


def upright(motion, walk):
    """The legs of one clip under the back and arms of a walk, without most of the bobbing."""
    skeleton, frames = motion.skeleton, [f.copy() for f in motion.frames]
    middle = sum(f.hips.z for f in frames) / len(frames)
    for frame, calm in zip(frames, straightened(walk).frames):
        for bone in skeleton.below("spine_01"):
            frame.turns[bone] = calm.turns[bone].copy()
        frame.hips.z = middle + (frame.hips.z - middle) * BOBS
    return Motion(skeleton, frames, motion.fps)


def heading(motion, degrees):
    """The same steps going another way (left is positive) while the chest keeps facing forward."""
    if not degrees:
        return motion
    side = math.copysign(1, degrees)
    part = abs(degrees) / 90
    legs, feet, hips = turn(UP, degrees), turn(UP, -side * (90 - FOOT_YAW) * part), turn(UP, side * HIP_YAW * part)

    def change(frame):
        for name in frame.turns:
            if name.startswith(("thigh", "calf", "foot", "ball")):
                frame.turns[name] = legs @ frame.turns[name] @ feet
        frame.turns["pelvis"] = hips @ frame.turns["pelvis"]
        frame.turns["spine_01"] = turn(UP, side * HIP_YAW * 0.6 * part) @ frame.turns["spine_01"]
        frame.turns["spine_02"] = turn(UP, side * HIP_YAW * 0.25 * part) @ frame.turns["spine_02"]
        frame.hips = legs @ frame.hips
    return motion.each(change)


def stance(heights):
    """(first, last) of the longest run of frames near the floor, going round the end of the loop."""
    count, floor = len(heights), min(heights) + ON_FLOOR
    best = (0, 0)
    for start in range(count):
        if heights[start] < floor and heights[start - 1] >= floor:
            end = start
            while heights[(end + 1) % count] < floor and end - start < count:
                end += 1
            if end - start > best[1] - best[0]:
                best = (start, end)
    return best


def round_seconds(motion, speed):
    """How long one round takes when the standing foot goes back at this speed all by itself. Runners float in between; a
    quicker and shorter step, which nailed() makes, looks like someone in a hurry instead."""
    paths = [f.joints(motion.skeleton) for f in motion.frames[:-1]]
    steps = travel = 0
    for side in "lr":
        ball = [p[f"ball_{side}"] for p in paths]
        first, last = stance([b.z for b in ball])
        steps += last - first
        travel += (ball[first] - ball[last % len(ball)]).dot(FORWARD)
    return travel / steps * len(paths) / speed


def lowest(at, frame, skeleton, side):
    """How far the heel or the ball of a foot is above where it is when standing, whichever is lower."""
    ankle, ball = skeleton.head[f"foot_{side}"], skeleton.head[f"ball_{side}"]
    heel = Vector((ankle.x, ankle.y - HEEL, 0))
    lifted = at[f"foot_{side}"].z + (frame.turns[f"foot_{side}"] @ (heel - ankle)).z
    return min(lifted, at[f"ball_{side}"].z - ball.z)


def nailed(motion, speed, degrees=0, backwards=False, stands=0):
    """Moves the feet so that each one stays put on a floor passing by at this speed. stands: the share of a round for
    which a foot is down; it then passes right under the hips."""
    skeleton, frames = motion.skeleton, [f.copy() for f in motion.frames[:-1]]
    count = len(frames)
    way = turn(UP, degrees) @ FORWARD * (-1 if backwards else 1)
    paths = [f.joints(skeleton) for f in frames]
    ankles, down = {}, {}
    for side in "lr":
        ball = [p[f"ball_{side}"] for p in paths]
        first, last = stance([b.z for b in ball])
        middle = (first + last) / 2
        rest = ball[round(middle) % count].copy()
        if stands:
            first, last = math.ceil(middle - stands * count / 2), math.floor(middle + stands * count / 2)
            rest -= way * rest.dot(way)
        push = {}
        for i in range(first, last + 1):
            push[i] = rest - way * speed * (i - middle) / motion.fps - ball[i % count]
            push[i].z = -lowest(paths[i % count], frames[i % count], skeleton, side) if stands else 0
        gap = first + count - last
        for i in range(1, gap):
            share = i / gap
            push[last + i] = push[last].lerp(push[first], share * share * (3 - 2 * share))
            push[last + i].z += SWING * math.sin(math.pi * share) if stands else 0
        ankles[side] = {i % count: paths[i % count][f"foot_{side}"] + by for i, by in push.items()}
        down[side] = {i % count for i in range(first, last + 1)}
    if stands:
        dip(skeleton, frames, paths, ankles, down)
    miss = 0
    for side, spots in ankles.items():
        for i, ankle in spots.items():
            off = frames[i].reach(skeleton, f"thigh_{side}", f"calf_{side}", f"foot_{side}", ankle)
            miss = max(miss, off if i in down[side] else 0)
    print(f"  nailed at {speed} m/s, {count / motion.fps:.2f} s a round, foot misses by {miss * 100:.1f} cm at most")
    return Motion(skeleton, frames + [frames[0].copy()], motion.fps)


def dip(skeleton, frames, paths, ankles, down):
    """Lowers the hips where a standing foot would be out of reach, as walkers do at the ends of a stride."""
    length = (skeleton.length("thigh_l", "calf_l") + skeleton.length("calf_l", "foot_l")) * 0.995
    wanted = []
    for i, at in enumerate(paths):
        drops = [0]
        for side in "lr":
            if i in down[side]:
                line = at[f"thigh_{side}"] - ankles[side][i]
                drops.append(line.z - math.sqrt(max(length ** 2 - line.x ** 2 - line.y ** 2, 0)))
        wanted.append(max(drops))
    for i, frame in enumerate(frames):
        near = [wanted[(i + k) % len(wanted)] for k in (-2, -1, 0, 1, 2)]
        frame.hips.z -= max(wanted[i], sum(near) / len(near))
    print(f"  hips dip by {max(wanted) * 100:.1f} cm")


def grounded(motion, height):
    """Lifts or lowers the hips by a fixed amount so that the lowest ball of the foot rests at this height."""
    lowest = min(min(p["ball_l"].z, p["ball_r"].z) for p in (f.joints(motion.skeleton) for f in motion.frames))

    def change(frame):
        frame.hips.z += height - lowest
    return motion.each(change)
