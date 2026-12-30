"""Three short cuts from one recipe: Marta's layered crop, Tomas's side parting, Henrik's combed-back silver."""
import math

from mathutils import Vector

import garment_mesh as gm
from hair_cards import Cards
from hair_flow import cap, comb, combed_cap, jitter, lay, scattered
from hair_strokes import arc, hairline, hide

DOWN = Vector((0, 0, -1))


def mixed(a, b, t):
    return a.normalized() * (1 - t) + b.normalized() * t


class Cut:
    """What a style must say: edge (its hairline), whorl, flow(direction), height(direction), and its locks."""
    count, turn, wave, full, root = 270, 0.0, 0.003, 0.92, 0.25
    whorl = Vector((0.1, 0.45, 1)).normalized()

    def __init__(self, scalp):
        self.scalp = scalp

    def flow(self, direction):
        """Away from the whorl and down."""
        return direction - self.whorl + DOWN * 0.3

    def over(self, angle):
        """How far past the hairline the tips reach."""
        return 0.004

    def length(self, direction, index):
        return 0.055

    def width(self, direction, index):
        return 0.030

    def paint(self, direction, index):
        """Which of its materials a lock takes; all but the first lie over the hair as thin strands."""
        return 0

    def thin(self, index):
        return index % 6 == 5

    def build(self, cards):
        self.cover(cards, lambda d: self.full * self.height(d))
        for index, start, _, _ in scattered(self.scalp, self.edge, self.count, turn=self.turn):
            self.lock(cards, start, index)

    def cover(self, cards, height):
        cap(cards, self.scalp, self.edge, self.whorl, height)

    def lock(self, cards, start, index):
        proud = 0.005 + jitter(index, 0.003)
        def lift(t, direction):
            return self.full * self.height(direction) - 0.003 + (proud + (1 - self.full) * self.height(direction)) * math.sin(math.pi * min(1.0, 0.06 + 0.70 * t))
        spots, outs = comb(self.scalp, start, self.flow, self.length(start, index) * (1 + jitter(index + 40, 0.5)), lift, 5, self.edge, self.over, self.wave, index)
        if len(spots) < 4:
            return
        cards.material = self.paint(start, index)
        lay(cards, self.scalp, spots, outs, self.width(start, index), index, thin=self.thin(index) or cards.material > 0, across=(-1, 1), root=self.root)
        cards.material = 0


class Parted(Cut):
    """Parted on his left, down to the scalp; the long side sweeps over to his right and back, the sides stay short."""
    edge = ((0, 0.040), (22, 0.040), (38, 0.044), (50, 0.062), (58, 0.086), (64, 0.108), (72, 0.118), (79, 0.112), (88, 0.103), (100, 0.106), (110, 0.122), (120, 0.148), (138, 0.170), (180, 0.174))
    whorl = Vector((0.22, 0.55, 1)).normalized()
    materials = ["chr_hair_parted_brown"]
    parting, slit = 30, 0.9  # degrees from the nose, half its width
    count = 235

    def __init__(self, scalp):
        super().__init__(scalp)
        self.start = scalp.toward(self.parting, 0.040)
        self.across = self.start.cross(self.whorl).normalized()
        if self.across.x < 0:
            self.across = -self.across

    def cover(self, cards, height):
        cap(cards, self.scalp, self.edge, self.whorl, height, (self.parting, self.slit))

    def build(self, cards):
        self.cover(cards, lambda d: self.full * self.height(d))
        for index, start, _, _ in scattered(self.scalp, self.edge, self.count, turn=self.turn):
            if self.beside(start) > 0.10:
                self.lock(cards, start, index)
        for k in range(9):  # roots in a row on both sides of the parting, and along the brow
            for side in (-1, 1):
                self.lock(cards, (arc(self.start, self.whorl, 0.05 + 0.105 * k) + self.across * side * 0.045).normalized(), 300 + 2 * k + (side > 0))
        for k in range(7):
            self.lock(cards, self.scalp.toward(22 - 10 * k, 0.040 - 0.004), 320 + k)

    def thin(self, index):
        return index % 6 == 5 or index >= 320

    def beside(self, direction):
        """How far a direction lies from the parting, as a share of the head's radius; past the whorl there is none."""
        along = self.start.angle(direction) if direction.dot(self.whorl) > 0 else math.pi
        return abs(direction.dot(self.across)) if along < self.start.angle(self.whorl) else 1.0

    def top(self, direction):
        """1 on the long hair of the top, 0 on the short sides and the back."""
        return gm.ramp(direction.z, 0.28, 0.78)

    def flow(self, direction):
        away = direction.dot(self.across)
        front = 1 - gm.ramp(direction.y, -0.1, 0.55)
        swept = Vector((0.55, 0.45, -0.9)) if away > 0 else mixed(Vector((-0.45, 0.45, -1.0)), Vector((-1.0, 0.40, 0.05)), self.top(direction))
        return mixed(direction - self.whorl + DOWN * 0.4, swept, front)

    def height(self, direction):
        away = direction.dot(self.across)
        long = 0.006 + 0.017 * gm.ramp(-away, 0.0, 0.26) + 0.007 * gm.ramp(away, 0.0, 0.16)
        long *= 0.55 + 0.45 * gm.ramp(direction.y, -0.80, -0.35)  # low at the brow, or its front stands like a wall
        back = gm.ramp(direction.y, -0.1, 0.45)
        long += (0.016 - long) * back
        return 0.005 + (long - 0.005) * self.top(direction)

    def length(self, direction, index):
        return 0.042 + 0.034 * self.top(direction)

    def width(self, direction, index):
        return 0.018 + 0.003 * self.top(direction)


