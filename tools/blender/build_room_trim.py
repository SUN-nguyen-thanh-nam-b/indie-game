"""Victorian room trim, one FBX each, built in Unity space (unity_space.py).

blender -b --factory-startup -P tools/blender/build_room_trim.py -- Assets/Game/Art/Models/RoomParts

Strips (wainscot_panel, picture_rail, crown_molding) are 1 m modules along X with their back on z = 0;
Unity stretches them along a wall face. Ceiling parts hang from y = 0 (the ceiling). arch_frame sits on the
floor centre of a 1.2 x 2.2 m opening in a 0.15 m wall and keeps clear of the opening. Windows are
1.0 x 1.8 m, back on z = 0, at most 0.12 m deep.
"""
import math
import os
import sys

import bmesh
import bpy

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import blender_common as bc  # noqa: E402
import unity_space as us  # noqa: E402

WOOD = "wood_dark"
PLASTER = "wall_plaster"
METAL = "metal_old"
GLOW = "window_glow"
CURTAIN = ("curtain_red", (0.22, 0.04, 0.05))
LANTERN_GLASS = ("lantern_glass", (0.9, 0.68, 0.38))
OPENING_HALF = 0.6
OPENING_HEIGHT = 2.2
WALL_FACE = 0.075 + 0.02


