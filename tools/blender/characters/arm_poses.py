"""Held poses for one arm: a torch at the hip, a walkie-talkie at the mouth. Written as where the wrist is and how the
hand lies; the fingers keep the grip of the source clip."""
from mathutils import Vector

from motion import Motion, basis, turn, RIGHT


def hand_frame(skeleton, side):
    head = skeleton.head
    return basis(head[f"middle_01_{side}"] - head[f"hand_{side}"], head[f"index_01_{side}"] - head[f"pinky_01_{side}"])


def held(motion, side, wrist, elbow, points, stick, grip):
    """One still pose. wrist: from the shoulder joint; elbow: which way it bends; stick: where a stick in the fist points,
    from the little finger to the index finger; points: where the hand points, as far as the stick lets it; grip: a frame to
    take the fingers from."""
    skeleton = motion.skeleton
    frame = motion.frames[0].copy()
    shoulder = frame.joints(skeleton)[f"upperarm_{side}"]
    frame.reach(skeleton, f"upperarm_{side}", f"lowerarm_{side}", f"hand_{side}", shoulder + Vector(wrist), shoulder + Vector(elbow))
    hand = f"hand_{side}"
    frame.turns[hand] = basis(Vector(points) - Vector(stick).normalized() * Vector(stick).normalized().dot(points), Vector(stick)) @ hand_frame(skeleton, side).inverted()
    for finger in list(skeleton.below(hand))[1:]:
        frame.turns[finger] = frame.turns[hand] @ grip.turns[hand].inverted() @ grip.turns[finger]
    return Motion(skeleton, [frame, frame.copy()], motion.fps)


def pitched(vector, degrees):
    return turn(RIGHT, degrees) @ Vector(vector)