class CombedBack(Cut):
    """Thick silver hair combed straight back from a high hairline, short at the neck."""
    edge = ((0, 0.046), (16, 0.045), (32, 0.038), (44, 0.049), (54, 0.076), (62, 0.102), (68, 0.116), (76, 0.120), (83, 0.110), (92, 0.103), (102, 0.108), (111, 0.126), (120, 0.146), (138, 0.164), (180, 0.168))
    materials = ["chr_hair_silver"]
    wave, count, root = 0.002, 240, 1.0

    def cover(self, cards, height):
        combed_cap(cards, self.scalp, self.edge, height)

    def lock(self, cards, start, index):
        angle, drop = self.scalp.place(start)
        if abs(angle) > 88 or hairline(self.edge, angle) - drop > 0.012 + 0.014 * gm.ramp(abs(angle), 45, 60):  # the combed cap alone draws the front hairline
            super().lock(cards, start, index)

    def flow(self, direction):
        back = Vector((0.12 * direction.x, 1.0, -0.75 * (1 - gm.ramp(direction.z, 0.2, 0.75))))
        return mixed(back, Vector((0.25 * direction.x, 0.2, -1.0)), gm.ramp(direction.y, 0.25, 0.8))

    def height(self, direction):
        top = gm.ramp(direction.z, 0.15, 0.75)
        return 0.006 + 0.012 * top + 0.004 * gm.ramp(direction.z, 0.0, 0.3) * gm.ramp(direction.y, 0.2, 0.7)

    def length(self, direction, index):
        return 0.045 + 0.025 * gm.ramp(direction.z, 0.2, 0.7)

    def width(self, direction, index):
        return 0.017 + 0.005 * gm.ramp(direction.z, 0.2, 0.7)


class Layered(Cut):
    """A layered crop: full over the crown, a fringe swept to her right, cropped at the nape; greying, most at the temples."""
    edge = ((0, 0.040), (30, 0.044), (45, 0.058), (55, 0.082), (62, 0.106), (70, 0.118), (79, 0.110), (90, 0.102), (102, 0.106), (110, 0.122), (120, 0.140), (140, 0.154), (180, 0.157))
    whorl = Vector((0.12, 0.40, 1)).normalized()
    materials = ["chr_hair_short_ash", "chr_hair_short_grey"]
    count = 268

    def flow(self, direction):
        front = 1 - gm.ramp(direction.y, -0.5, 0.25)
        swept = Vector((-0.75 if direction.x < 0.32 else 0.5, -0.35, -0.45))
        return mixed(direction - self.whorl + DOWN * 0.4, swept, front * gm.ramp(direction.z, 0.1, 0.5))

    def height(self, direction):
        crown = gm.ramp(direction.z, 0.1, 0.9)
        behind = gm.ramp(direction.y, -0.1, 0.6) * gm.ramp(direction.z, -0.15, 0.35)
        return 0.005 + 0.027 * crown * (0.55 + 0.45 * gm.ramp(direction.y, -0.75, 0.1)) + 0.004 * gm.ramp(direction.z, -0.2, 0.1) + 0.010 * behind

    def over(self, angle):
        fringe = 1 - gm.ramp(abs(angle + 14), 38, 56)
        before_ear = gm.ramp(abs(angle), 56, 62) * (1 - gm.ramp(abs(angle), 73, 78))
        return 0.004 + 0.030 * fringe + 0.034 * before_ear + 0.010 * gm.ramp(abs(angle), 115, 130)

    def length(self, direction, index):
        return 0.045 + 0.022 * gm.ramp(direction.z, 0.2, 0.8)

    def width(self, direction, index):
        return 0.017 + 0.005 * gm.ramp(direction.z, 0.2, 0.8)

    def paint(self, direction, index):
        angle = abs(math.degrees(math.atan2(direction.x, -direction.y)))
        temple = gm.ramp(angle, 15, 50) * (1 - gm.ramp(angle, 95, 135)) * (1 - gm.ramp(direction.z, 0.55, 0.95))
        chance = math.sin(index * 12.9898) * 43758.5453 % 1  # locks lie in golden-angle order: an even step greys one side only
        return int(chance < 0.30 + 0.35 * temple)


def short(cut, person, scalp):
    cards = Cards(person)
    cut(scalp).build(cards)
    if scalp.hat:
        hide(cards.edit, scalp, sink=0.010)
    return cards.finish(), cut.materials
