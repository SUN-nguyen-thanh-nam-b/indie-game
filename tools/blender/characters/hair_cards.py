"""Hair as sheets of the shared strand map: ribbons and rings with soft, hand-set normals."""
import math

import bmesh
from mathutils import Vector


class Cards:
    def __init__(self, person):
        self.edit = bmesh.new()
        self.deform = self.edit.verts.layers.deform.verify()
        self.layer = self.edit.loops.layers.uv.new("UVMap")
        # Blender reads a vertex layer of this name as the mesh's own normals
        self.normal = self.edit.verts.layers.float_vector.new("custom_normal")
        self.material = 0  # of the sheets made from now on
        self.groups = {g.name: g.index for g in person.basemesh.vertex_groups}

    def sheet(self, rows):
        """Faces between rows of (spot, normal, weights by bone, uv)."""
        made = []
        for row in rows:
            line = []
            for spot, normal, weights, uv in row:
                vertex = self.edit.verts.new(spot)
                vertex[self.normal] = normal.normalized()
                for bone, weight in weights.items():
                    vertex[self.deform][self.groups[bone]] = weight
                line.append((vertex, uv))
            made.append(line)
        for upper, lower in zip(made, made[1:]):
            for j in range(len(upper) - 1):
                corners = [upper[j], upper[j + 1], lower[j + 1], lower[j]]
                face = self.edit.faces.new([vertex for vertex, _ in corners])
                face.material_index = self.material
                face.normal_update()
                if face.normal.dot(sum((vertex[self.normal] for vertex, _ in corners), Vector())) < 0:
                    face.normal_flip()
                    corners.reverse()
                for vertex, uv in corners:
                    next(loop for loop in face.loops if loop.vert is vertex)[self.layer].uv = uv

    def ribbon(self, spots, outs, width, strip, bow=0.002, weigh=lambda t: {"head": 1.0}, flip=False, end=1.0, lean=0.7, across=(-1, 0, 1)):
        """A lock along spots, facing outs; width(t) in metres, bow lifts its middle, lean turns its normals out to the sides."""
        rows, last = [], len(spots) - 1
        left, right = reversed(strip) if flip else strip
        for i, (spot, out) in enumerate(zip(spots, outs)):
            t = i / last
            along = spots[min(i + 1, last)] - spots[max(i - 1, 0)]
            side = along.cross(out).normalized()
            rows.append([(spot + side * j * width(t) / 2 + out * bow * (1 - abs(j)) * min(1.0, 5 * t), out + side * j * lean, weigh(t),
                          (left + (right - left) * (j + 1) / 2, t * end)) for j in across])
        self.sheet(rows)

    def tube(self, spots, outs, reach, strip, sides, high, low, weigh):
        """A closed ring swept along spots; reach(t) is its radius, high and low the strip's part it shows."""
        rows, last = [], len(spots) - 1
        for i, (spot, out) in enumerate(zip(spots, outs)):
            t = i / last
            side = (spots[min(i + 1, last)] - spots[max(i - 1, 0)]).cross(out).normalized()
            row = []
            for j in range(sides + 1):
                a = 2 * math.pi * j / sides
                away = side * math.cos(a) + out * math.sin(a)
                across = 1 - abs(1 - 2 * j / sides)
                row.append((spot + away * reach(t), away, weigh(t), (strip[0] + (strip[1] - strip[0]) * across, high + (low - high) * t)))
            rows.append(row)
        self.sheet(rows)

    def finish(self):
        bmesh.ops.remove_doubles(self.edit, verts=self.edit.verts[:], dist=1e-6)
        return self.edit
