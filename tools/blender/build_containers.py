"""Container models, two FBX per ContainerKind: <kind>_body.fbx (floor centre on the origin) and <kind>_lid.fbx (hinge on the origin).

blender -b --factory-startup -P tools/blender/build_containers.py -- Assets/Game/Art/Models/Containers

Sizes, hinges and content trays match RoomContainers.Size and Game.Editor.ContainerBuilder:
drawer front centre / cupboard and wardrobe left front edge at mid height / chest and crate top back edge.
Joinery and hardware come from container_parts.py and stay inside the outer size.
Backs are BACK thick: a container stands against the wall structure, inside the 2 cm plaster facing, so a 2 cm back
would share its inner face with the facing.
"""
import math
import os
import sys

import bpy

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import blender_common as bc  # noqa: E402
import container_parts as cp  # noqa: E402
import unity_space as us  # noqa: E402

T = 0.02
BACK = 0.028
TOP_TRAY_DEPTH = 0.22
SIZES = {
    "drawer": (0.6, 0.2, 0.5), "cupboard": (0.8, 0.7, 0.4), "wardrobe": (1.2, 2.0, 0.6),
    "chest": (0.9, 0.5, 0.5), "crate": (0.6, 0.6, 0.6),
}


def carcass(size, panels):
    """Panelled sides and back, a bottom, and a top with a moulding strip under its front edge; open at the front."""
    x, y, z = size
    parts = [
        us.box("Bottom", (x, T, z), (0.0, T / 2, 0.0), cp.WOOD),
        us.box("Top", (x, T, z), (0.0, y - T / 2, 0.0), cp.WOOD, bevel=0.008),
        us.box("Moulding", (x - 2 * T, 0.02, 0.016), (0.0, y - T - 0.01, z / 2 - 0.008), cp.WOOD, bevel=0.006),
        us.box("Plinth", (x - 2 * T, 0.018, 0.016), (0.0, T + 0.009, z / 2 - 0.008), cp.WOOD, bevel=0.005),
    ]
    inner = y - 2 * T
    for name, sign in (("Left", -1), ("Right", 1)):
        parts += cp.framed_wall(name, (sign * (x / 2 - T / 2), y / 2, 0.0), z, inner, T, "x", sign, panels)
    parts += cp.framed_wall("Back", (0.0, y / 2, -z / 2 + BACK / 2), x - 2 * T, inner, BACK, "z", -1, panels)
    return parts


def open_top(size, walls):
    """Four walls and a bottom, open at the top, with the content tray."""
    x, y, z = size
    parts = [
        us.box("Bottom", (x, T, z), (0.0, T / 2, 0.0), cp.WOOD),
        us.box("Tray", (x - 2 * T, T, z - 2 * T), (0.0, y - TOP_TRAY_DEPTH - T / 2, 0.0), cp.WOOD),
    ]
    for name, sign, thickness in (("Front", 1, T), ("Back", -1, BACK)):
        parts += walls(name, (0.0, y / 2, sign * (z / 2 - thickness / 2)), x, y, thickness, "z", sign)
    for name, sign in (("Left", -1), ("Right", 1)):
        parts += walls(name, (sign * (x / 2 - T / 2), y / 2, 0.0), z - 2 * T, y, T, "x", sign)
    return parts


def drawer():
    x, y, z = SIZES["drawer"]
    body = carcass(SIZES["drawer"], 1)
    front_w, front_h = x * 0.94, y * 0.8
    floor_y, depth = -y / 2 + T / 2, z * 0.68
    lid = cp.framed_wall("Front", (0.0, 0.0, 0.02), front_w, front_h, 0.04, "z", 1, 1)
    lid += cp.escutcheon("Lock", (0.0, 0.0, 0.04))
    for side in (-1, 1):
        lid += cp.bail_pull(f"Pull{side}", (side * front_w * 0.3, 0.0, 0.04))
    lid += [
        us.box("Floor", (x * 0.9, T, depth), (0.0, floor_y, -z * 0.35), cp.WOOD),
        us.box("SideL", (T, 0.12, depth), (-x * 0.45 + T / 2, floor_y + 0.06, -z * 0.35), cp.WOOD),
        us.box("SideR", (T, 0.12, depth), (x * 0.45 - T / 2, floor_y + 0.06, -z * 0.35), cp.WOOD),
        us.box("BackBoard", (x * 0.9, 0.12, T), (0.0, floor_y + 0.06, -z * 0.35 - depth / 2 + T / 2), cp.WOOD),
    ]
    return body, lid


