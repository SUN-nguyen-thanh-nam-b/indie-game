"""Which way cloth faces, as seen on somebody with the arms down: a top is cut with the arms held out, and normals taken
from that turn dark in the armpits as soon as it is worn."""
from mathutils import Matrix, Vector

import garment_mesh as gm
import yoke_seams

LAYER = "custom_normal"  # Blender reads a vertex layer of this name as the mesh's own normals
ARM = ("upperarm", "lowerarm", "hand")
DOWN = Vector((0.22, 0, -1))  # the way a left upper arm hangs
UNDER_ARM, PIT, EVENED = 0.08, 0.12, 40  # metres below the shoulder joint, metres round it, how often neighbours are asked


def _holds(person, edit):
    """For every vertex the turn that lowering the arms gives it, and where it ends up."""
    deform = edit.verts.layers.deform.active
    bones = {group.index: group.name for group in person.basemesh.vertex_groups if group.name in person.bones}
    turns = {}
    for side, out in (("l", 1), ("r", -1)):
        shoulder = person.joint(f"upperarm_{side}")
        along = person.joint(f"lowerarm_{side}") - shoulder
        turns[side] = shoulder, along.rotation_difference(Vector((out * DOWN.x, DOWN.y, DOWN.z))).to_matrix()
    for vertex in edit.verts:
        weights = {bones[index]: weight for index, weight in vertex[deform].items() if index in bones}
        whole = sum(weights.values()) or 1
        turn, spot = Matrix.Identity(3), vertex.co.copy()
        for side, (shoulder, lowered) in turns.items():
            share = sum(weight for name, weight in weights.items() if name.startswith(ARM) and name.endswith("_" + side)) / whole
            turn += (lowered - Matrix.Identity(3)) * share
            spot += (lowered @ (vertex.co - shoulder) + shoulder - vertex.co) * share
        yield vertex, turn, spot


def _evened(person, worn):
    """Cloth folded away in an armpit faces every way: there it takes the light the cloth round the fold does."""
    normals = {vertex: vertex.normal.copy() for vertex, _, _ in worn}
    pits = [person.joint(f"upperarm_{side}") + Vector((out * yoke_seams.ARMPIT, 0, -UNDER_ARM)) for side, out in (("l", 1), ("r", -1))]
    near = {vertex: 1 - gm.ramp(min((vertex.co - pit).length for pit in pits), PIT * 0.6, PIT) for vertex in normals}
    near = {vertex: share for vertex, share in near.items() if share > 0 and vertex.link_edges}
    for _ in range(EVENED):
        asked = {vertex: sum((normals[e.other_vert(vertex)] for e in vertex.link_edges), Vector()).normalized() for vertex in near}
        for vertex, share in near.items():
            normals[vertex] = normals[vertex].lerp(asked[vertex], share).normalized()
    return normals


def face_as_worn(person, edit):
    layer = edit.verts.layers.float_vector.get(LAYER) or edit.verts.layers.float_vector.new(LAYER)
    worn = list(_holds(person, edit))
    cut = [vertex.co.copy() for vertex, _, _ in worn]
    for vertex, _, spot in worn:
        vertex.co = spot
    edit.normal_update()
    normals = _evened(person, worn)
    for (vertex, turn, _), co in zip(worn, cut):
        vertex[layer] = (turn.inverted_safe() @ normals[vertex]).normalized()
        vertex.co = co
    edit.normal_update()
    return edit
