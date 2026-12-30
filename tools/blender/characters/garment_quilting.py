"""Down in rows: the seams of a quilted jacket and the cloth that swells between them."""
import math

import bmesh
from mathutils import Vector, geometry

import garment_creases
import garment_mesh as gm
import yoke_seams

UP = Vector((0, 0, 1))
SLIVER = 0.004  # points closer than this beside a quilting seam become one
GROOVE = 0.014  # from a quilting seam to where the cloth is cut again, so that it swells alike all along
FOLDED = 2.2  # radians: two faces of a quilting seam that lie on each other show as a black speck


def quilt(top, every, puff, sunk):
    """Down in rows: the cloth swells between seams that run round the chest and round each sleeve. Under the arms and
    behind the right hip, where things have to pass or hang, it stays flat. sunk: so little that no seam bends more than what
    is ironed out at the end, or it would stop and start again."""
    person, edit = top.person, top.edit
    chest = person.joint("upperarm_l").z
    lines = {None: [(UP * z, UP) for z in _rows(top.hem + 0.035, chest - 0.02, every)]}
    for side in "lr":
        shoulder, wrist = person.joint(f"upperarm_{side}"), person.joint(f"hand_{side}")
        elbow = person.joint(f"lowerarm_{side}")
        upper, fore = (elbow - shoulder), (wrist - elbow)
        lines[side] = [(shoulder + upper * (d / upper.length), upper.normalized()) for d in _rows(0.055, upper.length - 0.01, every)]
        lines[side] += [(elbow + fore * (d / fore.length), fore.normalized()) for d in _rows(every * 0.75, fore.length - 0.05, every)]
    for side, cuts in lines.items():
        for point, normal in cuts:
            for offset in (-GROOVE, 0.0, GROOVE):
                gm.clip(edit, point + normal * offset, normal, faces=[f for f in edit.faces if f.material_index == 0 and yoke_seams.sleeve(person, f.calc_center_median()) == side])
    beside = lambda co: min((abs((co - point).dot(normal)) for point, normal in lines[yoke_seams.sleeve(person, co)]), default=1)
    _clear_the_grooves(edit, beside)
    bmesh.ops.remove_doubles(edit, verts=[v for v in edit.verts if beside(v.co) < 0.03], dist=SLIVER)
    cloth = {v for v in edit.verts if v.link_faces and all(f.material_index == 0 for f in v.link_faces)}

    def height(vertex):
        if vertex not in cloth:
            return 0
        away = beside(vertex.co)
        round_ = min(1.0, away / (every / 2))
        return _loose(top, vertex) * (puff * math.sin(round_ * math.pi / 2) - sunk * max(0.0, 1 - away / 0.010))
    gm.push(edit, height)
    garment_creases.flatten(edit, FOLDED, lambda co: beside(co) < 2 * SLIVER)
    garment_creases.iron(edit, sharpest=1.5, times=6, cloth={v for v in cloth if v.is_valid})


def _clear_the_grooves(edit, beside):
    """A single point beside a seam or the edge of its groove would pull a dent into it: it joins the nearest one on either."""
    cut = lambda away: away < 1e-4 or abs(away - GROOVE) < 1e-4
    single = lambda v: (away := beside(v.co)) < GROOVE + SLIVER and not cut(away) and all(f.material_index == 0 for f in v.link_faces)

    def turned_over(vertex, goal):
        faces = [f for f in vertex.link_faces if goal not in f.verts]
        return any(f.normal.dot(geometry.normal([goal.co if v is vertex else v.co for v in f.verts])) < 0.85 for f in faces)
    edit.normal_update()
    for vertex in [v for v in edit.verts if single(v)]:
        ends = [n for e in vertex.link_edges if not single(n := e.other_vert(vertex)) and not turned_over(vertex, n)]
        if ends:
            bmesh.ops.weld_verts(edit, targetmap={vertex: min(ends, key=lambda n: (n.co - vertex.co).length)})


def _rows(start, end, every):
    count = max(1, round((end - start) / every))
    return [start + (end - start) * i / count for i in range(count + 1)]


def _loose(top, vertex):
    """0..1: how much down there is here."""
    co, side = vertex.co, yoke_seams.sleeve(top.person, vertex.co)
    if side:
        shoulder, elbow = top.person.joint(f"upperarm_{side}"), top.person.joint(f"lowerarm_{side}")
        below = (shoulder.lerp(elbow, 0.5) - co).dot(Vector((math.copysign(0.6, co.x), 0, 0.8)))
        return 1 - 0.75 * gm.ramp(below, 0.0, 0.05)
    flank = gm.ramp(abs(co.x), 0.12, 0.17)
    behind_hip = gm.ramp(co.y - top.frames.torso.y, 0.0, 0.05) * (1 - gm.ramp(abs(co.z - top.hip - 0.06), 0.10, 0.15)) * gm.ramp(-co.x, 0.0, 0.04)
    zipped = (1 - gm.ramp(abs(co.x), 0.016, 0.040)) if co.y < top.frames.torso.y else 0
    return 1 - 0.75 * max(flank, behind_hip, zipped)