def door_lid(size, panels, hinges):
    """One panelled door hinged on its left edge, drawn with the hinge on the origin."""
    x, y, _ = size
    width, height = x * 0.96, y * 0.94
    edge = x / 2 - width / 2
    door = cp.framed_wall("Door", (x / 2, 0.0, 0.02), width, height, 0.04, "z", 1, panels)
    door += cp.rosette_knob("Knob", (x * 0.88, 0.0, 0.04))
    door += cp.escutcheon("Lock", (x * 0.88, -0.07, 0.04))
    for i in range(hinges):
        door += cp.hinge(f"Hinge{i}", edge, -height / 2 + 0.12 + i * (height - 0.24) / max(hinges - 1, 1), 0.08, 0.04)
    return door


def cupboard():
    return carcass(SIZES["cupboard"], 1), door_lid(SIZES["cupboard"], 2, 2)


def wardrobe():
    x, y, z = SIZES["wardrobe"]
    body = carcass(SIZES["wardrobe"], 2)
    body.append(us.rod("Rail", 0.012, x - 2 * T, (0.0, y - 0.25, 0.0), cp.IRON, axis="x"))
    return body, door_lid(SIZES["wardrobe"], 3, 3)


def chest():
    x, y, z = SIZES["chest"]
    body = open_top(SIZES["chest"], cp.planked_wall)
    for sign in (1, -1):
        face = sign * (z / 2 + 0.003)
        for i, at in enumerate((-x * 0.3, x * 0.3)):
            body.append(us.box(f"Band{sign}{i}", (0.05, y, 0.006), (at, y / 2, face), cp.IRON, bevel=0.001))
            body += cp.studs(f"BandStud{sign}{i}", [(at, y * f, face + sign * 0.003) for f in (0.12, 0.37, 0.62, 0.87)], "z")
        for side in (-1, 1):
            for level in (0.04, y - 0.04):
                body.append(us.box(f"Corner{sign}{side}{level}", (0.06, 0.06, 0.004), (side * (x / 2 - 0.03), level, face), cp.IRON, bevel=0.001))
    body.append(us.box("Lock", (0.08, 0.1, 0.01), (0.0, y - 0.07, z / 2 + 0.005), cp.IRON, bevel=0.002))
    body += cp.escutcheon("Key", (0.0, y - 0.07, z / 2 + 0.01))
    lid = [
        us.box("Board", (x, 0.04, z), (0.0, 0.02, z / 2), cp.WOOD),
        us.arch("Dome", x, z / 2, 0.16, (0.0, 0.04, z / 2), cp.WOOD, segments=24),
        us.box("Trim", (x - 0.01, 0.014, 0.004), (0.0, 0.02, z + 0.002), cp.IRON, bevel=0.001),
    ]
    for i, at in enumerate((-x * 0.3, x * 0.3)):
        lid.append(us.arch(f"Band{i}", 0.05, z / 2 + 0.004, 0.164, (at, 0.04, z / 2), cp.IRON, segments=24))
        arc = [math.pi * k / 8 for k in range(1, 8)]
        lid += cp.studs(f"LidStud{i}", [(at, 0.04 + 0.166 * math.sin(a), z / 2 + (z / 2 + 0.006) * math.cos(a)) for a in arc], "y")
    return body, lid


def crate():
    x, y, z = SIZES["crate"]
    body = open_top(SIZES["crate"], cp.planked_wall)
    for sign in (1, -1):
        for i in range(3):
            level = y / 6 + i * y / 3
            points = [(side * (x / 2 - 0.03), level + dy, sign * z / 2) for side in (-1, 1) for dy in (-0.04, 0.04)]
            body += cp.studs(f"Nail{sign}{i}", points, "z", 0.005)
    lid = [us.box(f"Plank{i}", (x, 0.03, z / 3 - 0.004), (0.0, 0.015, z / 6 + i * z / 3), cp.WOOD, bevel=0.006) for i in range(3)]
    for i, at in enumerate((-x * 0.35, x * 0.35)):
        lid.append(us.box(f"Batten{i}", (0.06, 0.025, z * 0.9), (at, 0.0425, z / 2), cp.WOOD, bevel=0.005))
        lid += cp.studs(f"Nail{i}", [(at, 0.055, z / 6 + k * z / 3) for k in range(3)], "y", 0.005)
    return body, lid


KINDS = {"drawer": drawer, "cupboard": cupboard, "wardrobe": wardrobe, "chest": chest, "crate": crate}

if __name__ == "__main__":
    folder = bc.output_path()
    for kind, build in KINDS.items():
        for index, part in enumerate(("body", "lid")):
            bc.reset_scene()
            parts = build()
            for obj in parts[1 - index]:
                bpy.data.objects.remove(obj, do_unlink=True)
            bc.join(f"{kind}_{part}", parts[index])
            bc.export_fbx(os.path.join(folder, f"{kind}_{part}.fbx"))
