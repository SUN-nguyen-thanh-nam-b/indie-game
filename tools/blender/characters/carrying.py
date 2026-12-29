"""How the arms hold what people carry: the torch beside the eyes, the walkie-talkie on its way from the hip to the mouth."""
from arm_poses import held, pitched
from hand_poses import TORCH, WALKIE

# where the arm aims, up is positive; LookBend.cs bends the back by the rest of the 60 degrees
AIM_UP, AIM_DOWN = 48, -39


def torch(still, aim):
    """Beside the eyes, the lens on the side of the little finger: so the forearm stands up straight under the hand."""
    wrist, elbow = {0: ((-0.07, 0.17, 0.145), (-0.08, 0.23, -0.09)), AIM_UP: ((-0.08, 0.08, 0.24), (-0.09, 0.22, 0.05)),
                    AIM_DOWN: ((-0.06, 0.20, 0.04), (-0.06, 0.11, -0.22))}[aim]
    return held(still, "l", wrist, elbow, -pitched((0.04, 1, 0), aim), (1, 0, 0), TORCH[1], beside="head")


def radio(still):
    """Below the mouth, the aerial leaning out past the cheek."""
    return held(still, "r", (-0.05, 0.285, 0.006), (0.25, 0.1, -0.35), (0.5, 0.25, 0.85), (-0.2, -1, 0.1), WALKIE[1], beside="head", on_man=(0, 0.036, 0))


def radio_hip(still):
    """The palm on the walkie that hangs behind the hip: HipTurn and HipHeight in HeldItems.cs. The aerial lies along the
    back of the coat, so that the walkie turns over on the cloth and not through it."""
    return held(still, "r", (-0.09, -0.16, -0.35), (0.35, -1, -0.1), (1, 0.1, -0.1), (-0.2, 1, 0), WALKIE[1], beside="thigh_r", on_man=(0, 0.025, 0))


def radio_aside(still):
    """Between hip and mouth the arm goes round the coat, wide enough for the walkie."""
    return held(still, "r", (0.24, -0.08, -0.35), (0.3, -0.7, -0.3), (0.8, -0.1, 0.6), (-0.7, 0.7, 0), WALKIE[1])
