"""Container models, two FBX per ContainerKind: <kind>_body.fbx (floor centre on the origin) and <kind>_lid.fbx (hinge on the origin).

blender -b --factory-startup -P tools/blender/build_containers.py -- Assets/Game/Art/Models/Containers

Sizes, hinges and content trays match RoomContainers.Size and Game.Editor.ContainerBuilder:
drawer front centre / cupboard and wardrobe left front edge at mid height / chest and crate top back edge.
"""
import os
import sys

import bpy

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import blender_common as bc  # noqa: E402
import unity_space as us  # noqa: E402

T = 0.02
TOP_TRAY_DEPTH = 0.22
WOOD = "wood_dark"
IRON = "metal_old"
SIZES = {
    "drawer": (0.6, 0.2, 0.5), "cupboard": (0.8, 0.7, 0.4), "wardrobe": (1.2, 2.0, 0.6),
    "chest": (0.9, 0.5, 0.5), "crate": (0.6, 0.6, 0.6),
}


def carcass(size, open_top):
    """Five boards: open at the front, or at the top for chests and crates."""
    x, y, z = size
    parts = [
        us.box("Bottom", (x, T, z), (0.0, T / 2, 0.0), WOOD),
        us.box("Left", (T, y, z), (-x / 2 + T / 2, y / 2, 0.0), WOOD),
        us.box("Right", (T, y, z), (x / 2 - T / 2, y / 2, 0.0), WOOD),
        us.box("Back", (x, y, T), (0.0, y / 2, -z / 2 + T / 2), WOOD),
    ]
    if open_top:
        parts.append(us.box("Front", (x, y, T), (0.0, y / 2, z / 2 - T / 2), WOOD))
        parts.append(us.box("Tray", (x - 2 * T, T, z - 2 * T), (0.0, y - TOP_TRAY_DEPTH - T / 2, 0.0), WOOD))
    else:
        parts.append(us.box("Top", (x, T, z), (0.0, y - T / 2, 0.0), WOOD))
    return parts


def drawer():
    x, y, z = SIZES["drawer"]
    body = carcass(SIZES["drawer"], False)
    floor_y, depth = -y / 2 + T / 2, z * 0.68
    lid = [
        us.box("Front", (x * 0.94, y * 0.8, 0.04), (0.0, 0.0, 0.02), WOOD),
        us.rod("Knob", 0.015, 0.03, (0.0, 0.0, 0.055), IRON, axis="z"),
        us.box("Floor", (x * 0.9, T, depth), (0.0, floor_y, -z * 0.35), WOOD),
        us.box("SideL", (T, 0.12, depth), (-x * 0.45 + T / 2, floor_y + 0.06, -z * 0.35), WOOD),
        us.box("SideR", (T, 0.12, depth), (x * 0.45 - T / 2, floor_y + 0.06, -z * 0.35), WOOD),
        us.box("BackBoard", (x * 0.9, 0.12, T), (0.0, floor_y + 0.06, -z * 0.35 - depth / 2 + T / 2), WOOD),
    ]
    return body, lid


def door_lid(size):
    """One door hinged on its left edge, drawn with the hinge on the origin."""
    x, y, _ = size
    width, height = x * 0.96, y * 0.94
    return [
        us.box("Door", (width, height, 0.04), (x / 2, 0.0, 0.02), WOOD),
        us.box("PanelTop", (width * 0.7, height * 0.35, 0.015), (x / 2, height * 0.22, 0.045), WOOD),
        us.box("PanelBottom", (width * 0.7, height * 0.35, 0.015), (x / 2, -height * 0.22, 0.045), WOOD),
        us.rod("Knob", 0.018, 0.035, (x * 0.88, 0.0, 0.06), IRON, axis="z"),
    ]


def cupboard():
    return carcass(SIZES["cupboard"], False), door_lid(SIZES["cupboard"])


def wardrobe():
    x, y, z = SIZES["wardrobe"]
    body = carcass(SIZES["wardrobe"], False)
    body.append(us.rod("Rail", 0.012, x - 2 * T, (0.0, y - 0.25, 0.0), IRON, axis="x"))
    return body, door_lid(SIZES["wardrobe"])


def chest():
    x, y, z = SIZES["chest"]
    body = carcass(SIZES["chest"], True)
    for i, at in enumerate((-x * 0.3, x * 0.3)):
        body.append(us.box(f"BandFront{i}", (0.05, y, 0.006), (at, y / 2, z / 2 + 0.003), IRON, bevel=0.0))
        body.append(us.box(f"BandBack{i}", (0.05, y, 0.006), (at, y / 2, -z / 2 - 0.003), IRON, bevel=0.0))
    body.append(us.box("Lock", (0.08, 0.1, 0.01), (0.0, y - 0.07, z / 2 + 0.005), IRON, bevel=0.002))
    lid = [
        us.box("Board", (x, 0.04, z), (0.0, 0.02, z / 2), WOOD),
        us.arch("Dome", x, z / 2, 0.16, (0.0, 0.04, z / 2), WOOD),
    ]
    for i, at in enumerate((-x * 0.3, x * 0.3)):
        lid.append(us.arch(f"Band{i}", 0.05, z / 2 + 0.004, 0.164, (at, 0.04, z / 2), IRON))
    return body, lid


def crate():
    x, y, z = SIZES["crate"]
    body = carcass(SIZES["crate"], True)
    for i, at in enumerate((y * 0.3, y * 0.7)):
        for name, center, size in (
            ("F", (0.0, at, z / 2 + 0.001), (x, 0.012, 0.004)),
            ("K", (0.0, at, -z / 2 - 0.001), (x, 0.012, 0.004)),
            ("L", (-x / 2 - 0.001, at, 0.0), (0.004, 0.012, z)),
            ("R", (x / 2 + 0.001, at, 0.0), (0.004, 0.012, z)),
        ):
            body.append(us.box(f"Gap{name}{i}", size, center, ("crack_dark", (0.05, 0.04, 0.04)), bevel=0.0))
    lid = [us.box(f"Plank{i}", (x, 0.03, z / 3 - 0.01), (0.0, 0.015, z / 6 + i * z / 3), WOOD) for i in range(3)]
    lid += [us.box(f"Batten{i}", (0.06, 0.025, z * 0.9), (at, 0.04, z / 2), WOOD) for i, at in enumerate((-x * 0.35, x * 0.35))]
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
