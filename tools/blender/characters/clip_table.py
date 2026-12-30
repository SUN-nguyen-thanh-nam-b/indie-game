"""How each of our clips is made from the Quaternius packs. Names of theirs end in _Loop when they loop."""
import functools
import math

from acts import BODY, gesture, hit, keyed
from arm_poses import fitted, held
from carrying import AIM_DOWN, AIM_UP, radio, radio_aside, radio_hip, torch
from falling import fall
from gait import grounded, heading, nailed, round_seconds, straightened, upright
from hand_poses import FIST, LOOSE, OPEN, TORCH, WALKIE, Hand, with_hands
from quick_steps import gliding, sidling
from motion import FORWARD, RIGHT, UP, Motion, turn
from mathutils import Quaternion, Vector

WALK, RUN = 3.0, 5.0
# nobody walks at 3 m/s: the legs borrow a little of a jog, the rest of the body none. Then how long a round takes,
# against the time in which a foot would stand still by itself
WALK_IS_JOG, WALK_ROUND, WALK_STANDS = 0.25, 1.1, 0.38
RUN_IS_JOG, RUN_ROUND, RUN_STRAIGHT = 1.0, 0.69, 0.35
STANCE_WIDTH, STANCE_DEPTH, TOES_OUT = 0.97, 0.025, 8  # the first as a share of the width of the hips
HIPS_BELOW_REST = 0.002
HAND_ASIDE, ARM_ASIDE = 28, 8  # degrees: a free arm of somebody in a coat passes beside the pocket, not before the belly
HELD_OUT = (0.28, 0.29, -0.06)  # metres from the shoulder to the wrist: beside the chest, where the hand hides the face from nobody
PALM_LOOKS_DOWN = 0.60  # to one ahead: the fingers lean ahead, or the wrist bends further than a wrist can
CHEST_RISES, SHOULDERS_RISE = 2.2, 2.5  # degrees with every breath
# stepping round on the spot: SurvivorPose.TurnSpeed, seconds for one step of each foot, how much of that a foot is up
TURN_SPEED, TURN_ROUND, FOOT_UP, STEP_HEIGHT = 150, 0.5, 0.4, 0.05


def steps(pack, speed, jog, pace, degrees=0, backwards=False):
    walk, run = pack("Walk_Loop"), pack("Jog_Fwd_Loop")
    mix = walk.mixed(run, jog, 120)
    count = round(round_seconds(mix, speed) * pace * mix.fps)
    motion = mix.resampled(count, True)
    motion = upright(motion, walk.resampled(count, True)) if speed == WALK else straightened(motion, RUN_STRAIGHT)
    if speed == WALK:
        motion = motion.each(lambda frame: arm_aside(frame, mix.skeleton))
    motion = grounded(motion, mix.skeleton.head["ball_l"].z)
    if speed == RUN:
        motion = gliding(motion)
    if backwards:
        motion = motion.reversed()
    return nailed(heading(motion, degrees), speed, degrees, backwards, WALK_STANDS if speed == WALK else 0)


def arm_aside(frame, skeleton):
    """The left arm needs none of this: it holds the torch."""
    frame.rotate(skeleton, "upperarm_r", turn(FORWARD, -ARM_ASIDE) @ turn(UP, -HAND_ASIDE))


def put_foot(frame, skeleton, side, out, yaw=0, lift=0):
    """Under its own hip; yaw: how far it is left behind by a body that turns above it."""
    round_body = turn(UP, yaw)
    ankle = round_body @ Vector((out * STANCE_WIDTH * abs(skeleton.head["thigh_l"].x), STANCE_DEPTH * -out, 0)) + UP * (skeleton.head["foot_l"].z + lift)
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
            wrist, elbow = fitted(skeleton, side, (out * 0.13, 0.05, -0.47), None), Vector((out * 0.3, -0.2, -0.25))
            frame.reach(skeleton, f"upperarm_{side}", f"lowerarm_{side}", f"hand_{side}", shoulder + wrist, shoulder + elbow)
            loosen_wrist(frame, skeleton, side)
    still = straightened(source).each(change)
    for number, frame in enumerate(still.frames):
        breathe(frame, skeleton, math.sin(math.pi * number / (len(still.frames) - 1)) ** 2)
    return still


def breathe(frame, skeleton, full):
    """full: 0 breathed out, 1 breathed in. The chest rises, the shoulders with it, the head stays level."""
    frame.rotate(skeleton, "spine_02", turn(RIGHT, CHEST_RISES * full))
    frame.rotate(skeleton, "neck_01", turn(RIGHT, -CHEST_RISES * full))
    for side, out in (("l", -1), ("r", 1)):
        frame.rotate(skeleton, f"clavicle_{side}", turn(FORWARD, -out * SHOULDERS_RISE * full))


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


