"""Draped fabric: tablecloths, a console runner and throws that lie on a host prop, and dust sheets that hide one.

Each piece is simulated on the host's own model (see cloth_drape). A cover prints `COVER <name> <host> x y z`: where
its settled model sits relative to the host's pivot, copied into PropCovers.cs. A dust sheet replaces its host, so the
host is thrown away after the drape and only the sheet is exported.
"""
import math
import random

import bmesh
import bpy
from mathutils import Vector

import blender_common as bc
import cloth_drape as cd
import unity_space as us

COVER_TRIANGLES = 5800
SHEET_TRIANGLES = 9500
SHEET_QUADS = 2300


def _bounds(objects):
    bpy.context.view_layer.update()
    corners = [o.matrix_world @ v.co for o in objects for v in o.data.vertices]
    unity = [(-c.x, c.z, -c.y) for c in corners]
    return [min(c[i] for c in unity) for i in range(3)], [max(c[i] for c in unity) for i in range(3)]


def _cover(name, host, spec, size_xz, center_xz=(0.0, 0.0), above=0.03, **drape):
    hosts = cd.import_host(host)
    top = _bounds(hosts)[1][1]
    sheet = cd.drape(name, size_xz, top + above, hosts, spec, center_xz=center_xz, max_triangles=COVER_TRIANGLES, **drape)
    cd.remove(hosts)
    low, high = _bounds([sheet])
    print(f"COVER {name} {host} {(low[0] + high[0]) / 2:.3f} {low[1]:.3f} {(low[2] + high[2]) / 2:.3f} size {high[0] - low[0]:.3f} {high[1] - low[1]:.3f} {high[2] - low[2]:.3f} top {high[1] - top:.4f} tris {cd.triangles(sheet)}")
    return us.settle([sheet])


def _floor():
    return cd.proxy("Floor", (8.0, 0.02, 8.0), (0.0, -0.01, 0.0))


def _sheet(name, host, size_xz, center_xz=(0.0, 0.0), holes=3, seed=0, frames=70, keep_host=False, quads=SHEET_QUADS,
           host_triangles=None):
    """A dust sheet over `host`. With keep_host the host stays under the sheet (its legs show below a short sheet),
    cut down to `host_triangles` when given since little of it shows."""
    hosts = cd.import_host(host)
    floor = _floor()
    top = _bounds(hosts)[1][1]
    cells = round(math.sqrt(quads * size_xz[0] / size_xz[1]))
    sheet = cd.drape(name, size_xz, top + 0.04, hosts + [floor], "linen", cells=cells, frames=frames, holes=holes, seed=seed,
                     center_xz=center_xz, max_triangles=SHEET_TRIANGLES)
    cd.remove([floor] if keep_host else hosts + [floor])
    for host_mesh in hosts if keep_host and host_triangles else []:
        cd.decimate(host_mesh, host_triangles)
    print(f"SHEET {name} {host} cells {cells} tris {cd.triangles(sheet)}")
    return us.settle([sheet] + (hosts if keep_host else []))


def tablecloth_square():
    return _cover("Cloth", "side_table", "fabric_floral", (0.86, 0.86), seed=1)


def tablecloth_round():
    return _cover("Cloth", "side_table_b", "linen", (0.8, 0.8), seed=2)


def tablecloth_small():
    return _cover("Cloth", "side_table_tall_01", "fabric_floral", (0.66, 0.66), cells=56, seed=3)


def table_runner():
    return _cover("Runner", "classicconsole_01", "linen", (1.9, 0.36), cells=96, seed=4)


def throw_armchair():
    return _cover("Throw", "armchair_01", "wool_herringbone", (0.6, 1.0), center_xz=(0.07, -0.2), above=0.05,
                  stiffness=1.6, frames=60, seed=5)


def throw_rockingchair():
    return _cover("Throw", "rockingchair_01", "wool_herringbone", (0.55, 0.95), center_xz=(-0.05, -0.2), above=0.05,
                  stiffness=1.6, frames=60, seed=6)


def _hit(origin, direction):
    """First surface along a Unity-space ray, as a Unity point, or None."""
    depsgraph = bpy.context.evaluated_depsgraph_get()
    hit, location, *_ = bpy.context.scene.ray_cast(depsgraph, Vector(us.point(*origin)), Vector(us.point(*direction)))
    return (-location.x, location.z, -location.y) if hit else None


