"""Held poses for one arm: a torch beside the eyes, a walkie-talkie at the mouth. Written as where the wrist is and where the
held stick points; the hand follows the forearm as far as the stick lets it. The numbers are metres on the woman's build;
on another one the wrist keeps its place beside the joint it belongs to."""
from mathutils import Quaternion, Vector

from hand_poses import Hand
from motion import FORWARD, RIGHT, UP, Motion, basis, turn

FOREARM_ROLLS = 0.6
# the woman's build, from the right shoulder joint: the head, the right hip, and how long her arm is
WOMAN = {"head": Vector((-0.158, 0.020, 0.194)), "thigh_r": Vector((-0.060, -0.004, -0.459))}
WOMANS_ARM = 0.4635
MANS_ARM = 0.522


def arm_length(skeleton):
    return skeleton.length("upperarm_r", "lowerarm_r") + skeleton.length("lowerarm_r", "hand_r")


def fitted(skeleton, side, wrist, beside, on_man=(0, 0, 0)):
    """The wrist from the shoulder of this build: as far from the joint it belongs to, or as far out for the length of the arm.
    on_man: metres further on the man's build, whose jaw and hips stand out more from these joints."""
    if beside is None:
        return Vector(wrist) * (arm_length(skeleton) / WOMANS_ARM)
    man = (arm_length(skeleton) - WOMANS_ARM) / (MANS_ARM - WOMANS_ARM)
    moved = skeleton.head[beside] - skeleton.head["upperarm_r"] - WOMAN[beside] + Vector(on_man) * man
    return Vector(wrist) + Vector((moved.x if side == "r" else -moved.x, moved.y, moved.z))


def held(motion, side, wrist, elbow, stick, palm, slant, blade=(0, 0), beside=None, on_man=(0, 0, 0)):
    """One still pose. wrist: from the shoulder joint; beside: the joint it belongs to, if any; elbow: which way it bends; stick: where a stick in the fist points,
    on the side of the thumb; palm: which way the palm looks, as far as the stick lets it; slant: how the stick lies in it.
    blade: degrees the shoulder goes forward and up with the arm; wrist and elbow count from the shoulder at rest."""
    skeleton = motion.skeleton
    frame = motion.frames[0].copy()
    hand, fore = f"hand_{side}", f"lowerarm_{side}"
    shoulder = frame.joints(skeleton)[f"upperarm_{side}"]
    out = 1 if side == "r" else -1
    frame.rotate(skeleton, f"clavicle_{side}", turn(UP, out * blade[0]) @ turn(FORWARD, -out * blade[1]))
    frame.reach(skeleton, f"upperarm_{side}", fore, hand, shoulder + fitted(skeleton, side, wrist, beside, on_man), shoulder + Vector(elbow))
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
