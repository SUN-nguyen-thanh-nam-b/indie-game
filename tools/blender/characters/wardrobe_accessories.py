"""Scarves, hats and gloves."""
import math

import bmesh
from mathutils import Matrix, Vector, noise

import garment_drape
import garment_mesh as gm
import garment_patches
from limb_frames import LimbFrames, lay_box
from outfit_materials import tile

UP = Vector((0, 0, 1))
HAND = ("hand", "thumb", "index", "middle", "ring", "pinky", "lowerarm")
SLEEVED, RIBBED = 0.070, 0.018  # how far a glove goes up the arm, and where on the hand its rib begins


def new_edit(person):
    """An empty mesh whose weights line up with the person's vertex groups."""
    edit = bmesh.new()
    edit.verts.layers.deform.verify()
    return edit, {g.name: g.index for g in person.basemesh.vertex_groups}


def sweep(edit, path, sides, tile_size, weigh, around=8):
    """A closed strap: path of (centre, out, half width, half thickness); sides are the unit width directions."""
    deform, layer = edit.verts.layers.deform.verify(), edit.loops.layers.uv.active or edit.loops.layers.uv.new("UVMap")
    rows, run = [], 0.0
    for i, ((centre, out, half, thick), side) in enumerate(zip(path, sides)):
        run += (centre - path[i - 1][0]).length if i else 0
        row = []
        for j in range(around):
            a = 2 * math.pi * j / around
            vertex = edit.verts.new(centre + side * half * math.cos(a) + out * thick * math.sin(a))
            for group, weight in weigh(vertex.co).items():
                vertex[deform][group] = weight
            row.append(vertex)
        rows.append((row, run, half))
    faces = []
    for (upper, high, half), (lower, low, _) in zip(rows, rows[1:]):
        girth = max(1, round(4 * half / tile_size * 2) / 2)
        for j in range(around):
            face = edit.faces.new((upper[j], upper[(j + 1) % around], lower[(j + 1) % around], lower[j]))
            for loop, (u, v) in zip(face.loops, ((j, high), (j + 1, high), (j + 1, low), (j, low))):
                loop[layer].uv = (u / around * girth, -v / tile_size)
            faces.append(face)
    faces += [edit.faces.new(rows[0][0][::-1]), edit.faces.new(rows[-1][0])]
    bmesh.ops.recalc_face_normals(edit, faces=faces)
    return faces


ROUND = {"f": (1.0, 1.04), "m": (1.19, 1.12)}  # how wide and how deep the wrap is: men have wider collars
CLOSER, BELOW = 0.013, {"f": 1, "m": 4}  # how much nearer to the chest than the thickest top the hanging end lies, and from which row on


