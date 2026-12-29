"""What makes one top differ from another."""
from dataclasses import dataclass


@dataclass(frozen=True)
class Cut:
    """What makes the outline of one top differ from another, in metres."""

    ease: float = 0.024  # how far the cloth stands off the body
    hips: float = 0.034  # the same round the hips; less than this and trousers show through
    hem: float = -0.075  # from the hip joints; higher than this and waistbands show
    shoulders: float = 0.0  # padding on top of the shoulders
    straight: float = 0.6  # 1: the sides fall in a line from chest to hem, 0: they follow the waist
    grip: float = 0.96  # how much the hem pulls in
    folds: float = 0.012
    triangles: int = 2500