def swing(still):
    """A blow from above: the fist goes up behind the ear, comes down ahead of the shoulder, and the weight with it.
    The arm and the hips carry the blow: a chest that turns further wrings the coat."""
    arm = keyed({
        "down": still,
        "raised": held(still, "r", (0.08, -0.12, 0.20), (0.35, -0.10, 0.02), (0, -0.7, 1), (-1, 0, 0.2), 0, (-6, 14)),
        "landed": held(still, "r", (0.05, 0.46, -0.08), (0.35, 0.15, -0.20), (-0.1, 0.4, 1), (-1, 0, 0), 0, (14, 4)),
        "through": held(still, "r", (0.05, 0.36, -0.32), (0.35, 0.05, -0.25), (-0.1, 0.9, 0.5), (-1, -0.2, 0), 0, (10, 0)),
        "aside": held(still, "r", (0.20, 0.16, -0.42), (0.40, -0.10, -0.25), (-0.1, 0.9, 0.2), (-1, 0, 0), 0),
    }, [(0, "down"), (0.17, "raised"), (0.21, "raised"), (0.31, "landed"), (0.42, "through"), (0.52, "through"), (0.72, "aside"), (0.95, "down")])
    return gesture(still, arm, [(0, 0), (0.2, -13), (0.34, 16), (0.55, 14), (1, 0)], [(0, 0), (0.2, -7), (0.34, 16), (0.55, 14), (1, 0)],
                   [(0, 0), (0.2, 0), (0.36, 0.06), (0.55, 0.05), (1, 0)])


def cast(still):
    """The hand gathers something before the shoulder, then holds it out beside the chest, palm ahead, for as long as the mind
    needs, and strains against what it holds. The back goes along with it."""
    def out(aside, ahead, up, tilt):
        wrist = tuple(at + more for at, more in zip(HELD_OUT, (aside, ahead, up)))
        return held(still, "r", wrist, (0.45, 0.05, -0.28), (-1, 0, tilt), (0, 1, tilt - PALM_LOOKS_DOWN), 0, (8, 6), "head", (0.01, 0.04, -0.025))  # his arms are longer
    arm = keyed({
        "down": still,
        "gathered": held(still, "r", (0.04, 0.26, 0.0), (0.35, -0.05, -0.25), (0, -1, 0.4), (-1, 0, 0), 0, (0, 8)),
        "out": out(0, 0, 0, 0.10), "up": out(0.012, 0.012, 0.016, 0.03), "off": out(0.028, 0.018, 0.004, 0.09),
        "ahead": held(still, "r", (0.13, 0.27, -0.27), (0.40, 0.05, -0.20), (-0.3, -0.6, 0.6), (-1, 0, 0), 0, (2, 4)),
    }, [(0, "down"), (0.09, "ahead"), (0.20, "gathered"), (0.25, "gathered"), (0.36, "out"), (0.49, "up"), (0.61, "off"), (0.72, "up"), (0.84, "out"),
        (0.95, "up"), (1.1, "off")])
    return gesture(still, arm, [(0, 0), (0.2, -12), (0.34, 2), (0.8, 1), (1, 0)], [(0, 0), (0.2, -5), (0.34, 2), (0.8, 1), (1, 0)])


def reach(pack):
    """Leans in after the hand."""
    return gesture(standing(pack), pack("Interact").mirrored().cut(0.2, 1.2), [(0, 0), (0.4, 18), (0.65, 18), (1, 0)], [(0, 0), (0.4, 20), (0.65, 20), (1, 0)])


CLIPS = {
    "Idle": standing,
    "WalkForward": lambda p: steps(p, WALK, WALK_IS_JOG, WALK_ROUND),
    "WalkLeft": lambda p: sidling(steps(p, WALK, WALK_IS_JOG, WALK_ROUND), WALK, -1),
    "WalkRight": lambda p: sidling(steps(p, WALK, WALK_IS_JOG, WALK_ROUND), WALK, 1),
    "WalkBack": lambda p: steps(p, WALK, WALK_IS_JOG, WALK_ROUND, 0, True),
    "WalkBackLeft": lambda p: steps(p, WALK, WALK_IS_JOG, WALK_ROUND, -45, True),
    "WalkBackRight": lambda p: steps(p, WALK, WALK_IS_JOG, WALK_ROUND, 45, True),
    "Run": lambda p: steps(p, RUN, RUN_IS_JOG, RUN_ROUND),
    "Fall": lambda p: fall(standing(p), p("Death01")),
    "Hit": lambda p: hit(standing(p)),
    "Swing": lambda p: swing(standing(p))[0],
    "Cast": lambda p: cast(standing(p))[0],
    "Reach": lambda p: reach(p)[0],
    "Swing" + BODY: lambda p: swing(standing(p))[1],
    "Cast" + BODY: lambda p: cast(standing(p))[1],
    "Reach" + BODY: lambda p: reach(p)[1],
    "TurnRight": turning,
    "TurnLeft": lambda p: turning(p).mirrored(),
    "TorchUp": lambda p: torch(standing(p), AIM_UP),
    "TorchLevel": lambda p: torch(standing(p), 0),
    "TorchDown": lambda p: torch(standing(p), AIM_DOWN),
    "Radio": lambda p: radio(standing(p)),
    "RadioHip": lambda p: radio_hip(standing(p)),
    "RadioAside": lambda p: radio_aside(standing(p)),
}

RIGHT_FINGERS = {"Swing": FIST, "Reach": OPEN, "Cast": OPEN}


@functools.lru_cache(maxsize=None)
def hand(skeleton, side):
    return Hand(skeleton, side)


def in_hands(name, motion):
    """The left hand always holds the torch; the right one hangs loose unless the clip needs it."""
    left, right = hand(motion.skeleton, "l"), hand(motion.skeleton, "r")
    fingers = right.closed(WALKIE) if name.startswith("Radio") else right.posed(RIGHT_FINGERS.get(name, LOOSE))
    return with_hands(motion, left.closed(TORCH), fingers)