def scarf(person, wool, fringe=None, lift=0, tuck=0):
    """Two turns round the neck and one hanging end that clears the thickest top.
    lift raises the turns above a collar; tuck draws both ends of the wrap, and the upper end of the hanging one, in under the wool."""
    edit, groups = new_edit(person)
    size, neck, (wide, deep) = tile(wool), person.joint("neck_01"), ROUND[person.build]
    middle = Vector((0, neck.y - 0.010, neck.z + 0.022 + lift))
    chest = {groups["spine_03"]: 1.0}
    path, sides = [], []
    for i in range(49):
        k = i / 48
        a = math.pi + k * 4 * math.pi
        ending = max(0, 1 - min(k, 1 - k) * 8)
        reach = 0.094 + 0.010 * math.sin(a * 0.5 + 0.6) - tuck * ending
        out = Vector((math.sin(a), -math.cos(a), 0))
        centre = middle + Vector((out.x * reach * wide, out.y * reach * deep, (k - 0.5) * 0.05 * (1 - ending * bool(tuck)) + 0.008 * math.sin(a + 1) + 0.012 * out.y))
        lean = (out * 0.35 + UP).normalized()
        path.append((centre, lean.cross(out.cross(UP)).normalized(), (0.033 + 0.004 * math.sin(3 * a)) * (1 - 0.5 * ending * bool(tuck)), 0.017))
        sides.append(lean)
    sweep(edit, path, sides, size, lambda co: chest)

    padded = gm.cut(person, "helper-tights", ("spine", "clavicle", "pelvis", "neck"), [], lambda co: 0.052, smooth=6)
    garment_drape.flatten_front(padded, person)
    tree, padded_deform = garment_patches.surface(padded), padded.verts.layers.deform.active
    def weigh(co):
        return dict(min(padded.faces[tree.find_nearest(co)[2]].verts, key=lambda v: (v.co - co).length)[padded_deform].items())
    path, sides = [], []
    for i in range(17):
        x, z = 0.040 + 0.006 * math.sin(i * 0.6), middle.z - lift - 0.015 - i * 0.021
        hit = tree.ray_cast(Vector((x, -1, z)), Vector((0, 1, 0)))[0]
        front = min(hit.y if hit else 0, middle.y - 0.085)
        if tuck and i < 4:
            front += (middle.y - 0.080 - front) * (1 - i / 4)
        front += CLOSER * gm.ramp(i, BELOW[person.build], BELOW[person.build] + 4) * (1 - gm.ramp(i, 9, 14))  # pockets further down
        path.append((Vector((x, front - 0.010, z)), Vector((0, -1, 0)), 0.044, 0.009))
        sides.append(Vector((1, 0.05 * math.sin(i * 0.5), 0)).normalized())
    sweep(edit, path, sides, size, weigh)
    end = path[-1][0]
    for j in range(9):
        x = -0.038 + j * 0.0095
        strand = [(end + Vector((x + 0.002 * math.sin(j * 2 + k), 0, -0.018 * k)), Vector((0, -1, 0)), 0.0032, 0.0032) for k in range(4)]
        for face in sweep(edit, strand, [Vector((1, 0, 0))] * 4, size, weigh, around=4):
            face.material_index = 1 if fringe else 0
    padded.free()
    return edit, [wool, fringe] if fringe else [wool]


class Skull:
    """The build's head as an ellipsoid; hats and the hair under them share it."""

    def __init__(self, person):
        head = person.joint("head").z
        body = person.basemesh.vertex_groups["body"].index
        points = [v.co for v in person.basemesh.data.vertices if v.co.z > head + 0.075 and any(g.group == body for g in v.groups)]
        self.top = max(p.z for p in points)
        self.back, self.front = max(p.y for p in points), min(p.y for p in points)
        self.y = (self.back + self.front) / 2
        self.half_width = max(abs(p.x) for p in points)
        self.half_depth = (self.back - self.front) / 2
        self.brow = self.top - 0.072

    def cap(self, angle, k, grow):
        """k 0 at the brow line, 1 at the crown. The rim dips towards the nape."""
        rise = k * math.pi / 2
        shrink = math.cos(rise) ** 0.6 if k < 1 else 0
        dip = 0.050 * (1 - math.cos(angle)) / 2 * (1 - k)
        return Vector((
            (self.half_width + grow) * shrink * math.sin(angle),
            self.y + 0.012 * k - (self.half_depth + grow) * shrink * math.cos(angle),
            self.brow - dip + (self.top + grow + 0.012 - self.brow) * math.sin(rise)))

    def at(self, angle, height, grow):
        """A point over the skin at this height above (or below) the brow line."""
        if height <= 0:
            return self.cap(angle, 0, grow) + UP * (height + 0.050 * (1 - math.cos(angle)) / 2)
        return self.cap(angle, math.asin(min(1.0, height / (self.top - self.brow))) * 2 / math.pi, grow)


POM_BAND = [(0.10, 0.004), (0.0, 0.007), (0.0, 0.016), (0.14, 0.019), (0.38, 0.018), (0.45, 0.013), (0.42, 0.008)]
POM_CROWN = [(0.45 + 0.55 * i / 8, 0.009 + 0.007 * math.sin(math.pi * i / 8)) for i in range(1, 9)]
# turned up twice, over a slack crown without a pom
FOLDED_BAND = [(0.10, 0.004), (0.0, 0.007), (0.0, 0.015), (0.10, 0.019), (0.22, 0.019), (0.25, 0.015), (0.23, 0.016), (0.36, 0.021), (0.47, 0.020), (0.51, 0.015), (0.48, 0.009)]
SLACK_CROWN = [(0.58, 0.011), (0.66, 0.013), (0.74, 0.015), (0.82, 0.014), (0.90, 0.013), (0.96, 0.010), (1.0, 0.007)]
FULLER = 0.010  # so much more room at the back of the crown: some heads are longer than the build's own


