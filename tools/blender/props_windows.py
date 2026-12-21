"""Fake windows hung on outer walls: a glowing pane with curtains, or boarded over.

Same conventions as the other prop modules: Unity space, floor centre on the origin, centred in depth
with the back against the wall at -Z. 1.3 x 1.92 m, 0.12 m deep; Unity hangs them 0.9 m up.
"""
import blender_common as bc
import unity_space as us

WOOD = "wood_dark"
METAL = "metal_old"
GLOW = "window_glow"
CURTAIN = ("curtain_red", (0.22, 0.04, 0.05))
BACK = -0.06


def frame():
    parts = [
        us.box("Glass", (0.84, 1.64, 0.01), (0.0, 0.9, BACK + 0.02), GLOW, bevel=0.0),
        us.box("Sill", (1.1, 0.04, 0.11), (0.0, 0.02, BACK + 0.055), WOOD),
        us.box("MuntinV", (0.03, 1.64, 0.03), (0.0, 0.9, BACK + 0.035), WOOD),
    ]
    for x in (-1, 1):
        parts.append(us.box("Side", (0.08, 1.8, 0.08), (x * 0.46, 0.9, BACK + 0.04), WOOD))
    for y in (0.04, 1.76):
        parts.append(us.box("Rail", (1.0, 0.08, 0.08), (0.0, y, BACK + 0.04), WOOD))
    for y in (0.62, 1.18):
        parts.append(us.box("MuntinH", (0.84, 0.03, 0.03), (0.0, y, BACK + 0.035), WOOD))
    return parts


def fake_window():
    parts = frame()
    parts.append(us.box("CurtainRod", (1.3, 0.03, 0.03), (0.0, 1.9, BACK + 0.1), METAL))
    for x in (-1, 1):
        parts.append(us.box("Curtain", (0.3, 1.86, 0.04), (x * 0.47, 0.95, BACK + 0.1), CURTAIN, bevel=0.01))
    return parts


def boarded_window():
    parts = frame()
    for i, (y, tilt) in enumerate(((0.3, 0.06), (0.75, -0.04), (1.2, 0.08), (1.6, -0.05))):
        parts.append(bc.box(f"Board{i}", (1.1, 0.025, 0.14), us.point(0.0, y, BACK + 0.1025), WOOD, rotation=(0.0, tilt, 0.0)))
    return parts


MODELS = {"fake_window": fake_window, "boarded_window": boarded_window}
