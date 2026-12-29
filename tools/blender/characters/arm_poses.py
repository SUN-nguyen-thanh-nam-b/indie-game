"""Held poses for one arm: a torch beside the eyes, a walkie-talkie at the mouth. Written as where the wrist is and where the
held stick points; the hand follows the forearm as far as the stick lets it."""
from mathutils import Quaternion, Vector

from hand_poses import Hand
from motion import FORWARD, RIGHT, UP, Motion, basis, turn

FOREARM_ROLLS = 0.6


def held(motion, side, wrist, elbow, stick, palm, slant, blade=(0, 0)):
    """One still pose. wrist: from the shoulder joint; elbow: which way it bends; stick: where a stick in the fist points,
    on the side of the thumb; palm: which way the palm looks, as far as the stick lets it; slant: how the stick lies in it.
    blade: degrees the shoulder goes forward and up with the arm; wrist and elbow count from the shoulder at rest."""
    skeleton = motion.skeleton
    frame = motion.frames[0].copy()
    hand, fore = f"hand_{side}", f"lowerarm_{side}"
    shoulder = frame.joints(skeleton)[f"upperarm_{side}"]
    out = 1 if side == "r" else -1
    frame.rotate(skeleton, f"clavicle_{side}", turn(UP, out * blade[0]) @ turn(FORWARD, -out * blade[1]))
    frame.reach(skeleton, f"upperarm_{side}", fore, hand, shoulder + Vector(wrist), shoulder + Vector(elbow))
    rest = Hand(skeleton, side)
    own_stick, _ = rest.stick(slant)
    turned = basis(Vector(stick), Vector(palm)) @ basis(own_stick, rest.palm).inverted()

    at = frame.joints(skeleton)
    arm = (at[hand] - at[fore]).normalized()
    print(f"  {side} wrist bends {(turned @ rest.forward).angle(arm) * 57.3:.0f} degrees")
    straight = (turned @ rest.forward).rotation_difference(arm) @ turned
    roll = straight @ frame.turns[fore].inverted()
    if roll.w < 0:
        roll.negate()
    frame.turns[fore] = Quaternion().slerp(roll, FOREARM_ROLLS) @ frame.turns[fore]
    frame.turns[hand] = turned
    return Motion(skeleton, [frame, frame.copy()], motion.fps)


def pitched(vector, degrees):
    return turn(RIGHT, degrees) @ Vector(vector)