def beanie(person, wool, pom=None, around=36, band=POM_BAND, crown=POM_CROWN):
    edit, groups = new_edit(person)
    deform, layer = edit.verts.layers.deform.verify(), edit.loops.layers.uv.new("UVMap")
    skull, size = Skull(person), tile(wool)
    turns = round(2 * math.pi * skull.half_width / size)
    rows, run = [], 0.0
    for index, (k, grow) in enumerate(band + crown):
        points = [skull.cap(a, k, grow + FULLER * math.sin(math.pi * k) * (1 - math.cos(a)) / 2) for a in (2 * math.pi * j / around for j in range(around))]
        run += (points[0] - rows[-1][0][0].co).length if rows else 0
        rows.append(([edit.verts.new(p) for p in points], run))
    for (upper, high), (lower, low) in zip(rows, rows[1:]):
        for j in range(around):
            face = edit.faces.new((upper[j], upper[(j + 1) % around], lower[(j + 1) % around], lower[j]))
            for loop, (u, v) in zip(face.loops, ((j, high), (j + 1, high), (j + 1, low), (j, low))):
                loop[layer].uv = (u / around * turns, v / size)
    bmesh.ops.remove_doubles(edit, verts=rows[-1][0], dist=0.001)
    materials = [wool] + [pom] * bool(pom)
    if pom:
        centre = skull.cap(0, 1, 0.013) + UP * 0.024
        ball = bmesh.ops.create_icosphere(edit, subdivisions=3, radius=0.031, matrix=Matrix.Translation(centre))["verts"]
        for vertex in ball:
            vertex.co += (vertex.co - centre).normalized() * 0.006 * noise.noise(vertex.co * 130)
        faces = list({f for v in ball for f in v.link_faces})
        for face in faces:
            face.material_index = 1
        lay_box(edit, faces, lambda index: tile(pom))
    bmesh.ops.recalc_face_normals(edit, faces=edit.faces[:])
    for vertex in edit.verts:
        vertex[deform][groups["head"]] = 1.0
    return edit, materials


def gloves(person, wool, rib):
    """Up into the sleeve; the rib begins in a straight line round the wrist."""
    edit = gm.cut(person, "body", HAND, [], lambda co: 0.0035, smooth=1)
    edit = gm.lighten(edit, 2400)
    ribbed = {}
    for side, sign in (("l", 1), ("r", -1)):
        hand, elbow = person.joint(f"hand_{side}"), person.joint(f"lowerarm_{side}")
        outward = (hand - elbow).normalized()
        own = lambda: [f for f in edit.faces if f.calc_center_median().x * sign > 0]
        gm.cut_off(edit, hand - outward * SLEEVED, outward, own())
        gm.clip(edit, hand + outward * RIBBED, outward, faces=own())
        ribbed[sign] = lambda co, hand=hand, outward=outward: (co - hand).dot(outward) < RIBBED
    for face in edit.faces:
        centre = face.calc_center_median()
        face.material_index = int(ribbed[1 if centre.x > 0 else -1](centre))
    materials = [wool, rib]
    lay_box(edit, edit.faces[:], lambda index: tile(materials[index]))
    return edit, materials


ACCESSORIES = {
    "scarf_red": lambda p: scarf(p, "chr_chunky_red", tuck=0.028),
    "scarf_teal": lambda p: scarf(p, "chr_chunky_teal", "chr_chunky_cream", lift=0.003, tuck=0.028),
    "hat_plain_beanie": lambda p: beanie(p, "chr_chunky_wearer", band=FOLDED_BAND, crown=SLACK_CROWN),
    "hat_pom_beanie": lambda p: beanie(p, "chr_chunky_wearer", "chr_fleece_cream"),
    "gloves_wool": lambda p: gloves(p, "chr_knit_grey", "chr_rib_charcoal"),
}
