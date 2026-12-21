"""Joinery and hardware for the container models, in Unity coordinates (see unity_space.py).

A wall is described by its centre, its width along the wall, its height, its thickness and its outward normal
(`normal` "x" or "z", `sign` +1 or -1). Every helper keeps inside the plain board it replaces, so the container's
outer size and hinges do not move.
"""
import unity_space as us

WOOD = "wood_dark"
IRON = "metal_old"
BRASS = "brass"
DARK = ("crack_dark", (0.05, 0.04, 0.04))
FRAME = 0.045
STUD = (8, 5)


def _size(width, height, thickness, normal):
    return (thickness, height, width) if normal == "x" else (width, height, thickness)


def _at(center, normal, sign, along, up, out):
    x, y, z = center
    if normal == "x":
        return (x + sign * out, y + up, z + along)
    return (x + along, y + up, z + sign * out)


def framed_wall(prefix, center, width, height, thickness, normal, sign, panels=1, role=WOOD):
    """Stiles and rails around panels recessed on the outer side only (the inner side stays flat), each with a bevelled raised field."""
    frame = min(FRAME, width / 5, height / (2 * panels + 1))
    panel_height = (height - (panels + 1) * frame) / panels
    parts = []

    def piece(name, width_, height_, thickness_, along, up, out, bevel):
        parts.append(us.box(f"{prefix}{name}", _size(width_, height_, thickness_, normal),
                            _at(center, normal, sign, along, up, out), role, bevel=bevel))

    for side, along in (("L", -width / 2 + frame / 2), ("R", width / 2 - frame / 2)):
        piece(f"Stile{side}", frame, height, thickness, along, 0.0, 0.0, 0.004)
    for i in range(panels + 1):
        piece(f"Rail{i}", width - 2 * frame, frame, thickness, 0.0, -height / 2 + frame / 2 + i * (panel_height + frame), 0.0, 0.003)
    for i in range(panels):
        up = -height / 2 + frame + panel_height / 2 + i * (panel_height + frame)
        piece(f"Panel{i}", width - 2 * frame, panel_height, thickness * 0.4, 0.0, up, -thickness * 0.3, 0.0)
        inset = min(0.02, panel_height / 6)
        piece(f"Field{i}", width - 2 * frame - 2 * inset, panel_height - 2 * inset, thickness * 0.3, 0.0, up, thickness * 0.05, 0.006)
    return parts


def planked_wall(prefix, center, width, height, thickness, normal, sign, planks=3, role=WOOD):
    """Horizontal planks whose bevels meet in grooves."""
    step = height / planks
    return [us.box(f"{prefix}Plank{i}", _size(width, step, thickness, normal),
                   _at(center, normal, sign, 0.0, -height / 2 + step / 2 + i * step, 0.0), role, bevel=0.006)
            for i in range(planks)]


def studs(prefix, points, normal, radius=0.006, role=IRON):
    """Domed nail heads flattened against a face whose outward axis is `normal` ("x", "y" or "z")."""
    flat = {"x": (0.45, 1.0, 1.0), "y": (1.0, 0.45, 1.0), "z": (1.0, 1.0, 0.45)}[normal]
    return [us.ball(f"{prefix}{i}", radius, point, role, scale=flat, segments=STUD) for i, point in enumerate(points)]


def escutcheon(prefix, center):
    """Brass keyhole plate on a front face (+Z)."""
    x, y, z = center
    return [
        us.box(f"{prefix}Plate", (0.03, 0.05, 0.003), (x, y, z + 0.0015), BRASS, bevel=0.001),
        us.rod(f"{prefix}Hole", 0.004, 0.002, (x, y + 0.006, z + 0.0035), DARK, axis="z", segments=10),
        us.box(f"{prefix}Slot", (0.003, 0.012, 0.002), (x, y - 0.002, z + 0.0035), DARK, bevel=0.0),
    ]


def bail_pull(prefix, center):
    """Brass back plate with two posts and a bar handle, standing 0.022 m off a +Z face."""
    x, y, z = center
    parts = [us.box(f"{prefix}Plate", (0.08, 0.026, 0.004), (x, y, z + 0.002), BRASS, bevel=0.0015)]
    for side in (-1, 1):
        parts.append(us.rod(f"{prefix}Post{side}", 0.004, 0.016, (x + side * 0.03, y, z + 0.012), BRASS, axis="z", segments=10))
        parts.append(us.ball(f"{prefix}Boss{side}", 0.006, (x + side * 0.03, y, z + 0.006), BRASS, segments=(10, 6)))
    parts.append(us.rod(f"{prefix}Bar", 0.0035, 0.07, (x, y - 0.004, z + 0.02), BRASS, axis="x", segments=10))
    return parts


def hinge(prefix, edge_x, y, length, face_z):
    """Knuckle and leaf of a door hinge on the door's left edge; nothing reaches left of `edge_x`."""
    return [
        us.rod(f"{prefix}Knuckle", 0.006, length, (edge_x + 0.006, y, face_z + 0.004), IRON, segments=12),
        us.box(f"{prefix}Leaf", (0.035, length * 0.9, 0.003), (edge_x + 0.0275, y, face_z + 0.0015), IRON, bevel=0.001),
    ] + studs(f"{prefix}Screw", [(edge_x + 0.03, y + dy, face_z + 0.003) for dy in (-length * 0.3, length * 0.3)], "z", 0.004)


def rosette_knob(prefix, center, radius=0.018, reach=0.035):
    """A turned knob on a round brass rose, ending `reach` in front of the face."""
    x, y, z = center
    ball = z + reach - radius * 0.6
    neck = ball - z - 0.004
    return [
        us.rod(f"{prefix}Rose", radius * 1.4, 0.004, (x, y, z + 0.002), BRASS, axis="z", segments=20),
        us.rod(f"{prefix}Neck", radius * 0.45, neck, (x, y, z + 0.004 + neck / 2), BRASS, axis="z", segments=12),
        us.ball(f"{prefix}Knob", radius, (x, y, ball), BRASS, scale=(1.0, 1.0, 0.6), segments=(16, 10)),
    ]
