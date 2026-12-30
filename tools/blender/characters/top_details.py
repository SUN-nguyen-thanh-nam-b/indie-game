"""What is sewn onto a top besides its cut: collars, patches on elbows and shoulders, buttons."""
import math

from mathutils import Vector

import garment_mesh as gm
import garment_patches

UP = Vector((0, 0, 1))
SINK_AHEAD, SINK_BEHIND = 0.4, 0.15  # inwards for every metre down: the chest is steeper than the shoulders


def rolled(rise, materials):
    """A collar from steps of gm.roll, each step with its own material."""
    def shape(edit, ring):
        made = gm.roll(edit, ring, rise)
        for index, face in enumerate(made):
            face.material_index = materials[index * len(rise) // len(made)]
    return shape


def stand_collar(height, material, flare=1.04):
    """A stand-up collar, doubled over so its inside shows cloth."""
    half = UP * (height * 0.5)
    return rolled([(0.93, UP * 0.010), (flare, half), (1.03, half), (0.95, UP * 0.004), (0.93, -half), (1.05, -half - UP * 0.020)], [material] * 6)


def lined_collar(height, cloth, lining):
    """High and padded, leaning in to the jaw, with the lining turned out over the edge."""
    third = UP * (height / 3)
    return rolled([(0.95, UP * 0.008), (1.05, third), (1.0, third), (0.98, third), (0.93, UP * 0.007), (0.90, UP * -0.004), (0.94, -third), (0.97, -third), (0.97, -third)],
                  [cloth] * 4 + [lining] * 5)


def settled(cloth, spot, neck):
    """Where a loose edge comes to rest when it sinks down and in towards the neck."""
    inwards = Vector((neck.x - spot.x, neck.y - spot.y, 0)).normalized()
    way = (inwards * (SINK_AHEAD if spot.y < neck.y else SINK_BEHIND) - UP).normalized()
    hit, normal, _, _ = cloth.ray_cast(spot - way * 0.03, way, 0.09)
    return (hit, normal) if hit else cloth.find_nearest(spot)[:2]


def evenly(ways, times=3):
    """Neighbours on a ring move alike, so that its edge stays a smooth line."""
    beside = {v: [n for e in v.link_edges if (n := e.other_vert(v)) in ways] for v in ways}
    for _ in range(times):
        ways = {v: sum((ways[n] for n in beside[v]), way * 2) / (2 + len(beside[v])) for v, way in ways.items()}
    return ways


def flat_collar(material, under, middle, throat, stand=1.0):
    """Laid down over the shoulders, open at the throat, where the knitted neck of what is worn under it shows.
    stand: how high it rises before it falls; low under a scarf."""
    knit = [(0.90, UP * 0.014), (0.98, UP * 0.022), (0.99, UP * 0.014), (0.95, UP * 0.003), (0.94, UP * -0.055)]  # down to the cloth round the neck: over a shorter one the collar shows from below
    laid = [(1.0, UP * 0.012 * stand), (1.02, UP * 0.022 * stand), (1.08, UP * 0.006 * stand), (1.16, UP * -0.006), (1.22, UP * -0.026), (0.97, UP * -0.010), (0.86, UP * 0.004)]

    def shape(edit, ring):
        for face in gm.roll(edit, ring, knit):
            face.material_index = under
        cloth = garment_patches.surface(edit)
        made, rows = [], []
        for step in laid:
            faces = gm.roll(edit, ring, [step])
            ring = [e for f in faces for e in f.edges if e.is_boundary]
            made += faces
            rows.append({v for e in ring for v in e.verts})
        for face in made:
            face.material_index = material
        for vertex in {v for f in made for v in f.verts} - {v for e in ring for v in e.verts}:
            ahead = middle.y - vertex.co.y
            if ahead > 0 and vertex.co.z > throat - 0.09:
                near = 1 - gm.ramp(abs(vertex.co.x), 0.004, 0.050)
                vertex.co.z -= near * 0.022
                vertex.co.y += near * 0.004
        for row, share, height in ((rows[3], 0.4, 0.010), (rows[4], 1, 0.012), (rows[5], 1, -0.008), (rows[6], 1, -0.012)):
            sunk = {}
            for vertex in row:
                spot, normal = settled(cloth, vertex.co, middle)
                sunk[vertex] = (spot + normal * height - vertex.co) * share
            for vertex, way in evenly(sunk).items():
                vertex.co += way
    return shape


def oval(across, tall, count=16):
    """The outline of a patch as (across, along) in metres, between an ellipse and a square."""
    turns = [2 * math.pi * i / count for i in range(count)]
    return [tuple(size * math.copysign(abs(part) ** 0.7, part) for size, part in ((across, math.cos(a)), (tall, math.sin(a)))) for a in turns]


def rounded(across, tall, count):
    """A grid of spots with round corners: (across, along) in metres. The outermost come twice, for an upright rim."""
    shares = [-1 + 2 * i / count for i in range(count + 1)]
    shares = [-1, *shares, 1]
    return [[(across * a * (1 - 0.35 * abs(b) ** 6), tall * b * (1 - 0.25 * abs(a) ** 6)) for a in shares] for b in shares]


def elbow_patches(top, material, across=0.040, tall=0.064, height=0.003):
    """Ovals on the back of the sleeves."""
    for side in "lr":
        elbow, shoulder, wrist = (top.person.joint(f"{bone}_{side}") for bone in ("lowerarm", "upperarm", "hand"))
        along = (wrist - shoulder).normalized()
        out = ((elbow - shoulder).normalized() - (wrist - elbow).normalized())
        out = (out - along * out.dot(along)).normalized()
        beside = along.cross(out)
        _sew(top, elbow, [beside * a + along * b for a, b in oval(across, tall)], -out, height, material)


def shoulder_patches(top, material, height=0.003):
    """Wide panels over the shoulders, from beside the collar down to the sleeve."""
    person = top.person
    for side, out in (("l", 1), ("r", -1)):
        shoulder = person.joint(f"upperarm_{side}")
        middle = shoulder + Vector((-out * 0.050, -0.016, 0))
        way = Vector((out * 0.45, 0, 1)).normalized()
        beside = Vector((way.z * out, 0, -way.x * out))
        _sew(top, middle, [beside * b + Vector((0, a, 0)) for a, b in oval(0.056, 0.060)], -way, height, material)


def _sew(top, middle, outline, way, height, material, reach=0.16):
    near = lambda face: face.material_index == 0 and (face.calc_center_median() - middle).length < reach
    _paint(garment_patches.sew_on(top.edit, [middle + spot for spot in outline], way, height, near), material)


def button(top, x, z, material, half=0.013, front=True):
    ahead = -1 if front else 1
    rays = [[(Vector((x + a, ahead, z + b)), Vector((0, -ahead, 0))) for a, b in line] for line in rounded(half, half, 2)]
    _paint(garment_patches.lay_on(top.edit, garment_patches.surface(top.edit), rays, 0.007, even=1, stiff=1.0), material)


def _paint(faces, material):
    for face in faces:
        face.material_index = material
