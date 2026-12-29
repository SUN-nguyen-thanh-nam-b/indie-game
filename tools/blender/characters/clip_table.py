"""How each of our clips is made from the Quaternius packs. Names of theirs end in _Loop when they loop."""
import functools

from arm_poses import held, pitched
from gait import grounded, heading, nailed, round_seconds
from hand_poses import FIST, LOOSE, TORCH, WALKIE, Hand, with_hands
from motion import RIGHT, UP, turn
from mathutils import Vector

WALK, RUN = 3.0, 5.0
WALK_IS_JOG, RUN_IS_JOG = 0.5, 1.0
STANCE_WIDTH, STANCE_DEPTH, TOES_OUT = 0.095, 0.025, 8
HIPS_BELOW_REST = 0.012
LOWEST_BEAM = -34


def steps(pack, speed, jog, degrees=0, backwards=False):
    walk, run = pack("Walk_Loop"), pack("Jog_Fwd_Loop")
    mix = walk.mixed(run, jog, 120)
    count = round(round_seconds(mix, speed) * mix.fps)
    motion = grounded(mix.resampled(count, True), mix.skeleton.head["ball_l"].z)
    if backwards:
        motion = motion.reversed()
    return nailed(heading(motion, degrees), speed, degrees, backwards)


def standing(pack):
    """Their idle stands like a boxer; ours is a friend who waits: feet under the hips, arms down, eyes ahead."""
    source = pack("Idle_Loop")
    skeleton = source.skeleton

    middle = sum((f.hips for f in source.frames), Vector()) / len(source.frames)

    def change(frame):
        frame.hips = (frame.hips - middle) * 0.5 - UP * HIPS_BELOW_REST
        for side, out in (("l", -1), ("r", 1)):
            ankle = Vector((out * STANCE_WIDTH, STANCE_DEPTH * -out, skeleton.head["foot_l"].z))
            knee = frame.joints(skeleton)[f"thigh_{side}"] + Vector((out * 0.08, 1, -0.4))
            frame.reach(skeleton, f"thigh_{side}", f"calf_{side}", f"foot_{side}", ankle, knee)
            for bone in ("foot", "ball"):
                frame.turns[f"{bone}_{side}"] = turn(UP, -out * TOES_OUT)
            shoulder = frame.joints(skeleton)[f"upperarm_{side}"]
            wrist, elbow = Vector((out * 0.13, 0.05, -0.47)), Vector((out * 0.3, -0.2, -0.25))
            frame.reach(skeleton, f"upperarm_{side}", f"lowerarm_{side}", f"hand_{side}", shoulder + wrist, shoulder + elbow)
        frame.rotate(skeleton, "neck_01", turn(RIGHT, 6))
    return source.each(change)


def torch(pack, pitch):
    wrist, elbow = {0: ((-0.02, 0.20, -0.42), (-0.1, -0.3, -0.25)), 40: ((-0.02, 0.33, -0.20), (-0.12, -0.1, -0.4)),
                    -40: ((-0.07, 0.12, -0.46), (-0.2, -0.3, -0.25))}[pitch]
    return held(standing(pack), "l", wrist, elbow, pitched((0.04, 1, 0.08), max(pitch, LOWEST_BEAM)), (1, 0, 0), TORCH[1])


def radio(pack):
    return held(standing(pack), "r", (-0.07, 0.23, 0.03), (0.25, 0.1, -0.35), (0.15, 0.1, 1), (-0.2, -1, 0.1), WALKIE[1])


def right_arm(pack, source):
    """Only the right arm of a clip, on our standing body. In the game that arm goes on top of any steps."""
    still = standing(pack).frames[0]

    def change(frame):
        arm = {bone: frame.turns[bone] for bone in source.skeleton.below("clavicle_r")}
        frame.turns = {**{bone: q.copy() for bone, q in still.turns.items()}, **arm}
        frame.hips = still.hips.copy()
    return source.each(change)


CLIPS = {
    "Idle": standing,
    "WalkForward": lambda p: steps(p, WALK, WALK_IS_JOG),
    "WalkLeft": lambda p: steps(p, WALK, WALK_IS_JOG, 90),
    "WalkRight": lambda p: steps(p, WALK, WALK_IS_JOG, -90),
    "WalkBack": lambda p: steps(p, WALK, WALK_IS_JOG, 0, True),
    "WalkBackLeft": lambda p: steps(p, WALK, WALK_IS_JOG, -45, True),
    "WalkBackRight": lambda p: steps(p, WALK, WALK_IS_JOG, 45, True),
    "Run": lambda p: steps(p, RUN, RUN_IS_JOG),
    "Fall": lambda p: p("Death01").cut(0, 1.5),
    "Hit": lambda p: p("Hit_Chest"),
    "Swing": lambda p: right_arm(p, p("Punch_Cross").cut(0.1, 0.7)),
    "Cast": lambda p: right_arm(p, p("Spell_Simple_Enter").mirrored().cut(0.1, 0.53)),
    "Reach": lambda p: right_arm(p, p("Interact").mirrored().cut(0.2, 1.2)),
    "TorchUp": lambda p: torch(p, 40),
    "TorchLevel": lambda p: torch(p, 0),
    "TorchDown": lambda p: torch(p, -40),
    "Radio": radio,
}

OWN_FINGERS = ("Cast", "Reach")


@functools.lru_cache(maxsize=None)
def hand(skeleton, side):
    return Hand(skeleton, side)


def in_hands(name, motion):
    """The left hand always holds the torch; the right one hangs loose unless the clip needs it."""
    left, right = hand(motion.skeleton, "l"), hand(motion.skeleton, "r")
    fingers = right.closed(WALKIE) if name == "Radio" else right.posed(FIST if name == "Swing" else LOOSE)
    return with_hands(motion, left.closed(TORCH), None if name in OWN_FINGERS else fingers)
