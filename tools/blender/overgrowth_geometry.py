"""Geometry for the decay dressing: two-sided ribbons and quads, radial webs, tapered tubes and flat irregular blobs.

Every point is in Unity space (Y up, +Z out of the wall); `us.point` converts for Blender.
"""
import math

import bmesh
import bpy

import blender_common as bc
import unity_space as us


def sheet(name, spec, build):
    """One object whose faces `build(bm)` adds in Unity coordinates."""
    bm = bmesh.new()
    build(bm)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    bc.metric_uv(mesh)
    mesh.materials.append(bc.material(spec))
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def quad(bm, corners, both=True):
    verts = [bm.verts.new(us.point(*c)) for c in corners]
    bm.faces.new(verts)
    if both:
        bm.faces.new([bm.verts.new(us.point(*c)) for c in reversed(corners)])


def strands(bm, pairs, normal, width=0.003):
    """Flat two-sided ribbons from p to q, widened across `normal`."""
    for p, q in pairs:
        d = [b - a for a, b in zip(p, q)]
        u = (d[1] * normal[2] - d[2] * normal[1], d[2] * normal[0] - d[0] * normal[2], d[0] * normal[1] - d[1] * normal[0])
        length = math.sqrt(sum(c * c for c in u)) or 1.0
        u = [c / length * width for c in u]
        quad(bm, [tuple(a + s * b for a, b in zip(base, u)) for base, s in ((p, -1), (q, -1), (q, 1), (p, 1))])


def web(hub, ends, normal, fractions=(0.25, 0.5, 0.75, 0.95), closed=True):
    def build(bm):
        pairs = [(hub, end) for end in ends]
        for f in fractions:
            ring = [tuple(h + (e - h) * f for h, e in zip(hub, end)) for end in ends]
            pairs += [(ring[i], ring[i + 1]) for i in range(len(ring) - (0 if closed else 1)) if i + 1 < len(ring)]
            if closed:
                pairs.append((ring[-1], ring[0]))
        strands(bm, pairs, normal)
    return build


def tube(bm, points, radius, tip=0.3, sides=5):
    rings = []
    for i, p in enumerate(points):
        a, b = points[max(i - 1, 0)], points[min(i + 1, len(points) - 1)]
        t = [y - x for x, y in zip(a, b)]
        n = math.sqrt(sum(c * c for c in t)) or 1.0
        t = [c / n for c in t]
        helper = (0.0, 1.0, 0.0) if abs(t[1]) < 0.9 else (1.0, 0.0, 0.0)
        u = (t[1] * helper[2] - t[2] * helper[1], t[2] * helper[0] - t[0] * helper[2], t[0] * helper[1] - t[1] * helper[0])
        un = math.sqrt(sum(c * c for c in u))
        u = [c / un for c in u]
        v = (t[1] * u[2] - t[2] * u[1], t[2] * u[0] - t[0] * u[2], t[0] * u[1] - t[1] * u[0])
        r = radius * (1.0 - (1.0 - tip) * i / max(len(points) - 1, 1))
        rings.append([bm.verts.new(us.point(*[p[k] + r * (math.cos(a2) * u[k] + math.sin(a2) * v[k]) for k in range(3)]))
                      for a2 in (math.tau * j / sides for j in range(sides))])
    for r0, r1 in zip(rings, rings[1:]):
        for j in range(sides):
            bm.faces.new((r0[j], r0[(j + 1) % sides], r1[(j + 1) % sides], r1[j]))


def blob(bm, center, radius, rng, depth, facing=(0.0, 0.0, 1.0), points=24):
    """Flat irregular disc lifted `depth` along `facing`: (0, 0, 1) on a wall, (0, -1, 0) on a ceiling, (0, 1, 0) on a floor."""
    rx, ry = radius
    phases = [rng.uniform(0, math.tau) for _ in range(3)]

    def place(x, y):
        if facing[1] != 0.0:
            return (x, depth * facing[1], y)
        return (x, y, depth)

    ring = []
    for i in range(points):
        a = math.tau * i / points
        r = 0.85 + 0.16 * math.sin(3 * a + phases[0]) + 0.09 * math.sin(5 * a + phases[1]) + 0.05 * math.sin(9 * a + phases[2])
        ring.append(place(center[0] + math.cos(a) * rx * r, center[1] + math.sin(a) * ry * r))
    verts = [bm.verts.new(us.point(*c)) for c in ring]
    hub = bm.verts.new(us.point(*place(*center)))
    want = us.point(*facing)
    for i in range(points):
        face = bm.faces.new((hub, verts[i], verts[(i + 1) % points]))
        face.normal_update()
        if sum(a * b for a, b in zip(face.normal, want)) < 0:
            face.normal_flip()
