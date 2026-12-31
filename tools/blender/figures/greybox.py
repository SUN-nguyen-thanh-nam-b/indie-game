"""Stand-in figures: grey boxes for the clothes, each held by one bone, to try a shape in the game before it is modelled."""
import bmesh
import bpy
from mathutils import Matrix, Vector

GREY = "greybox"
CROWN = 1.79


def material():
    made = bpy.data.materials.new(GREY)
    made.diffuse_color = (0.25, 0.25, 0.25, 1)
    return made


class Boxes:
    """Gathers boxes of width, depth and height on the bones of one person."""

    def __init__(self, person):
        self.person = person
        self.edit = bmesh.new()
        self.weights = self.edit.verts.layers.deform.verify()

    def upright(self, bone, size, middle):
        self._add(bone, size, Matrix.Translation(middle))

    def along(self, bone, size, start, end):
        """Width and depth from `size`; the height runs from one point to the other."""
        way = end - start
        turn = way.to_track_quat("Z", "Y").to_matrix().to_4x4()
        self._add(bone, (*size, way.length), Matrix.Translation((start + end) / 2) @ turn)

    def _add(self, bone, size, place):
        group = self.person.basemesh.vertex_groups[bone].index
        made = bmesh.ops.create_cube(self.edit, size=1, matrix=place @ Matrix.Diagonal((*size, 1)))
        for vertex in made["verts"]:
            vertex[self.weights][group] = 1


def portrait(person, far=False):
    """A man in a long coat, trousers and shoes, cut off flat above the brow."""
    boxes, joint = Boxes(person), person.joint
    boxes.upright("head", (0.17, 0.21, CROWN - 1.56), Vector((0, -0.04, (CROWN + 1.56) / 2)))
    boxes.upright("spine_03", (0.44, 0.27, 0.36), Vector((0, 0.01, 1.29)))
    boxes.upright("spine_01", (0.38, 0.25, 0.2), Vector((0, 0.01, 1.06)))
    boxes.upright("pelvis", (0.54, 0.34, 0.4), Vector((0, 0, 0.8)))
    for side, out in (("l", 1), ("r", -1)):
        hip, knee, ankle = joint(f"thigh_{side}"), joint(f"calf_{side}"), joint(f"foot_{side}")
        shoulder, elbow, wrist = joint(f"upperarm_{side}"), joint(f"lowerarm_{side}"), joint(f"hand_{side}")
        boxes.along(f"thigh_{side}", (0.17, 0.18), hip, knee)
        boxes.along(f"calf_{side}", (0.13, 0.14), knee, ankle)
        boxes.upright(f"foot_{side}", (0.11, 0.3, 0.1), Vector((ankle.x, ankle.y - 0.08, 0.05)))
        boxes.along(f"upperarm_{side}", (0.13, 0.13), shoulder, elbow)
        boxes.along(f"lowerarm_{side}", (0.11, 0.11), elbow, wrist)
        boxes.along(f"hand_{side}", (0.09, 0.05), wrist, joint(f"middle_02_{side}"))
        if not far:
            boxes.along(f"lowerarm_{side}", (0.14, 0.14), wrist.lerp(elbow, 0.25), wrist)
            boxes.upright("spine_03", (0.09, 0.03, 0.3), Vector((out * 0.07, -0.135, 1.31)))
    if not far:
        boxes.upright("neck_01", (0.2, 0.22, 0.12), Vector((0, -0.02, 1.51)))
        boxes.upright("spine_01", (0.4, 0.27, 0.05), Vector((0, 0.01, 1.0)))
    return boxes.edit
