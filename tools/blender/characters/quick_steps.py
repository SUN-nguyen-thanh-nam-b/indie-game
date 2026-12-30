"""Steps that no pack has: sideways without crossing the feet, and a run that glides."""
import math

from mathutils import Quaternion, Vector

from motion import FORWARD, RIGHT, UP, Motion, turn

# the foot on the side of the way lands first, the other one closes up to it, and both are in the air until the next round
SIDE_ROUND = 0.40  # seconds, on the woman's legs
STANDS, CLOSES_AFTER, ROOM = 0.31, 0.31, 0.09  # the first two as shares of a round; metres between the ankles where they meet
WOMANS_LEG = 0.80
CROUCH, HOPS = 0.035, 0.010
LIFTS, TIPTOE = 0.08, 24
LEADS_OUT, CLOSES_OUT, HIPS_TURN = 32, 8, 20  # degrees: hips and the leading foot look a little where the way goes
ARMS_CALM = 0.45
MOST_OF_LEG = 0.985
BEHIND = 0.01  # metres of the ankle behind the hip

RUN_BOBS, RUN_LOW = 0.36, 0.5  # what is left of the hopping, and where between its lowest and its highest that stays
ARM_SWINGS = 1.35


def leg(skeleton):
    return skeleton.length("thigh_l", "calf_l") + skeleton.length("calf_l", "foot_l")


def sidling(walk, speed, way):
    """way: 1 to the right, -1 to the left. The back and the calmed arms are those of a walk; the feet are placed one by one."""
    skeleton = walk.skeleton
    size = leg(skeleton) / WOMANS_LEG
    count = round(SIDE_ROUND * math.sqrt(size) * walk.fps)
    seconds = count / walk.fps
    stride, floor = speed * seconds, STANDS * speed * seconds
    apart = CLOSES_AFTER * stride + ROOM
    lead, close = ("r", "l") if way > 0 else ("l", "r")
    # as in a walk the right foot stands in the middle of its time half a round after the left one, or nearly so
    first = middle_of_stance(walk, lead) + (0.5 - CLOSES_AFTER) / 2 - STANDS / 2
    base = calm(walk).resampled(count, True)

    def pose(number):
        frame = base.frames[number % count].copy()
        round_ = (number / count - first) % 1
        flight = (CLOSES_AFTER + STANDS + 1) / 2
        frame.hips.x = way * 0.012 * math.sin(2 * math.pi * round_)
        frame.hips.y = 0
        frame.hips.z = -CROUCH * size + HOPS * math.cos(2 * math.pi * (round_ - flight))
        frame.turns["pelvis"] = turn(UP, -way * HIPS_TURN) @ frame.turns["pelvis"]
        frame.turns["spine_01"] = turn(UP, -way * HIPS_TURN * 0.5) @ frame.turns["spine_01"]
        for side, start, middle in ((lead, 0, apart / 2), (close, CLOSES_AFTER, -apart / 2)):
            along, lift, tip = step((round_ - start) % 1, middle, floor)
            put(frame, skeleton, side, way * along, lift, tip, LEADS_OUT if side == lead else CLOSES_OUT)
        return frame
    return Motion(skeleton, [pose(number) for number in range(count + 1)], walk.fps)


def step(share, middle, floor):
    """(metres along the way, how high, degrees on tiptoe) of a foot that lands at 0."""
    if share < STANDS:
        stood = share / STANDS
        return middle + floor * (0.5 - stood), 0, TIPTOE * max(0, stood - 0.55) / 0.45 + 8 * max(0, 0.2 - stood) / 0.2
    flown = (share - STANDS) / (1 - STANDS)
    # leaves and lands at the speed of the floor
    ease = flown * flown * (3 - 2 * flown)
    drag = floor / STANDS * (1 - STANDS)
    back = -drag * (flown * (1 - flown) ** 2 - flown * flown * (1 - flown))
    return middle + floor * (ease - 0.5) + back * 0.85, LIFTS * math.sin(math.pi * flown) ** 0.6, TIPTOE + (8 - TIPTOE) * ease


def put(frame, skeleton, side, across, lift, tip, aside):
    """The foot flat or on its ball there; the hips come down to a leg that is too short."""
    out = -1 if side == "l" else 1
    foot = turn(UP, -out * aside)
    ankle, ball = skeleton.head[f"foot_{side}"], skeleton.head[f"ball_{side}"]
    raised = foot @ turn(RIGHT, -tip)
    toes = foot @ (ball - ankle)
    target = Vector((across + toes.x, toes.y - BEHIND, ball.z + lift)) - raised @ (ball - ankle)
    hip = frame.joints(skeleton)[f"thigh_{side}"]
    knee = hip + turn(UP, -out * aside) @ FORWARD - UP * 0.4 + RIGHT * across * 0.4
    frame.reach(skeleton, f"thigh_{side}", f"calf_{side}", f"foot_{side}", target, knee)
    frame.turns[f"foot_{side}"], frame.turns[f"ball_{side}"] = raised, foot


def middle_of_stance(walk, side):
    """The share of a round at which this foot passes under the hips on the floor."""
    paths = [f.joints(walk.skeleton) for f in walk.frames[:-1]]
    ball, hips = [p[f"ball_{side}"] for p in paths], [p["pelvis"] for p in paths]
    low = min(b.z for b in ball)
    standing = [i for i, b in enumerate(ball) if b.z < low + 0.03]
    return min(standing, key=lambda i: abs((ball[i] - hips[i]).y)) / len(paths)


def averaged(turns):
    mean = turns[0].copy()
    for number, q in enumerate(turns[1:], 2):
        p = q.copy()
        p.make_compatible(mean)
        mean = mean.slerp(p, 1 / number)
    return mean


def swung(motion, bone, share):
    """The same swing of a limb round its middle, wider or calmer."""
    skeleton, frames = motion.skeleton, [f.copy() for f in motion.frames]
    parent = skeleton.parent[bone]
    own = [f.turns[parent].inverted() @ f.turns[bone] for f in frames]
    mean = averaged(own)
    for frame, q in zip(frames, own):
        off = q @ mean.inverted()
        if off.w < 0:
            off.negate()
        axis, angle = off.to_axis_angle()
        wanted = frame.turns[parent] @ Quaternion(axis, angle * share) @ mean
        frame.rotate(skeleton, bone, wanted @ frame.turns[bone].inverted())
    return Motion(skeleton, frames, motion.fps)


def calm(walk):
    for bone in ("spine_01", "upperarm_r", "upperarm_l"):
        walk = swung(walk, bone, ARMS_CALM)
    return walk


def gliding(run):
    """Hips that hop take the feet along as they were: the legs fold more under a runner who stays low."""
    skeleton, frames = run.skeleton, [f.copy() for f in run.frames]
    heights = [f.hips.z for f in frames]
    low, high = min(heights), max(heights)
    level = low + (high - low) * RUN_LOW
    length = leg(skeleton) * MOST_OF_LEG
    for frame in frames:
        at = frame.joints(skeleton)
        frame.hips.z = level + (frame.hips.z - level) * RUN_BOBS
        for side in "lr":
            hip = frame.joints(skeleton)[f"thigh_{side}"]
            line = at[f"foot_{side}"] - hip
            goal = hip + line.normalized() * min(line.length, length)
            frame.reach(skeleton, f"thigh_{side}", f"calf_{side}", f"foot_{side}", goal)
    return swung(Motion(skeleton, frames, run.fps), "upperarm_r", ARM_SWINGS)
