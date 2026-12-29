"""How each of our clips is made from the Quaternius packs. Names of theirs end in _Loop when they loop."""
import functools
import math

from acts import BODY, fall, gesture, held_at, hit, joined, timed
from arm_poses import held, pitched
from gait import grounded, heading, nailed, round_seconds, straightened, upright
from hand_poses import FIST, LOOSE, OPEN, TORCH, WALKIE, Hand, with_hands
from motion import RIGHT, UP, Motion, turn
from mathutils import Quaternion, Vector

WALK, RUN = 3.0, 5.0
# nobody walks at 3 m/s: the legs borrow a little of a jog, the rest of the body none. Then how long a round takes,
# against the time in which a foot would stand still by itself
WALK_IS_JOG, WALK_ROUND, WALK_STANDS = 0.25, 1.1, 0.38
RUN_IS_JOG, RUN_ROUND, RUN_STRAIGHT = 1.0, 0.78, 0.35
STANCE_WIDTH, STANCE_DEPTH, TOES_OUT = 0.095, 0.025, 8
HIPS_BELOW_REST = 0.002
# stepping round on the spot: SurvivorPose.TurnSpeed, seconds for one step of each foot, how much of that a foot is up
TURN_SPEED, TURN_ROUND, FOOT_UP, STEP_HEIGHT = 150, 0.5, 0.4, 0.05
# where the arm aims, up is positive; LookBend.cs bends the back by the rest of the 60 degrees
AIM_UP, AIM_DOWN = 48, -39


def steps(pack, speed, jog, pace, degrees=0, backwards=False):
    walk, run = pack("Walk_Loop"), pack("Jog_Fwd_Loop")
    mix = walk.mixed(run, jog, 120)
    count = round(round_seconds(mix, speed) * pace * mix.fps)
    motion = mix.resampled(count, True)
    motion = upright(motion, walk.resampled(count, True)) if speed == WALK else straightened(motion, RUN_STRAIGHT)
    motion = grounded(motion, mix.skeleton.head["ball_l"].z)
    if backwards:
        motion = motion.reversed()
    return nailed(heading(motion, degrees), speed, degrees, backwards, WALK_STANDS if speed == WALK else 0)


def put_foot(frame, skeleton, side, out, yaw=0, lift=0):
    """Under its own hip; yaw: how far it is left behind by a body that turns above it."""
    round_body = turn(UP, yaw)
    ankle = round_body @ Vector((out * STANCE_WIDTH, STANCE_DEPTH * -out, 0)) + UP * (skeleton.head["foot_l"].z + lift)
    knee = frame.joints(skeleton)[f"thigh_{side}"] + turn(UP, yaw / 2) @ Vector((out * 0.08, 1, -0.4))
    frame.reach(skeleton, f"thigh_{side}", f"calf_{side}", f"foot_{side}", ankle, knee)
    for bone in ("foot", "ball"):
        frame.turns[f"{bone}_{side}"] = round_body @ turn(UP, -out * TOES_OUT)


def loosen_wrist(frame, skeleton, side, share=0.6):
    """Hands that hang go on in the direction of the forearm."""
    hand, at = f"hand_{side}", frame.joints(skeleton)
    fingers = frame.turns[hand] @ (skeleton.head[f"middle_01_{side}"] - skeleton.head[hand])
    straight = fingers.rotation_difference(at[hand] - at[f"lowerarm_{side}"])
    frame.rotate(skeleton, hand, Quaternion().slerp(straight, share))


def standing(pack):
    """Their idle stands like a boxer; ours is a friend who waits: feet under the hips, arms down, eyes ahead."""
    source = pack("Idle_Loop")
    skeleton = source.skeleton

    middle = sum((f.hips for f in source.frames), Vector()) / len(source.frames)

    def change(frame):
        frame.hips = (frame.hips - middle) * 0.5 - UP * HIPS_BELOW_REST
        for side, out in (("l", -1), ("r", 1)):
            put_foot(frame, skeleton, side, out)
            shoulder = frame.joints(skeleton)[f"upperarm_{side}"]
            wrist, elbow = Vector((out * 0.13, 0.05, -0.47)), Vector((out * 0.3, -0.2, -0.25))
            frame.reach(skeleton, f"upperarm_{side}", f"lowerarm_{side}", f"hand_{side}", shoulder + wrist, shoulder + elbow)
            loosen_wrist(frame, skeleton, side)
    return straightened(source).each(change)


def turning(pack):
    """Steps round to the right on the spot. Seen from the body a standing foot goes round to the left."""
    still = standing(pack)
    skeleton, count = still.skeleton, round(TURN_ROUND * still.fps)
    reach = TURN_SPEED * TURN_ROUND * (1 - FOOT_UP) / 2

    def pose(number):
        frame = still.frames[0].copy()
        frame.hips -= UP * HIPS_BELOW_REST
        for side, out, start in (("l", -1, 0), ("r", 1, 0.5)):
            phase = (number / count + start) % 1
            if phase < FOOT_UP:
                share = phase / FOOT_UP
                yaw, lift = reach * math.cos(math.pi * share), STEP_HEIGHT * math.sin(math.pi * share)
            else:
                yaw, lift = reach * (2 * (phase - FOOT_UP) / (1 - FOOT_UP) - 1), 0
            put_foot(frame, skeleton, side, out, yaw, lift)
        return frame
    return Motion(skeleton, [pose(number) for number in range(count + 1)], still.fps)