def ring_arch(name, r_in, r_out, depth, center, spec, segments=16):
    """Half ring standing on the X axis through `center`, `depth` thick along Unity Z."""
    cx, cy, cz = center
    bm = bmesh.new()
    rings = {}
    for key, radius in (("in", r_in), ("out", r_out)):
        for side, z in (("f", depth / 2), ("b", -depth / 2)):
            rings[key + side] = [bm.verts.new(us.point(cx + radius * math.cos(math.pi * i / segments),
                                                        cy + radius * math.sin(math.pi * i / segments), cz + z))
                                 for i in range(segments + 1)]
    for i in range(segments):
        for a, b in (("outf", "inf"), ("inb", "outb"), ("outb", "outf"), ("inf", "inb")):
            bm.faces.new((rings[a][i], rings[a][i + 1], rings[b][i + 1], rings[b][i]))
    for i in (0, segments):
        bm.faces.new((rings["outf"][i], rings["inf"][i], rings["inb"][i], rings["outb"][i]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    bc.metric_uv(mesh)
    mesh.materials.append(bc.material(spec))
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def wainscot_panel():
    return [
        us.box("Board", (1.0, 1.1, 0.02), (0.0, 0.55, 0.01), WOOD, bevel=0.0),
        us.box("Base", (1.0, 0.18, 0.025), (0.0, 0.09, 0.0125), WOOD, bevel=0.003),
        us.box("Cap", (1.0, 0.05, 0.03), (0.0, 1.075, 0.015), WOOD, bevel=0.005),
        us.box("Panel", (0.78, 0.7, 0.01), (0.0, 0.6, 0.025), WOOD, bevel=0.004),
    ]


def picture_rail():
    return [us.box("Rail", (1.0, 0.035, 0.02), (0.0, 0.0, 0.01), WOOD, bevel=0.004)]


def crown_molding():
    return [
        us.box("Back", (1.0, 0.14, 0.02), (0.0, -0.07, 0.01), PLASTER, bevel=0.0),
        us.box("Middle", (1.0, 0.08, 0.05), (0.0, -0.04, 0.025), PLASTER, bevel=0.004),
        us.box("Top", (1.0, 0.035, 0.08), (0.0, -0.0175, 0.04), PLASTER, bevel=0.004),
    ]


def arch_frame():
    parts = []
    for side in (-1, 1):
        z = side * (WALL_FACE + 0.0225)
        for x in (-1, 1):
            parts.append(us.box("Jamb", (0.12, OPENING_HEIGHT + 0.12, 0.045), (x * (OPENING_HALF + 0.06), 1.16, z), WOOD))
        parts.append(us.box("Head", (1.44, 0.1, 0.045), (0.0, OPENING_HEIGHT + 0.05, z), WOOD))
        parts.append(ring_arch("Arch", 0.62, 0.74, 0.045, (0.0, OPENING_HEIGHT + 0.1, z), WOOD))
        parts.append(us.box("Key", (0.16, 0.2, 0.055), (0.0, OPENING_HEIGHT + 0.78, z), WOOD))
    return parts


def coffer_grid():
    parts = [us.box("Panel", (1.85, 0.02, 1.85), (0.0, -0.01, 0.0), WOOD, bevel=0.0)]
    for side in (-1, 1):
        parts.append(us.box("BeamX", (2.0, 0.18, 0.075), (0.0, -0.09, side * 0.9625), WOOD))
        parts.append(us.box("BeamZ", (0.075, 0.18, 1.85), (side * 0.9625, -0.09, 0.0), WOOD))
    return parts


def ceiling_rosette():
    return [
        us.cone("Disc", 0.32, 0.3, 0.035, (0.0, -0.0175, 0.0), PLASTER),
        us.cone("Ring", 0.2, 0.16, 0.03, (0.0, -0.05, 0.0), PLASTER),
        us.ball("Boss", 0.06, (0.0, -0.07, 0.0), PLASTER),
    ]


def pendant_lantern():
    parts = [
        us.rod("Rod", 0.012, 0.45, (0.0, -0.225, 0.0), METAL),
        us.cone("Hood", 0.17, 0.04, 0.08, (0.0, -0.47, 0.0), METAL),
        us.box("Top", (0.26, 0.02, 0.26), (0.0, -0.52, 0.0), METAL),
        us.box("Bottom", (0.26, 0.02, 0.26), (0.0, -0.86, 0.0), METAL),
    ]
    for x in (-1, 1):
        for z in (-1, 1):
            parts.append(us.box("Post", (0.02, 0.32, 0.02), (x * 0.115, -0.69, z * 0.115), METAL, bevel=0.0))
        parts.append(us.box("PaneX", (0.005, 0.3, 0.2), (x * 0.11, -0.69, 0.0), LANTERN_GLASS, bevel=0.0))
        parts.append(us.box("PaneZ", (0.2, 0.3, 0.005), (0.0, -0.69, x * 0.11), LANTERN_GLASS, bevel=0.0))
    return parts


def window_frame():
    parts = [
        us.box("Glass", (0.84, 1.64, 0.01), (0.0, 0.9, 0.02), GLOW, bevel=0.0),
        us.box("Sill", (1.1, 0.04, 0.11), (0.0, 0.02, 0.055), WOOD),
        us.box("MuntinV", (0.03, 1.64, 0.03), (0.0, 0.9, 0.035), WOOD),
    ]
    for x in (-1, 1):
        parts.append(us.box("Side", (0.08, 1.8, 0.08), (x * 0.46, 0.9, 0.04), WOOD))
    for y in (0.04, 1.76):
        parts.append(us.box("Rail", (1.0, 0.08, 0.08), (0.0, y, 0.04), WOOD))
    for y in (0.62, 1.18):
        parts.append(us.box("MuntinH", (0.84, 0.03, 0.03), (0.0, y, 0.035), WOOD))
    return parts


def fake_window():
    parts = window_frame()
    parts.append(us.box("CurtainRod", (1.3, 0.03, 0.03), (0.0, 1.9, 0.1), METAL))
    for x in (-1, 1):
        parts.append(us.box("Curtain", (0.3, 1.86, 0.04), (x * 0.47, 0.95, 0.1), CURTAIN, bevel=0.01))
    return parts


def boarded_window():
    parts = window_frame()
    for i, (y, tilt) in enumerate(((0.3, 0.06), (0.75, -0.04), (1.2, 0.08), (1.6, -0.05))):
        parts.append(bc.box(f"Board{i}", (1.1, 0.025, 0.14), us.point(0.0, y, 0.1025), WOOD, rotation=(0.0, tilt, 0.0)))
    return parts


MODELS = {
    "wainscot_panel": wainscot_panel, "picture_rail": picture_rail, "crown_molding": crown_molding,
    "arch_frame": arch_frame, "coffer_grid": coffer_grid, "ceiling_rosette": ceiling_rosette,
    "pendant_lantern": pendant_lantern, "fake_window": fake_window, "boarded_window": boarded_window,
}

if __name__ == "__main__":
    folder = bc.output_path()
    for name, build in MODELS.items():
        bc.reset_scene()
        bc.join(name, build())
        bc.export_fbx(os.path.join(folder, f"{name}.fbx"))
