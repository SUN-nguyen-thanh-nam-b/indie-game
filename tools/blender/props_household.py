"""Household furniture with colliders: washroom, dressing, nursery, sewing and storage pieces.

Same conventions as props_furniture: Unity space, floor centre on the origin, back against the wall at -Z.
Sizes match PropSizes in the game code (RoomDressingTests checks the exported bounds).
"""
import math

import blender_common as bc
import unity_space as us
from props_clutter import flat
from props_furniture import legs
from props_victorian import GLASS, IRON, LINEN, MARBLE, PORCELAIN, WOOD

CRATE = ("crate_wood", (0.5, 0.38, 0.24))


def washstand():
    return [
        us.box("Cabinet", (0.9, 0.75, 0.5), (0.0, 0.375, 0.0), WOOD),
        us.box("Top", (0.9, 0.03, 0.5), (0.0, 0.765, 0.0), MARBLE),
        us.box("Splash", (0.9, 0.15, 0.03), (0.0, 0.855, -0.235), MARBLE),
        us.cone("Basin", 0.15, 0.2, 0.1, (0.0, 0.83, 0.03), PORCELAIN),
        us.rod("Pitcher", 0.07, 0.17, (0.3, 0.865, 0.05), PORCELAIN, segments=14),
    ]


def vanity():
    parts = legs(0.05, 0.7, 0.5, 0.2) + [
        us.box("Top", (1.1, 0.05, 0.5), (0.0, 0.725, 0.0), WOOD),
        us.box("Apron", (1.0, 0.15, 0.45), (0.0, 0.625, 0.0), WOOD),
        us.box("Mirror", (0.7, 0.7, 0.04), (0.0, 1.15, -0.2), WOOD),
        flat("Glass", (0.62, 0.62, 0.01), (0.0, 1.15, -0.175), GLASS),
    ]
    parts += [us.box(f"Stand{i}", (0.04, 0.75, 0.04), (x, 1.125, -0.2), WOOD) for i, x in enumerate((-0.37, 0.37))]
    return parts


def toilet():
    return [
        us.cone("Bowl", 0.17, 0.2, 0.4, (0.0, 0.2, 0.12), PORCELAIN),
        us.box("Seat", (0.4, 0.03, 0.45), (0.0, 0.415, 0.1), WOOD),
        us.rod("Pipe", 0.02, 0.22, (0.0, 0.51, -0.2), IRON, segments=10),
        us.box("Tank", (0.5, 0.35, 0.2), (0.0, 0.8, -0.225), PORCELAIN),
        us.box("Lid", (0.5, 0.03, 0.2), (0.0, 0.99, -0.225), WOOD),
    ]


def rocking_horse():
    paint = ("horse_paint", (0.82, 0.78, 0.7))
    parts = [flat(f"Rocker{i}", (1.1, 0.06, 0.04), (0.0, 0.03, z), WOOD) for i, z in enumerate((-0.18, 0.18))]
    parts += [us.box(f"Leg{i}", (0.04, 0.4, 0.04), (x, 0.26, z), paint) for i, (x, z) in
              enumerate(((-0.3, -0.15), (0.3, -0.15), (-0.3, 0.15), (0.3, 0.15)))]
    parts += [
        us.box("Body", (0.7, 0.25, 0.22), (0.0, 0.55, 0.0), paint, bevel=0.04),
        us.box("Neck", (0.15, 0.3, 0.12), (0.32, 0.75, 0.0), paint, bevel=0.03),
        us.box("Head", (0.25, 0.12, 0.12), (0.42, 0.84, 0.0), paint, bevel=0.03),
        us.box("Saddle", (0.25, 0.04, 0.24), (-0.05, 0.69, 0.0), ("saddle_red", (0.4, 0.06, 0.05))),
        us.box("Tail", (0.08, 0.2, 0.04), (-0.38, 0.6, 0.0), ("horse_hair", (0.15, 0.1, 0.06))),
    ]
    return parts


def dress_form():
    return [
        us.box("FootX", (0.45, 0.03, 0.05), (0.0, 0.015, 0.0), WOOD),
        us.box("FootZ", (0.05, 0.03, 0.45), (0.0, 0.015, 0.0), WOOD),
        us.rod("Pole", 0.02, 0.8, (0.0, 0.43, 0.0), WOOD),
        us.ball("Torso", 0.2, (0.0, 1.25, 0.0), LINEN, scale=(1.0, 1.6, 0.7)),
        us.rod("Neck", 0.05, 0.05, (0.0, 1.575, 0.0), WOOD),
    ]


def ironing_board():
    angle = math.atan2(0.52, 0.82)
    parts = [us.box("Board", (1.3, 0.03, 0.36), (0.0, 0.835, 0.0), LINEN)]
    parts += [us.box(f"Foot{i}", (0.05, 0.03, 0.4), (x, 0.015, 0.0), IRON) for i, x in enumerate((-0.26, 0.26))]
    for i, (z, turn) in enumerate(((-0.12, angle), (0.12, -angle))):
        parts.append(bc.box(f"Leg{i}", (0.035, 0.035, 0.97), us.point(0.0, 0.41, z), IRON, bevel=0.0, rotation=(0.0, turn, 0.0)))
    return parts


def shelf_unit():
    parts = [flat(f"Post{i}", (0.04, 1.8, 0.04), (x, 0.9, z), IRON) for i, (x, z) in
             enumerate(((-0.48, -0.18), (0.48, -0.18), (-0.48, 0.18), (0.48, 0.18)))]
    parts += [us.box(f"Shelf{i}", (1.0, 0.02, 0.4), (0.0, y, 0.0), WOOD) for i, y in enumerate((0.1, 0.6, 1.1, 1.6))]
    boxes = ((-0.25, 0.11, 0.3, 0.25), (0.2, 0.11, 0.35, 0.2), (-0.1, 0.61, 0.4, 0.3), (0.3, 1.11, 0.25, 0.18))
    parts += [us.box(f"Box{i}", (w, h, 0.3), (x, y + h / 2, 0.0), ("cardboard", (0.45, 0.36, 0.24))) for i, (x, y, w, h) in enumerate(boxes)]
    return parts


def crate_stack():
    crates = (((-0.25, 0.3, 0.0), (0.5, 0.6, 0.7)), ((0.25, 0.3, 0.0), (0.5, 0.6, 0.7)), ((0.05, 0.9, -0.05), (0.6, 0.6, 0.6)))
    parts = []
    for i, ((x, y, z), (w, h, d)) in enumerate(crates):
        parts.append(us.box(f"Crate{i}", (w, h, d), (x, y, z), CRATE))
        parts += [flat(f"Slat{i}{k}", (w - 0.04, 0.06, 0.01), (x, y + dy, z + d / 2 + 0.004), WOOD) for k, dy in enumerate((-0.15, 0.15))]
    return parts


MODELS = {
    "washstand": washstand,
    "vanity": vanity,
    "toilet": toilet,
    "rocking_horse": rocking_horse,
    "dress_form": dress_form,
    "ironing_board": ironing_board,
    "shelf_unit": shelf_unit,
    "crate_stack": crate_stack,
}
