"""How fingers lie: closed round something held, loose, or in a fist.

Everything is worked out on the hand at rest and then carried along by the hand. A held thing is a stick through the fist:
HeldItems.cs places it with the same depth and slant.
"""
import functools
import itertools
import math

from mathutils import Quaternion, Vector

FINGERS = ("index", "middle", "ring", "pinky")
FLESH = 0.0085
TIP = 0.8
BENDS = (range(0, 85, 6), range(6, 103, 6), range(6, 67, 6))
EASY = (40, 50, 30)
TOGETHER = 0.7
# bends per finger, and the thumb tip from the knuckle of the middle finger: towards the fingers, across, out of the palm
LOOSE = ({"index": (19, 27, 13), "middle": (22, 30, 15), "ring": (25, 33, 17), "pinky": (28, 36, 19)}, (0.012, 0.036, 0.020))
OPEN = ({"index": (8, 12, 8), "middle": (10, 14, 8), "ring": (13, 17, 10), "pinky": (16, 20, 12)}, (0.004, 0.05, 0.028))
FIST = ({"index": (68, 88, 50), "middle": (72, 90, 50), "ring": (74, 90, 50), "pinky": (76, 88, 50)}, (0.012, 0.006, 0.05))


def rod(radius):
    return lambda along, out: math.hypot(along, out) - radius


def slab(half_width, half_thickness):
    def distance(along, out):
        a, b = abs(along) - half_width, abs(out) - half_thickness
        return math.hypot(max(a, 0), max(b, 0)) + min(max(a, b), 0)
    return distance


# shape across the stick; slant of the stick from the knuckle line towards the fingers; its middle from the knuckle of the
# middle finger (towards the fingers, out of the palm); the thumb tip from there (along the stick, towards the fingers, out)
TORCH = (rod(0.0165), 20, (0, 0.033), (0.034, -0.016, 0.022))
WALKIE = (slab(0.035, 0.0175), 15, (-0.014, 0.029), (0.03, -0.034, 0.027))


class Hand:
    """One hand at rest: forward to the knuckles, across to the index finger, palm out of the palm."""

    def __init__(self, skeleton, side):
        self.skeleton, self.side = skeleton, side
        head = skeleton.head
        self.wrist, self.knuckle = head[f"hand_{side}"], head[f"middle_01_{side}"]
        self.forward = (self.knuckle - self.wrist).normalized()
        across = head[f"index_01_{side}"] - head[f"pinky_01_{side}"]
        self.across = (across - self.forward * across.dot(self.forward)).normalized()
        self.palm = self.forward.cross(self.across) * (1 if side == "l" else -1)
        self.closer = {finger: self._closer(finger) for finger in FINGERS}

    def _closer(self, finger):
        """At rest the fingers are spread; this swings one towards the direction of the hand."""
        points = [self.skeleton.head[f"{finger}_0{i}_{self.side}"] for i in (1, 3)]
        way = points[1] - points[0]
        way -= self.palm * way.dot(self.palm)
        return Quaternion().slerp(way.rotation_difference(self.forward), TOGETHER)

    def stick(self, slant):
        """The direction of a held stick and what lies across it in the plane of the hand."""
        c, s = math.cos(math.radians(slant)), math.sin(math.radians(slant))
        return self.across * c + self.forward * s, self.forward * c - self.across * s

    def joints(self, finger, turns):
        """The three joints and the tip, with these turns of the bones."""
        names = [f"{finger}_0{i}_{self.side}" for i in (1, 2, 3)]
        rest = [self.skeleton.head[n] for n in names]
        rest.append(rest[2] + (rest[2] - rest[1]) * TIP)
        points = [rest[0]]
        for i in range(3):
            points.append(points[i] + turns[i] @ (rest[i + 1] - rest[i]))
        return points

    def bent(self, finger, degrees):
        """Joint by joint, each one carrying the next."""
        hinge = self.forward.cross(self.palm)
        close = self.closer[finger]
        turns, total = [], 0
        for angle in degrees:
            total += angle
            turns.append(Quaternion(hinge, math.radians(total)) @ close)
        return turns

    def posed(self, shape):
        bends, (ahead, across, out) = shape
        fingers = {finger: self.bent(finger, degrees) for finger, degrees in bends.items()}
        fingers["thumb"] = self._reaching(self.knuckle + self.forward * ahead + self.across * across + self.palm * out)
        return self._named(fingers)

    @functools.lru_cache(maxsize=None)
    def closed(self, grip):
        """The bends that lay every finger on the thing without sinking in, as evenly curled as that allows."""
        distance, slant, middle, thumb_at = grip
        stick, along = self.stick(slant)
        centre = self.knuckle + self.forward * middle[0] + self.palm * middle[1]

        def cost(finger, degrees):
            points = self.joints(finger, self.bent(finger, degrees))
            total = sum(((d - e) / 90) ** 2 for d, e in zip(degrees, EASY)) * 0.08
            for a, b, weight in zip(points, points[1:], (0.3, 1, 4)):
                for t in (0.4, 0.7, 1):
                    spot = a.lerp(b, t) - centre
                    gap = (distance(spot.dot(along), spot.dot(self.palm)) - FLESH) * 100
                    total += gap * gap * (6 if gap < 0 else weight)
            return total

        fingers = {}
        for finger in FINGERS:
            degrees = min(itertools.product(*BENDS), key=lambda bends: cost(finger, bends))
            fingers[finger] = self.bent(finger, degrees)
            print(f"  {self.side} {finger} bends {degrees}")
        fingers["thumb"] = self._reaching(centre + stick * thumb_at[0] + along * thumb_at[1] + self.palm * thumb_at[2])
        return self._named(fingers)

    def _reaching(self, target):
        """The thumb, turned joint by joint so that its tip gets to the target, the root moving least."""
        turns = [Quaternion() for _ in range(3)]
        for _ in range(60):
            for joint, share in ((2, 0.35), (1, 0.35), (0, 0.25)):
                points = self.joints("thumb", turns)
                step = Quaternion().slerp((points[3] - points[joint]).rotation_difference(target - points[joint]), share)
                turns = turns[:joint] + [step @ q for q in turns[joint:]]
        print(f"  {self.side} thumb misses by {(self.joints('thumb', turns)[3] - target).length * 100:.1f} cm")
        return turns

    def _named(self, fingers):
        return {f"{finger}_0{i + 1}_{self.side}": q for finger, turns in fingers.items() for i, q in enumerate(turns)}


def with_hands(motion, left=None, right=None):
    """The same clip with other fingers; left and right come from Hand.posed or Hand.closed."""
    def change(frame):
        for side, fingers in (("l", left), ("r", right)):
            for bone, q in (fingers or {}).items():
                frame.turns[bone] = frame.turns[f"hand_{side}"] @ q
    return motion.each(change)
