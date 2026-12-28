"""A clip as numbers: how far every bone is turned away from its rest pose, frame by frame, in body space.

Body space here is the exported one: +Y forward, +Z up, the left hand at -X. Turning a clip around, mirroring it,
mixing two of them or moving a foot are all plain sums on these turns; convert_clips.py writes the result to the rig.
"""
import math

from mathutils import Matrix, Quaternion, Vector

UP, FORWARD, RIGHT = Vector((0, 0, 1)), Vector((0, 1, 0)), Vector((1, 0, 0))


def turn(axis, degrees):
    return Quaternion(axis, math.radians(degrees))


class Skeleton:
    def __init__(self, armature):
        self.order, self.parent, self.children, self.head = [], {}, {}, {}
        pending = [b for b in armature.data.bones if b.parent is None]
        while pending:
            bone = pending.pop(0)
            self.order.append(bone.name)
            self.parent[bone.name] = bone.parent.name if bone.parent else None
            self.children[bone.name] = [c.name for c in bone.children]
            self.head[bone.name] = bone.head_local.copy()
            pending.extend(bone.children)

    def below(self, bone):
        yield bone
        for child in self.children[bone]:
            yield from self.below(child)

    def length(self, a, b):
        return (self.head[b] - self.head[a]).length


class Frame:
    def __init__(self, turns, hips):
        self.turns, self.hips = turns, hips

    def copy(self):
        return Frame({k: q.copy() for k, q in self.turns.items()}, self.hips.copy())

    def joints(self, skeleton):
        """Where every joint is."""
        at = {}
        for bone in skeleton.order:
            parent = skeleton.parent[bone]
            if parent is None:
                at[bone] = skeleton.head[bone].copy()
            else:
                at[bone] = at[parent] + self.turns[parent] @ (skeleton.head[bone] - skeleton.head[parent])
            if bone == "pelvis":
                at[bone] += self.hips
        return at

    def rotate(self, skeleton, bone, by):
        """Turns a bone and everything that hangs on it."""
        for name in skeleton.below(bone):
            self.turns[name] = by @ self.turns[name]

    def reach(self, skeleton, upper, lower, end, target, knee=None):
        """Bends a limb so that its end joint gets to the target, in the plane it already bends in or towards knee."""
        at = self.joints(skeleton)
        a, b = skeleton.length(upper, lower), skeleton.length(lower, end)
        line = target - at[upper]
        distance = min(line.length, (a + b) * 0.999)
        line.normalize()
        side = (knee or at[lower]) - at[upper]
        side = (side - line * side.dot(line)).normalized()
        along = (a * a - b * b + distance * distance) / (2 * distance)
        bend = at[upper] + line * along + side * math.sqrt(max(a * a - along * along, 0))
        goal = at[upper] + line * distance
        self.turns[upper] = (at[lower] - at[upper]).rotation_difference(bend - at[upper]) @ self.turns[upper]
        self.turns[lower] = (at[end] - at[lower]).rotation_difference(goal - bend) @ self.turns[lower]
        return (target - goal).length


class Motion:
    def __init__(self, skeleton, frames, fps=30):
        self.skeleton, self.frames, self.fps = skeleton, frames, fps

    def each(self, change):
        frames = [f.copy() for f in self.frames]
        for frame in frames:
            change(frame)
        return Motion(self.skeleton, frames, self.fps)

    def cut(self, start, end):
        """From start to end, in seconds."""
        return Motion(self.skeleton, self.frames[round(start * self.fps):round(end * self.fps) + 1], self.fps)

    def reversed(self):
        return Motion(self.skeleton, self.frames[::-1], self.fps)

    def mirrored(self):
        def other(name):
            return name[:-2] + {"_l": "_r", "_r": "_l"}[name[-2:]] if name[-2:] in ("_l", "_r") else name
        def flip(frame):
            turns = {other(n): Quaternion((q.w, q.x, -q.y, -q.z)) for n, q in frame.turns.items()}
            return Frame(turns, Vector((-frame.hips.x, frame.hips.y, frame.hips.z)))
        return Motion(self.skeleton, [flip(f) for f in self.frames], self.fps)

    def at(self, phase, loops):
        """The pose this far through the clip, 0 to 1. A looping clip repeats its first frame at the end."""
        place = phase * (len(self.frames) - 1)
        low = min(int(place), len(self.frames) - 1)
        high = (low + 1) % (len(self.frames) - 1) if loops else min(low + 1, len(self.frames) - 1)
        return blend(self.frames[low], self.frames[high], place - low)

    def resampled(self, count, loops):
        """The same clip in this many frame steps."""
        return Motion(self.skeleton, [self.at(i / count % 1 if loops else i / count, loops) for i in range(count + 1)], self.fps)

    def mixed(self, other, share, count):
        """Two looping clips in step with each other; share of the other one."""
        a, b = self.resampled(count, True), other.resampled(count, True)
        return Motion(self.skeleton, [blend(x, y, share) for x, y in zip(a.frames, b.frames)], self.fps)


def blend(a, b, share):
    turns = {}
    for name, q in a.turns.items():
        p = b.turns[name].copy()
        p.make_compatible(q)
        turns[name] = q.slerp(p, share)
    return Frame(turns, a.hips.lerp(b.hips, share))


def basis(forward, across):
    """An orientation from where something points and what lies across it."""
    f = forward.normalized()
    c = (across - f * across.dot(f)).normalized()
    return Matrix((f, c, f.cross(c))).transposed().to_quaternion()
