"""Where hair can lie: the skin of a build's head, or the room left under a hat."""
import math
from statistics import median

import bpy
from mathutils import Vector
from mathutils.interpolate import poly_3d_calc

import garment_mesh as gm
import garment_patches
import mpfb_api

HAT_ROOM = 0.003
SHOWS = 0.003  # the least that keeps hair over the skin
MIDDLE = 0.095  # of the skull, metres under the crown


def scalp_of(face, build, skull, hat=False):
    """The scalp of the one who wears the style; the skull is the build's, which the hats are made on."""
    before = set(bpy.data.objects)
    owner = mpfb_api.Person(build, face)
    scalp = Scalp(owner, skull, hat)
    for thing in set(bpy.data.objects) - before:
        bpy.data.objects.remove(thing, do_unlink=True)
    return scalp


class Scalp:
    """Points over the skin, by direction from the middle of the skull."""

    def __init__(self, person, skull, hat=False):
        skin = gm.cut(person, "body", (), [], lambda co: 0, smooth=0)
        self.tree = garment_patches.surface(skin)
        deform, neck = skin.verts.layers.deform.active, person.basemesh.vertex_groups["neck_01"].index
        self.faces = [[(v.co.copy(), v[deform].get(neck, 0)) for v in f.verts] for f in skin.faces]
        skin.free()
        self.skull, self.hat = skull, hat
        self.centre = Vector((0, skull.y, skull.top - MIDDLE))

    def tries(self, direction):
        """Distances to the skin around a direction, nine of them."""
        side = direction.cross(Vector((0, 0, 1))).normalized()
        up = side.cross(direction)
        tries = [self.tree.ray_cast(self.centre, direction + side * i * 0.1 + up * j * 0.1)[3] for i in (-1, 0, 1) for j in (-1, 0, 1)]
        return [t for t in tries if t is not None]

    def radius(self, direction):
        """Distance to the skin; the middle of nine tries, so ears do not count."""
        return median(self.tries(direction))

    def crest(self, direction):
        """How much further out the skin reaches close by, which a flat face laid over it has to clear."""
        tries = self.tries(direction)
        return min(0.003, max(tries) - median(tries))

    def hold(self, spot):
        """Weights for hair close to the skin: at the nape it goes along with the neck, or the skin comes out through it."""
        hit, _, face, _ = self.tree.find_nearest(spot)
        corners = self.faces[face]
        neck = sum(share * weight for share, (_, weight) in zip(poly_3d_calc([co for co, _ in corners], hit), corners))
        return {"head": 1 - neck, "neck_01": neck} if neck > 0.01 else {"head": 1.0}

    def toward(self, angle, drop):
        """The direction of the skin at this angle (degrees, 0 the nose, 90 her left ear), drop metres under the crown."""
        around, low, high = math.radians(angle), -80.0, 89.0
        for _ in range(18):
            rise = math.radians((low + high) / 2)
            direction = Vector((math.sin(around) * math.cos(rise), -math.cos(around) * math.cos(rise), math.sin(rise)))
            if self.centre.z + direction.z * self.radius(direction) < self.skull.top - drop:
                low = (low + high) / 2
            else:
                high = (low + high) / 2
        return direction

    def place(self, direction):
        """(angle, drop) of a direction: the other way round from toward()."""
        return math.degrees(math.atan2(direction.x, -direction.y)), self.skull.top - self.centre.z - direction.z * self.radius(direction)

    def beside(self, angle, drop):
        """The direction of a spot that hangs free next to the head."""
        spot = self.skull.cap(math.radians(angle), 0, 0)
        return Vector((spot.x, spot.y - self.centre.y, MIDDLE - drop)).normalized()

    def at(self, direction, lift, above=None):
        """A spot over the skin; hair falling from the spot above does not follow the cheek inwards."""
        skin = self.radius(direction)
        reach = skin + lift
        if above:
            reach = max(reach, 0.985 * math.hypot(above.x, above.y - self.centre.y) / math.hypot(direction.x, direction.y))
        away = self.tuck(self.centre + direction * reach) - self.centre
        return self.centre + away * max(1.0, (skin + min(lift, SHOWS)) / away.length)

    def tuck(self, spot):
        """Press what is at or above the hat's rim into the hat."""
        if not self.hat:
            return spot
        skull = self.skull
        angle = math.atan2(spot.x, skull.y - spot.y)
        press = gm.ramp(spot.z, self.rim(angle) - 0.022, self.rim(angle) - 0.002)
        height = max(0.0, spot.z - self.rim(angle))
        room = skull.at(angle, max(0.0, height - 0.05 * (1 - math.cos(angle)) / 2), HAT_ROOM)
        reach = math.hypot(room.x, room.y - skull.y) / max(1e-6, math.hypot(spot.x, spot.y - skull.y))
        shrink = 1 + (min(1.0, reach) - 1) * press
        return Vector((spot.x * shrink, skull.y + (spot.y - skull.y) * shrink, spot.z))

    def rim(self, angle):
        """Height of the hat's lower edge."""
        return self.skull.cap(angle, 0, 0).z
