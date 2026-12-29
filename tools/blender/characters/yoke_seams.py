"""The seams between the two colours of a jacket: straight round the chest and straight across each sleeve."""
import bmesh
from mathutils import Vector

import garment_creases
import garment_mesh as gm

ARMPIT = 0.035  # outwards from the shoulder joint
SEAM, SUNK = 0.004, 0.003
FOLDED = 1.9  # radians; the groove of a seam itself bends a little less
SLIVER = 0.002  # points closer than this at a seam become one; the thin faces between them have no direction to sink in


def sleeve(person, co):
    """Which sleeve a point belongs to: everything outside the armpit."""
    armpit = person.joint("upperarm_l").x + ARMPIT
    return None if abs(co.x) < armpit else "l" if co.x > 0 else "r"


def split(edit, person, height, yoke):
    """Another material above a line round the chest, and down each sleeve to a line that starts where the chest line meets
    the armpit. The seams are sunk into the cloth."""
    cuts = {None: (Vector((0, 0, height)), Vector((0, 0, 1)))}
    for side, out in (("l", 1), ("r", -1)):
        shoulder, elbow = person.joint(f"upperarm_{side}"), person.joint(f"lowerarm_{side}")
        along = shoulder - elbow
        along.y = 0  # or the line is lower behind the arm than before it, and only one of them meets the chest line
        cuts[side] = Vector((shoulder.x + out * ARMPIT, 0, height)), along.normalized()
    for side, (point, normal) in cuts.items():
        for offset in (SEAM, 0.0, -SEAM):
            near = [f for f in edit.faces if sleeve(person, f.calc_center_median()) == side]
            gm.clip(edit, point + normal * offset, normal, faces=near)
    beside = lambda co: any(abs((co - point).dot(normal)) < 2 * SEAM for point, normal in cuts.values())
    bmesh.ops.remove_doubles(edit, verts=[v for v in edit.verts if beside(v.co)], dist=SLIVER)
    for face in edit.faces:
        centre = face.calc_center_median()
        point, normal = cuts[sleeve(person, centre)]
        if face.material_index == 0 and (centre - point).dot(normal) > 0:
            face.material_index = yoke
    edit.normal_update()
    for vertex in edit.verts:
        point, normal = cuts[sleeve(person, vertex.co)]
        if abs((vertex.co - point).dot(normal)) < 0.0005:
            vertex.co += vertex.normal * -SUNK
    garment_creases.iron(edit, sharpest=FOLDED)
