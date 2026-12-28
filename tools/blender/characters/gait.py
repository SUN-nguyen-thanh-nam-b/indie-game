"""Walking and running at the speeds of the game, with the standing foot nailed to the floor."""
import math

from motion import FORWARD, UP, Motion, turn

ON_FLOOR = 0.06
QUICKER = 0.78
HIP_YAW, FOOT_YAW = 32, 45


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
    """How long one round takes: by itself the standing foot would go back at this speed, in floating leaps; a quicker
    and shorter step, which nailed() makes, looks like someone in a hurry instead."""
    paths = [f.joints(motion.skeleton) for f in motion.frames[:-1]]
    steps = travel = 0
    for side in "lr":
        ball = [p[f"ball_{side}"] for p in paths]
        first, last = stance([b.z for b in ball])
        steps += last - first
        travel += (ball[first] - ball[last % len(ball)]).dot(FORWARD)
    return travel / steps * len(paths) / speed * QUICKER


def nailed(motion, speed, degrees=0, backwards=False):
    """Moves the feet so that each one stays put on a floor passing by at this speed."""
    skeleton, frames = motion.skeleton, [f.copy() for f in motion.frames[:-1]]
    count = len(frames)
    way = turn(UP, degrees) @ FORWARD * (-1 if backwards else 1)
    miss = 0
    for side in "lr":
        paths = [f.joints(skeleton) for f in frames]
        ball = [p[f"ball_{side}"] for p in paths]
        first, last = stance([b.z for b in ball])
        middle = (first + last) / 2
        rest = ball[round(middle) % count].copy()
        rest.z = min(b.z for b in ball)
        push = {}
        for i in range(first, last + 1):
            goal = rest - way * speed * (i - middle) / motion.fps
            goal.z = ball[i % count].z
            push[i] = goal - ball[i % count]
        gap = first + count - last
        for i in range(1, gap):
            share = i / gap
            share = share * share * (3 - 2 * share)
            push[last + i] = push[last].lerp(push[first], share)
        for i, by in push.items():
            frame = frames[i % count]
            ankle = paths[i % count][f"foot_{side}"] + by
            off = frame.reach(skeleton, f"thigh_{side}", f"calf_{side}", f"foot_{side}", ankle)
            miss = max(miss, off if i <= last else 0)
    print(f"  nailed at {speed} m/s, {count / motion.fps:.2f} s a round, foot misses by {miss * 100:.1f} cm at most")
    return Motion(skeleton, frames + [frames[0].copy()], motion.fps)


def grounded(motion, height):
    """Lifts or lowers the hips by a fixed amount so that the lowest ball of the foot rests at this height."""
    lowest = min(min(p["ball_l"].z, p["ball_r"].z) for p in (f.joints(motion.skeleton) for f in motion.frames))

    def change(frame):
        frame.hips.z += height - lowest
    return motion.each(change)
