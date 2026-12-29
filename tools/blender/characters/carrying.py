"""How the arms hold what people carry: the torch beside the eyes, the walkie-talkie on its way from the hip to the mouth."""
from arm_poses import held, pitched
from hand_poses import TORCH, WALKIE

# where the arm aims, up is positive; LookBend.cs bends the back by the rest of the 60 degrees
AIM_UP, AIM_DOWN = 48, -39


def torch(still, aim):
    """Beside the eyes, the lens on the side of the little finger: so the forearm stands up straight under the hand."""
    wrist, elbow = {0: ((-0.07, 0.17, 0.145), (-0.08, 0.23, -0.09)), AIM_UP: ((-0.08, 0.08, 0.24), (-0.09, 0.22, 0.05)),
                    AIM_DOWN: ((-0.06, 0.20, 0.04), (-0.06, 0.11, -0.22))}[aim]
    return held(still, "l", wrist, elbow, -pitched((0.04, 1, 0), aim), (1, 0, 0), TORCH[1])


def radio(still):
    """Below the mouth, the aerial leaning out past the cheek."""
    return held(still, "r", (-0.05, 0.275, -0.015), (0.25, 0.1, -0.35), (0.5, 0.25, 0.85), (-0.2, -1, 0.1), WALKIE[1])


def radio_hip(still):
    """The palm on the walkie that hangs behind the hip: HipTurn and HipHeight in HeldItems.cs."""
    return held(still, "r", (-0.03, -0.13, -0.288), (0.35, -0.40, -0.05), (1, 1, -0.5), (-0.7, 0.5, 0.3), WALKIE[1])


def radio_aside(still):
    """Between hip and mouth the arm goes round the coat."""
    return held(still, "r", (0.24, 0.10, -0.27), (0.45, -0.20, -0.20), (0.3, 0.6, 0.7), (-1, 0.2, 0), WALKIE[1])