def torch(pack, aim):
    """Beside the eyes, the lens on the side of the little finger: so the forearm stands up straight under the hand."""
    wrist, elbow = {0: ((-0.07, 0.17, 0.145), (-0.08, 0.23, -0.09)), AIM_UP: ((-0.08, 0.08, 0.24), (-0.09, 0.22, 0.05)),
                    AIM_DOWN: ((-0.06, 0.20, 0.04), (-0.06, 0.11, -0.22))}[aim]
    return held(standing(pack), "l", wrist, elbow, -pitched((0.04, 1, 0), aim), (1, 0, 0), TORCH[1])


def radio(pack):
    return held(standing(pack), "r", (-0.07, 0.23, 0.03), (0.25, 0.1, -0.35), (0.15, 0.1, 1), (-0.2, -1, 0.1), WALKIE[1])


def swing(pack):
    """Draws the fist back, throws it out as far as the shoulder goes and leaves it there for a moment."""
    punch = timed(pack("Punch_Cross"), [(0, 0.1), (0.14, 0.19), (0.24, 0.34), (0.42, 0.42), (0.7, 0.75)])
    return gesture(standing(pack), punch, [(0, 0), (0.2, -20), (0.36, 34), (0.6, 28), (1, 0)], [(0, 0), (0.2, -3), (0.36, 10), (0.6, 8), (1, 0)])


def cast(pack):
    """The open hand goes out from the chest and stays there while the mind does the work."""
    out = timed(pack("Spell_Simple_Enter").mirrored(), [(0, 0.1), (0.26, 0.53)])
    push = pack("Spell_Simple_Shoot").mirrored()
    return gesture(standing(pack), joined(out, push, held_at(push, 0.15)), [(0, 0), (0.12, -10), (0.35, 24), (0.75, 22), (1, 0)],
                   [(0, 0), (0.12, -6), (0.35, 6), (0.75, 5), (1, 0)])


def reach(pack):
    """Leans in after the hand."""
    return gesture(standing(pack), pack("Interact").mirrored().cut(0.2, 1.2), [(0, 0), (0.4, 18), (0.65, 18), (1, 0)], [(0, 0), (0.4, 20), (0.65, 20), (1, 0)])


CLIPS = {
    "Idle": standing,
    "WalkForward": lambda p: steps(p, WALK, WALK_IS_JOG, WALK_ROUND),
    "WalkLeft": lambda p: steps(p, WALK, WALK_IS_JOG, WALK_ROUND, 90),
    "WalkRight": lambda p: steps(p, WALK, WALK_IS_JOG, WALK_ROUND, -90),
    "WalkBack": lambda p: steps(p, WALK, WALK_IS_JOG, WALK_ROUND, 0, True),
    "WalkBackLeft": lambda p: steps(p, WALK, WALK_IS_JOG, WALK_ROUND, -45, True),
    "WalkBackRight": lambda p: steps(p, WALK, WALK_IS_JOG, WALK_ROUND, 45, True),
    "Run": lambda p: steps(p, RUN, RUN_IS_JOG, RUN_ROUND),
    "Fall": lambda p: fall(standing(p), p("Death01")),
    "Hit": lambda p: hit(standing(p)),
    "Swing": lambda p: swing(p)[0],
    "Cast": lambda p: cast(p)[0],
    "Reach": lambda p: reach(p)[0],
    "Swing" + BODY: lambda p: swing(p)[1],
    "Cast" + BODY: lambda p: cast(p)[1],
    "Reach" + BODY: lambda p: reach(p)[1],
    "TurnRight": turning,
    "TurnLeft": lambda p: turning(p).mirrored(),
    "TorchUp": lambda p: torch(p, AIM_UP),
    "TorchLevel": lambda p: torch(p, 0),
    "TorchDown": lambda p: torch(p, AIM_DOWN),
    "Radio": radio,
}

RIGHT_FINGERS = {"Swing": FIST, "Reach": OPEN}


@functools.lru_cache(maxsize=None)
def hand(skeleton, side):
    return Hand(skeleton, side)


def in_hands(name, motion):
    """The left hand always holds the torch; the right one hangs loose unless the clip needs it."""
    left, right = hand(motion.skeleton, "l"), hand(motion.skeleton, "r")
    fingers = right.closed(WALKIE) if name == "Radio" else right.posed(RIGHT_FINGERS.get(name, LOOSE))
    return with_hands(motion, left.closed(TORCH), None if name == "Cast" else fingers)