def _pillow(name, side, puff, spec, lean, yaw, seed):
    """A square cushion standing in the Unity x-y plane: plump in the middle, pinched along the seams."""
    rng = random.Random(seed)
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=2.0)
    bmesh.ops.subdivide_edges(bm, edges=bm.edges[:], cuts=13, use_grid_fill=True)
    for v in bm.verts:
        u, w, t = v.co.x, v.co.z, v.co.y
        swell = math.sqrt(max(0.0, 1 - u * u)) * math.sqrt(max(0.0, 1 - w * w))
        crease = 0.004 * math.sin(u * 7.0 + rng.uniform(0, 6)) * math.sin(w * 5.0) * swell
        v.co.x = u * side / 2 * (1 - 0.12 * (1 - w * w))
        v.co.z = w * side / 2 * (1 - 0.12 * (1 - u * u))
        v.co.y = t * (puff / 2 * swell + 0.004) + crease
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    bc.metric_uv(mesh, 0.5)
    mesh.materials.append(bc.material(spec))
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    obj.rotation_euler = (math.radians(lean), 0.0, math.radians(yaw))
    for polygon in mesh.polygons:
        polygon.use_smooth = True
    obj["soft"] = True
    return obj


def _rest(obj, seat, back_z):
    """Shift a cushion so it sits on the seat and leans on the backrest."""
    low, _ = _bounds([obj])
    obj.location.z += seat - 0.015 - low[1]
    obj.location.y -= back_z - 0.01 - low[2]


def pillows_sofa():
    hosts = cd.import_host("sofa_01")
    pillows = []
    for x, spec, yaw, seed in ((-0.46, "fabric_velvet", 8.0, 1), (0.44, "fabric_floral", -12.0, 2)):
        seat = _hit((x, 2.0, 0.05), (0.0, -1.0, 0.0))[1]
        back = _hit((x, seat + 0.2, 2.0), (0.0, 0.0, -1.0))[2]
        pillow = _pillow("Pillow", 0.42, 0.19, spec, 18.0, yaw, seed)
        pillow.location = us.point(x, seat + 0.25, back + 0.15)
        _rest(pillow, seat, back)
        pillows.append(pillow)
    cd.remove(hosts)
    low, high = _bounds(pillows)
    print(f"COVER Pillows sofa_01 {(low[0] + high[0]) / 2:.3f} {low[1]:.3f} {(low[2] + high[2]) / 2:.3f}")
    return us.settle(pillows)


def sheeted_sofa():
    return _sheet("Sheet", "sofa_01", (2.6, 1.9), center_xz=(0.0, -0.15), holes=3, seed=7)


def sheeted_armchair():
    return _sheet("Sheet", "armchair_01", (2.0, 2.1), center_xz=(0.0, -0.05), holes=2, seed=8)


def sheeted_chair():
    return _sheet("Sheet", "chair_b", (1.3, 1.3), center_xz=(0.0, -0.02), holes=1, seed=12, quads=1400)


def sheeted_piano():
    return _sheet("Sheet", "upright_piano", (2.6, 1.8), holes=4, seed=9, frames=80, keep_host=True, quads=1900, host_triangles=1200)


def sheeted_mirror():
    mirror = cd.import_host("ornate_mirror_01")
    low, high = _bounds(mirror)
    wall = cd.proxy("Wall", (2.0, 2.0, 0.04), (0.0, high[1] / 2, low[2] - 0.02))
    top = high[1] + 0.03
    sheet = cd.hang("Sheet", (0.82, 0.95), top, high[2] + 0.035, mirror + [wall], "linen", cells=40, frames=70,
                    pleat=(0.03, 0.17), holes=2, seed=10, pinned=lambda x, y, z: y > top - 0.012, air=4.0,
                    max_triangles=SHEET_TRIANGLES)
    cd.remove(mirror + [wall])
    return us.settle([sheet])


MODELS = {
    "tablecloth_square": tablecloth_square, "tablecloth_round": tablecloth_round,
    "tablecloth_small": tablecloth_small, "table_runner": table_runner,
    "pillows_sofa": pillows_sofa, "throw_armchair": throw_armchair, "throw_rockingchair": throw_rockingchair,
    "sheeted_sofa": sheeted_sofa, "sheeted_armchair": sheeted_armchair, "sheeted_piano": sheeted_piano,
    "sheeted_mirror": sheeted_mirror, "sheeted_chair": sheeted_chair,
}
