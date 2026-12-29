"""How a body goes down."""
from acts import BACK, eased, through, timed
from motion import FORWARD, UP, Motion, blend, turn

SITTING, DROP = 0.92, 0.36  # where theirs has the hips near the floor, and how long ours takes to get there
HIPS, ELBOW, WRIST, FINGERS = 0.085, 0.06, 0.045, 0.016  # half as thick as the seat, the sleeve, the hand and a finger


def rest_on_floor(frame, skeleton, side):
    """Lifts the arm where it would go through the floor, and lays the fingers flat."""
    upper, fore, hand, tip = f"upperarm_{side}", f"lowerarm_{side}", f"hand_{side}", f"middle_03_{side}"
    at = frame.joints(skeleton)
    if min(at[fore].z - ELBOW, at[hand].z - WRIST) < 0:
        for _ in range(2):
            at = frame.joints(skeleton)
            wrist, elbow = at[hand].copy(), at[fore].copy()
            wrist.z, elbow.z = max(wrist.z, WRIST), max(elbow.z, ELBOW) + 0.02
            frame.reach(skeleton, upper, fore, hand, wrist, elbow)
    for _ in range(3):
        at = frame.joints(skeleton)
        lowest = min((b for b in skeleton.below(hand)), key=lambda bone: at[bone].z)
        if at[lowest].z >= FINGERS or lowest == hand:
            break
        out = at[lowest] - at[hand]
        flat = out.copy()
        flat.z = FINGERS + 0.002 - at[hand].z
        frame.rotate(skeleton, hand, out.rotation_difference(flat))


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
        for arm, out in (("l", 1), ("r", -1)):
            frame.rotate(skeleton, f"upperarm_{arm}", turn(FORWARD, out * through([(0, 0), (DROP, 38), (DROP + 0.3, 12), (DROP + 0.5, 0)], time)))
        side = through([(0, 0), (DROP * 0.8, 24), (DROP + 0.2, 12), (DROP + 0.5, 4)], time)
        for bone in skeleton.below("spine_01"):
            frame.turns[bone] = turn(FORWARD, side) @ frame.turns[bone]
        frame.turns["pelvis"] = turn(FORWARD, side * 0.6) @ frame.turns["pelvis"]
        frame.hips.x += side * 0.006
        frame.hips.z += through([(DROP, 0), (DROP + 0.07, 0.028), (DROP + 0.16, 0)], time)
        frame.rotate(skeleton, "spine_02", turn(UP, through([(0, 0), (DROP * 0.8, -25), (DROP + 0.4, 0)], time)))
        frame.rotate(skeleton, "head", turn(FORWARD, through([(DROP, 0), (DROP + 0.42, 30), (DROP + 0.52, 17), (DROP + 0.66, 24)], time)))
        frame.hips.z += max(0, HIPS - frame.joints(skeleton)["pelvis"].z)
        for foot in "lr":
            ankle = frame.joints(skeleton)[f"foot_{foot}"]
            if ankle.z < sole or number < drop:
                ankle.z = max(ankle.z, sole) if number >= drop else sole
                frame.reach(skeleton, f"thigh_{foot}", f"calf_{foot}", f"foot_{foot}", ankle)
        for arm in "lr":
            rest_on_floor(frame, skeleton, arm)
        frames.append(frame)
    return Motion(skeleton, frames, fps)
