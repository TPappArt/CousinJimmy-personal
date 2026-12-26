"""The places worth looking at: park statue, opera, casino, station, mansion, liner and rooftop,
and the things that are thrown at Jimmy.

`python3 places.py` writes Assets/Resources/Models/Props, `python3 places.py out.png name...`
renders some of them the way the game camera sees them (needs `pip install bpy`).
Unlike the other props a place is written the way Jimmy sees it: x goes to the right, z away from
him, and the origin is the spot where he stops. Everything in WHITE gets the white of the level.
"""
import math
import sys

import numpy as np

from kit import Part, ball, box, cyl, lathe, ring, rod, save, slab

WHITE = '#FFFFFF'
RED, DARKRED, GOLD, INK, WOOD = '#C2323A', '#8E2230', '#E8B23A', '#262A33', '#7A4A32'
PATINA, PATINA2, AMBER, GLASS, STEEL = '#4C9F8A', '#3B8573', '#FFC85A', '#9FD8E8', '#8E99A8'
BACK = 20      # where the indoor rooms end
HALF = 5.7     # half as wide as they are: the camera of a phone does not see further than that
DOOR, DOOR_H = 4.6, 6.6

STROKES = {
    'O': [(.12, 0), (.45, 0), (.57, .14), (.57, .86), (.45, 1), (.12, 1), (0, .86), (0, .14), (.12, 0)],
    'P': [(0, 0), (0, 1), (.42, 1), (.55, .88), (.55, .62), (.42, .5), (0, .5)],
    'E': [(.5, 0), (0, 0), (0, .5), (.4, .5), (0, .5), (0, 1), (.5, 1)],
    'R': [(0, 0), (0, 1), (.42, 1), (.55, .88), (.55, .64), (.42, .52), (0, .52), (.25, .52), (.56, 0)],
    'A': [(0, 0), (.29, 1), (.58, 0), (.47, .36), (.11, .36)],
    'C': [(.55, .84), (.43, 1), (.12, 1), (0, .86), (0, .14), (.12, 0), (.43, 0), (.55, .16)],
    'S': [(0, .15), (.12, 0), (.43, 0), (.55, .14), (.55, .4), (.43, .52), (.12, .52), (0, .64), (0, .87), (.12, 1), (.43, 1), (.55, .86)],
    'I': [(0, 0), (0, 1)], 'N': [(0, 0), (0, 1), (.55, 0), (.55, 1)],
}


def words(text, y, z, size, color, glow=True, thick=.09):
    wide = lambda c: (.0 if c == 'I' else .57) + .3
    x = -sum(wide(c) for c in text) * size / 2 + .15 * size
    out = []
    for c in text:
        p = [(x + a * size, y + b * size, z) for a, b in STROKES[c]]
        out += [rod(a, b, thick, color, sides=6, glow=glow) for a, b in zip(p, p[1:])] + [ball(thick, color, a, sides=6, rings=5, glow=glow) for a in p]
        x += wide(c) * size
    return out


def pillar(x, z, h, r=.38, color=WHITE, trim=None):
    trim = trim or color
    return [box(r * 2.9, .3, r * 2.9, color, (x, 0, z)), cyl(r * 1.25, .16, trim, (x, .3, z), sides=16), cyl(r, h - 1.0, color, (x, .46, z), top=r * .84, sides=16),
            cyl(r * .9, .22, trim, (x, h - .54, z), top=r * 1.3, sides=16), box(r * 2.9, .32, r * 2.9, color, (x, h - .32, z))]


def drape(x0, x1, y0, y1, z, color, folds=5, deep=.16, tie=0.0):
    """A curtain in folds. With a tie it is held back towards x0, a third of the way up."""
    n = folds * 6
    front, back = [], []
    rows = np.linspace(0, 1, 9)
    v = []
    for r in rows:
        pull = tie * max(0.0, 1 - abs(r - .32) / .68) ** 1.3 if tie else 0
        for i in range(n + 1):
            t = i / n
            v.append((x0 + (x1 - x0) * t * (1 - pull), y0 + (y1 - y0) * r, z - deep * math.cos(t * folds * 2 * math.pi)))
    k = len(v)
    v += [(a, b, z + deep + .06) for a, b, _ in v]
    f = []
    w = n + 1
    turned = x1 < x0
    for j in range(len(rows) - 1):
        for i in range(n):
            q = (j * w + i, (j + 1) * w + i, (j + 1) * w + i + 1, j * w + i + 1)
            f.append(q[::-1] if turned else q)
            q2 = tuple(a + k for a in q[::-1])
            f.append(q2[::-1] if turned else q2)
    return [Part(v, f, color, 60)]


def statue():
    """The founder of the family, with his hat and his violin case. Everybody knows what is in it."""
    out = [cyl(2.5, .35, WHITE, sides=8), cyl(2.1, .35, WHITE, (0, .35, 0), sides=8), box(2.3, 2.3, 2.3, WHITE, (0, .7, 0), .08), box(2.7, .28, 2.7, WHITE, (0, 3.0, 0), .06), box(1.3, .6, .06, GOLD, (0, 1.6, -1.18), .02)]
    b = 3.28
    for s in (-1, 1):
        out += [box(.5, .22, .95, PATINA2, (s * .36, b, -.12), .08), cyl(.27, 1.8, PATINA2, (s * .36, b + .15, .05), top=.33, sides=10)]
    out += [lathe([(.98, 1.25), (.86, 2.0), (.72, 2.6), (.84, 3.25), (.88, 3.6), (.55, 3.95), (.24, 4.05)], PATINA, (0, b, 0), sides=16).scale(1, 1, .72, about=(0, b, 0))]
    out += [box(.5, 1.0, .1, PATINA2, (0, b + 2.75, -.6), .03).turn(rx=6, about=(0, b + 3, -.6)), box(.12, .9, .1, GOLD, (0, b + 2.75, -.68), .02)]
    out += [cyl(.22, .3, PATINA, (0, b + 3.95, 0), sides=10), ball(.44, PATINA, (0, b + 4.5, 0), sides=14, rings=9), ball(.1, PATINA2, (0, b + 4.45, -.45), sides=8, rings=5), box(.42, .07, .1, PATINA2, (0, b + 4.28, -.42), .02)]
    out += [lathe([(.85, 0), (.87, .06), (.5, .1), (.46, .5), (.36, .56), (.0, .5)], PATINA2, (0, b + 4.72, 0), sides=18).turn(rx=-6, about=(0, b + 4.7, 0)), cyl(.485, .13, GOLD, (0, b + 4.84, 0), sides=18)]
    # One hand on the case, the other one up to greet his city.
    out += [rod((.8, b + 3.55, 0), (1.35, b + 4.5, -.2), .24, PATINA, r2=.2), rod((1.35, b + 4.5, -.2), (1.2, b + 5.5, -.35), .2, PATINA, r2=.15), ball(.21, PATINA2, (1.2, b + 5.62, -.36), sides=8, rings=6), ball(.24, PATINA, (1.35, b + 4.5, -.2), sides=8, rings=6)]
    out += [rod((-.8, b + 3.55, 0), (-1.2, b + 2.6, -.1), .24, PATINA, r2=.2), rod((-1.2, b + 2.6, -.1), (-1.15, b + 1.75, -.3), .2, PATINA, r2=.15), ball(.2, PATINA2, (-1.15, b + 1.65, -.3), sides=8, rings=6)]
    out += [box(.34, .62, 1.7, PATINA2, (-1.2, b + .85, -.3), .1), box(.36, .1, .5, GOLD, (-1.2, b + 1.45, -.3), .03)]
    # Flowers round his feet.
    for i, a in enumerate(np.linspace(0, 2 * math.pi, 26, False)):
        x, z = 2.95 * math.sin(a), 2.95 * math.cos(a)
        out += [ball(.2, (RED, WHITE, GOLD)[i % 3], (x, .28, z), sides=7, rings=5)]
    return out + [ring(2.95, .26, WHITE, (0, .1, 0), sides=26)]


def pediment(w, y, z, d, color=WHITE):
    tri = [(-w / 2, 0), (w / 2, 0), (0, w * .16)]
    inner = [(-w * .4, .22), (w * .4, .22), (0, w * .135)]
    return [slab(tri, d, color, (0, y, z)), slab(inner, .1, '#EDEFF3', (0, y, z - d / 2 - .02))]


def front(text, accent):
    """A house front with a way through its middle. The street side is at z = 0."""
    w, h = 15.0, 8.4
    side = (w - DOOR) / 2
    out = [box(side, h, 1.2, WHITE, (s * (DOOR / 2 + side / 2), 0, .8)) for s in (-1, 1)] + [box(DOOR, h - DOOR_H, 1.2, WHITE, (0, DOOR_H, .8))]
    out += [p for x in (-6.9, -4.7, -2.75, 2.75, 4.7, 6.9) for p in pillar(x, -.55, 7.2, .4)]
    out += [box(w + .8, .5, 1.9, WHITE, (0, 7.2, -.1)), box(w + .4, 1.5, 1.4, WHITE, (0, 7.7, .1)), box(w + 1.2, .3, 2.3, WHITE, (0, 9.2, -.1))]
    out += pediment(w + 1.2, 9.5, -.1, 1.8)
    out += words(text, 7.85, -.68, 1.15, accent)
    # Red cloth beside the door, posters between the pillars and lamps on both sides.
    for s in (-1, 1):
        out += drape(s * 2.3, s * 1.0, 0, DOOR_H, .5, RED, 3, .12, .75)
        out += [box(1.15, 2.2, .1, GOLD, (s * 3.72, 1.5, .16), .02), box(.95, 2.0, .1, (DARKRED, INK)[s > 0], (s * 3.72, 1.6, .12)), ball(.3, GOLD, (s * 3.72, 2.8, .1), sides=12, rings=7).scale(1, 1, .3, about=(s * 3.72, 2.8, .1)), box(.55, .1, .06, WHITE, (s * 3.72, 2.0, .05))]
        out += [rod((s * 5.8, 4.2, .2), (s * 5.8, 4.2, -.5), .05, GOLD, sides=6), ball(.26, AMBER, (s * 5.8, 4.4, -.5), sides=10, rings=7, glow=True)]
    out += drape(-2.3, 2.3, 5.9, DOOR_H + .05, .42, RED, 7, .1)
    return out + [box(3.0, .04, 12, RED, (0, 0, -3.2)), box(3.3, .03, 12, GOLD, (0, 0, -3.2))]


def casino():
    out = front('CASINO', AMBER)
    # A running row of bulbs, and two dice on the roof.
    out += [ball(.13, AMBER, (x, y, -.72), sides=6, rings=5, glow=True) for y in (7.62, 9.12) for x in np.linspace(-7.4, 7.4, 20)]
    for s in (-1, 1):
        d = [box(1.7, 1.7, 1.7, RED, (0, 0, 0), .2)]
        spots = [(0, .85), (-.45, .4), (.45, 1.3), (-.45, 1.3), (.45, .4)] if s < 0 else [(0, .85), (-.42, 1.28), (.42, .42)]
        d += [cyl(.16, .04, WHITE, sides=10).turn(rx=-90).move(a, b, -.86) for a, b in spots]
        out += [p.turn(ry=s * 14, rz=s * 9).move(s * 6.4, 10.0, .3) for p in d]
    return out


def seats(x, z, n):
    out = []
    for i in range(n):
        a = x + i * .74
        out += [box(.62, .34, .6, WHITE, (a, .2, z), .06), box(.62, .85, .16, WHITE, (a, .45, z - .34), .07), box(.08, .6, .6, WHITE, (a - .36, .1, z), .02)]
    return out


def walls(paint=WHITE, h=8.6, z0=-3.6):
    """Two walls and the way out at the end. There is no wall behind Jimmy, for the camera."""
    long, side = BACK - z0, HALF - DOOR / 2
    out = [box(.4, h, long, paint, (s * (HALF + .2), 0, (BACK + z0) / 2)) for s in (-1, 1)]
    out += [box(side, h, .5, paint, (s * (DOOR / 2 + side / 2), 0, BACK - .2)) for s in (-1, 1)] + [box(DOOR, h - DOOR_H, .5, paint, (0, DOOR_H, BACK - .2))]
    for s in (-1, 1):
        out += [box(.14, 1.1, long, WHITE, (s * (HALF - .06), 0, (BACK + z0) / 2)), box(.2, .12, long, WHITE, (s * (HALF - .08), 1.1, (BACK + z0) / 2), .02), box(.5, .4, long, WHITE, (s * (HALF - .2), h - .4, (BACK + z0) / 2), .05)]
    return out


def opera_hall():
    out = walls()
    # Boxes for the rich people, on both sides, with red cloth over the rail.
    for s in (-1, 1):
        for z in (6.5, 10.5, 14.5):
            out += [box(1.5, .3, 3.4, WHITE, (s * (HALF - .7), 3.5, z), .05), box(.16, .8, 3.4, WHITE, (s * (HALF - 1.4), 3.7, z), .04), box(.24, .14, 3.5, GOLD, (s * (HALF - 1.4), 4.5, z), .04)]
            out += [box(.1, .55, 1.5, RED, (s * (HALF - 1.51), 3.95, z), .03), lathe([(.05, -1.0), (.35, -.6), (.6, 0)], WHITE, (s * (HALF - .7), 3.5, z), sides=12)]
            out += [box(.1, 2.6, 2.4, '#D9DDE6', (s * (HALF - .02), 4.2, z)), *[rod((s * (HALF - .3), 3.8, z + a), (s * (HALF - .3), 7.2, z + a), .14, WHITE) for a in (-1.7, 1.7)]]
        for z in (-2.2, -.9, .4, 1.7, 3.0, 4.3):
            out += seats(2.45 if s > 0 else -4.65, z, 4)
    # The stage at the end: a gold frame, red curtains and footlights.
    z = BACK - .7
    out += [p for s in (-1, 1) for p in pillar(s * 5.0, z - .4, 7.6, .42, WHITE, GOLD)]
    out += [box(11.2, .9, .9, WHITE, (0, 7.4, z - .3), .05), box(11.2, .16, 1.0, GOLD, (0, 7.3, z - .35), .03), box(11.2, .16, 1.0, GOLD, (0, 8.25, z - .35), .03)]
    for s in (-1, 1):
        out += drape(s * 4.7, s * .7, .1, 7.3, z - .15, RED, 7, .17, .62) + [ring(.3, .09, GOLD, (s * 3.9, 2.4, z - .35), sides=12).turn(rx=90, about=(s * 3.9, 2.4, z - .35))]
    out += drape(-4.7, 4.7, 6.1, 7.35, z - .35, DARKRED, 11, .14)
    out += [slab([(math.sin(a) * r, math.cos(a) * r) for a, r in [(-i * math.pi / 5, 1.1 if i % 2 == 0 else .5) for i in range(10)]][::-1], .14, GOLD, (0, 8.0, z - .85))]
    out += [ball(.13, AMBER, (x, .12, z - 1.5), sides=8, rings=5, hi=70, glow=True) for x in np.linspace(-4.8, 4.8, 13) if abs(x) > 1.7]
    return out + [box(2.6, .04, BACK + 3.4, RED, (0, 0, (BACK - 3.6) / 2)), box(2.9, .03, BACK + 3.4, GOLD, (0, 0, (BACK - 3.6) / 2))]


def picture(s, z, y, w, h, a, b):
    x = s * (HALF - .06)
    return [box(.14, h + .3, w + .3, GOLD, (x, y - .15, z), .04), box(.2, h, w, a, (x, y, z)), box(.24, h * .55, w * .45, b, (x, y, z), .05), ball(w * .17, '#E9C39B', (x - s * .06, y + h * .68, z), sides=10, rings=6)]


def mansion_hall():
    """The great hall: tall windows, old uncles in gold frames and a staircase on both sides."""
    out = walls(h=8.8)
    for s in (-1, 1):
        for i, z in enumerate((7.0, 11.4)):
            out += picture(s, z, 2.3, 1.7, 2.3, ('#34505E', '#5A2C38')[(i + (s > 0)) % 2], INK)
        for z in (4.8, 9.2, 13.6):
            out += [cyl(.34, 8.4, WHITE, (s * (HALF - .25), 0, z), top=.29, sides=14), box(.9, .3, .9, WHITE, (s * (HALF - .3), 0, z), .04), box(.9, .3, .9, WHITE, (s * (HALF - .3), 8.1, z), .04)]
        # Stairs that climb along the back wall to a balcony over the door.
        for i in range(11):
            x, y = s * (5.45 - i * .24), .28 * (i + 1)
            out += [box(.24, y, 1.7, WHITE, (x, 0, 17.0)), box(.24, .04, 1.0, RED, (x, y, 17.0)), rod((x, y, 16.2), (x, y + .9, 16.2), .04, GOLD, sides=5)]
        out += [rod((s * 5.45, 1.2, 16.2), (s * 3.05, 4.0, 16.2), .08, GOLD)]
        out += [box(1.2, 3.4, .1, AMBER, (s * 4.0, 4.6, BACK - .5), glow=True), *[box(.08, 3.4, .16, WHITE, (s * 4.0 + a, 4.6, BACK - .52)) for a in (-.6, 0, .6)], *[box(1.3, .08, .16, WHITE, (s * 4.0, 4.6 + a, BACK - .52)) for a in (0, 1.1, 2.2, 3.4)]]
        out += drape(s * 5.3, s * 4.5, 4.3, 8.3, BACK - .75, DARKRED, 2, .1)
    out += [slab([(-.95, .1), (0, -.35), (.95, .1), (.95, 1.2), (-.95, 1.2)], .16, DARKRED, (0, 7.2, BACK - .55)), slab([(-.72, .22), (0, -.12), (.72, .22), (.72, 1.03), (-.72, 1.03)], .18, GOLD, (0, 7.2, BACK - .57))]
    return out + [box(2.6, .04, BACK + 3.4, DARKRED, (0, 0, (BACK - 3.6) / 2)), box(2.9, .03, BACK + 3.4, GOLD, (0, 0, (BACK - 3.6) / 2))]


def arch(z, r, y, w, d, color=WHITE, n=18):
    v, f = [], []
    for a in np.linspace(0, math.pi, n):
        for q, k in ((r - w / 2, -1), (r + w / 2, -1), (r + w / 2, 1), (r - w / 2, 1)):
            v.append((math.cos(a) * q, y + math.sin(a) * q, z + k * d / 2))
    for i in range(0, 4 * (n - 1), 4):
        f += [(i + j, i + (j + 1) % 4, i + 4 + (j + 1) % 4, i + 4 + j) for j in range(4)]
    return [Part(v, f, color, 30)]


def station_hall():
    """The hall of the railway station: iron arches, the big clock and the night express."""
    out = []
    for z in (-1, 3, 7, 11, 15, 19):
        out += arch(z, HALF + .1, 4.4, .34, .42) + [box(.45, 4.5, .5, WHITE, (s * (HALF + .1), 0, z)) for s in (-1, 1)]
    for a in (30, 60, 90, 120, 150):
        x, y = math.cos(math.radians(a)) * (HALF + .15), 4.4 + math.sin(math.radians(a)) * (HALF + .15)
        out += [box(.16, .16, 22, WHITE, (x, y, 9), .02)]
    z = BACK
    side = HALF + .2 - DOOR / 2
    out += [box(side, 5.2, .5, WHITE, (s * (DOOR / 2 + side / 2), 0, z)) for s in (-1, 1)] + [box(DOOR, .6, .5, WHITE, (0, 4.9, z))]
    for s in (-1, 1):
        out += [box(.3, 4.4, 23.6, WHITE, (s * (HALF + .3), 0, 8.2)), *[box(.36, 1.7, 2.0, GLASS, (s * (HALF + .3), 2.2, a)) for a in (1, 5, 13, 17)]]
    # The clock hangs in the last arch.
    out += [cyl(1.75, .3, GOLD, sides=30).turn(rx=-90).move(0, 7.5, z + .1), cyl(1.52, .34, '#FFF6DC', sides=30, glow=True).turn(rx=-90).move(0, 7.5, z + .08)]
    out += [box(.1, .3, .06, INK, (0, 1.12, 0)).turn(rz=a).move(0, 7.5, z - .28) for a in range(0, 360, 30)]
    out += [box(.13, 1.0, .06, INK, (0, -.1, 0)).turn(rz=-55).move(0, 7.5, z - .3), box(.09, 1.35, .06, INK, (0, -.1, 0)).turn(rz=62).move(0, 7.5, z - .33), cyl(.13, .1, RED, sides=12).turn(rx=-90).move(0, 7.5, z - .3)]
    out += [box(.12, .12, 23, STEEL, (x, 0, 8.4)) for x in (-5.3, -4.0)]
    # Its nose is all that Jimmy sees of the train.
    e = [cyl(1.0, 4.6, INK, sides=20).turn(rx=90).move(0, 1.75, 0), cyl(1.05, .25, RED, sides=20).turn(rx=90).move(0, 1.75, -.1), cyl(.75, .1, STEEL, sides=20).turn(rx=90).move(0, 1.75, -.2), cyl(.24, .16, AMBER, (0, 0, 0), sides=12, glow=True).turn(rx=-90).move(0, 2.95, -.1)]
    e += [cyl(.26, .9, INK, (0, 2.6, .8), top=.4, sides=12), ball(.35, GOLD, (0, 2.75, 2.2), sides=10), box(1.9, 2.2, 1.8, RED, (0, 1.3, 5.2), .06), box(2.2, .16, 2.1, INK, (0, 3.5, 5.2), .05), box(2.0, .35, 5.6, RED, (0, .7, 2.6), .04), box(1.9, .5, .3, RED, (0, .35, -.3), .05)]
    e += [slab([(-.95, 0), (.95, 0), (.5, .55), (-.5, .55)], .5, STEEL, (0, .05, -.6))] + [cyl(.55, .16, GOLD if i == 0 else STEEL, sides=16).turn(rz=90).move(s * 1.0, .55, 1.0 + i * 1.3) for s in (-1, 1) for i in range(4)]
    return out + [p.scale(1.0).move(-4.65, .05, 12.4) for p in e]


def liner():
    """An ocean liner at the quay, seen from the front left. Its origin is under its bow."""
    long, high = 34, 7.0
    pts = [(0, 0), (1.0, 3), (2.3, 8), (2.9, 14), (3.0, long)]
    def hull(y0, y1, grow0, grow1, color):
        ring0 = [(-a * grow0, y0, b) for a, b in pts] + [(a * grow0, y0, b) for a, b in pts[::-1]]
        ring1 = [(-a * grow1, y1, b - (y1 * .22)) for a, b in pts] + [(a * grow1, y1, b - (y1 * .22)) for a, b in pts[::-1]]
        n = len(ring0)
        f = [(i, i + n, (i + 1) % n + n, (i + 1) % n) for i in range(n)] + [tuple(range(n, 2 * n))]
        p = Part(ring0 + ring1, f, color, 25)
        # Points the faces outwards.
        q = p.v[list(p.f[1])]
        if np.cross(q[1] - q[0], q[2] - q[0])[0] > 0 and q.mean(0)[0] < 0:
            p.f = [tuple(reversed(a)) for a in p.f]
        return p
    out = [hull(-1, .8, .8, .86, DARKRED), hull(.8, high - .8, .86, 1.12, INK), hull(high - .8, high, 1.12, 1.16, WHITE)]
    out += [box(5.0, 1.6, 20, WHITE, (0, high, 18), .1), box(4.2, 1.6, 17, WHITE, (0, high + 1.6, 18.5), .1), box(5.4, 1.5, 2.4, WHITE, (0, high + 3.2, 11), .1), box(4.8, .6, .2, GLASS, (0, high + 3.7, 9.75), .02)]
    out += [box(5.06, .5, 1.0, GLASS, (0, high + .55, z)) for z in np.arange(9.5, 27, 1.8)]
    for z in (15, 20, 25):
        out += [cyl(1.15, 4.2, RED, (0, high + 3.0, z), top=1.05, sides=18).turn(rx=8, about=(0, high + 3, z)), cyl(1.12, 1.0, INK, (0, high + 7.2, z + .55), top=1.12, sides=18).turn(rx=8, about=(0, high + 7.2, z + .55))]
    out += [rod((0, high, 4.5), (0, high + 8, 5.0), .1, WHITE), rod((0, high + 7.8, 5), (0, high + 7, 15), .03, INK, sides=5)]
    return out + [cyl(.3, .12, GOLD, sides=14).turn(rz=90).move(s * 2.35 + .06, 5.0, 4.2) for s in (-1, 1)]


def water_tower():
    out = [lathe([(1.9, 0), (1.95, 2.9), (0, 4.2)], WOOD, (0, 4.2, 0), sides=18, smooth=30)] + [ring(1.95, .07, INK, (0, y, 0), sides=18) for y in (4.6, 5.5, 6.4)] + [cyl(2.2, .2, WHITE, (0, 4.0, 0), sides=12), ball(.2, RED, (0, 8.5, 0), glow=True)]
    legs = [(sx * 1.45, sz * 1.45) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
    out += [rod((x * 1.2, 0, z * 1.2), (x, 4.0, z), .13, WHITE) for x, z in legs]
    return out + [rod((a[0] * 1.17, .6, a[1] * 1.17), (b[0] * 1.03, 3.4, b[1] * 1.03), .06, WHITE, sides=5) for a, b in zip(legs, legs[1:] + legs[:1])] + [rod((b[0] * 1.17, .6, b[1] * 1.17), (a[0] * 1.03, 3.4, a[1] * 1.03), .06, WHITE, sides=5) for a, b in zip(legs, legs[1:] + legs[:1])]


def chandelier():
    """Hangs from the top of its origin box; falls nicely."""
    out = [cyl(.12, 1.5, GOLD, (0, .5, 0), sides=10), ball(.26, GOLD, (0, .45, 0), sides=12), ball(.2, GOLD, (0, 1.3, 0), sides=12), cyl(.2, .14, GOLD, (0, 1.95, 0), sides=10)]
    for r, y, n in ((1.15, .75, 8), (.65, 1.35, 6)):
        out += [ring(r, .05, GOLD, (0, y, 0), sides=24)]
        for a in np.linspace(0, 2 * math.pi, n, False):
            x, z = r * math.sin(a), r * math.cos(a)
            out += [rod((0, y - .15, 0), (x, y, z), .035, GOLD, sides=5), cyl(.07, .24, WHITE, (x, y + .04, z), sides=8), ball(.09, AMBER, (x, y + .36, z), sides=7, rings=5, glow=True), cyl(.0, .2, GLASS, (x, y - .28, z), top=.06, sides=5)]
    return out


def side_door():
    """Stands on the floor against a side wall; the men come out of it. Its front is +z."""
    return [box(2.0, 3.5, .16, WHITE, (0, 0, 0), .03), box(1.6, 3.2, .2, INK, (0, 0, .03)), box(2.2, .2, .3, GOLD, (0, 3.45, .04), .04)]


def grenade():
    out = [ball(.26, '#4F7A3C', (0, .3, 0), sides=12, rings=8).scale(1, 1.25, 1, about=(0, .3, 0))] + [ring(.262 - abs(y - .3) * .25, .018, '#2E4A24', (0, y, 0), sides=14) for y in (.15, .3, .45)]
    return out + [cyl(.1, .14, STEEL, (0, .58, 0), sides=10), box(.09, .4, .07, STEEL, (.17, .32, 0), .02).turn(rz=-10, about=(.1, .7, 0)), ring(.09, .02, GOLD, (-.15, .7, 0), sides=10).turn(rx=90, about=(-.15, .7, 0)), cyl(.273, .08, RED, (0, .27, 0), sides=12)]


def molotov():
    return [cyl(.17, .42, '#3E9A5F', sides=12), cyl(.17, .16, '#3E9A5F', (0, .42, 0), top=.065, sides=12), cyl(.065, .16, '#3E9A5F', (0, .58, 0), sides=10), cyl(.175, .2, '#F4EBD6', (0, .12, 0), sides=12), cyl(.05, .1, '#F4EBD6', (0, .74, 0), sides=8),
            lathe([(.06, .78), (.15, .95), (.1, 1.15), (0, 1.42)], '#FF7A2A', sides=8, glow=True), lathe([(.03, .8), (.08, .92), (0, 1.15)], '#FFE066', (0, 0, -.09), sides=7, glow=True)]


def fire():
    out, rng = [], np.random.default_rng(4)
    for i in range(16):
        a, r = i * 2.4, .28 * math.sqrt(i)
        h = rng.uniform(.7, 1.4) * (1.3 - r * .55)
        x, z = r * math.sin(a), r * math.cos(a)
        out += [lathe([(.16, 0), (.26, h * .28), (.14, h * .62), (0, h)], ('#FF7A2A', '#F2502A')[i % 2], (x, 0, z), sides=7, glow=True), lathe([(.1, 0), (.15, h * .2), (0, h * .55)], '#FFD75A', (x * .8, 0, z - .14), sides=6, glow=True)]
    return out


PLACES = dict(statue=statue, opera_front=lambda: front('OPERA', GOLD), casino_front=casino, opera_hall=opera_hall, mansion_hall=mansion_hall, station_hall=station_hall, liner=liner, water_tower=water_tower,
              chandelier=chandelier, side_door=side_door, grenade=grenade, molotov=molotov, fire=fire)


def more():
    import places2
    return {**PLACES, **places2.PLACES}


def main():
    everything = more()
    if len(sys.argv) < 2:
        print(sum(save('Props/' + n, f()) for n, f in everything.items()), 'triangles in', len(everything), 'models')
        return
    import render as r
    at = {'statue': (0, 0, 12), 'opera_front': (0, 0, 14), 'casino_front': (0, 0, 14), 'liner': (4, 0, 28), 'water_tower': (3.4, 0, 14), 'cinema_front': (0, 0, 14), 'hangar': (0, 0, 12), 'biplane': (-3.6, 0, 13), 'ferris_wheel': (3, 7.4, 22), 'ferris_stand': (3, 0, 22), 'stall': (-3.4, 0, 12), 'windsock': (3, 0, 12)}
    for n in sys.argv[2:]:
        r.reset()
        r.add([box(40, .1, 60, WHITE, (0, -.1, 20))])
        small = n in ('grenade', 'molotov', 'fire', 'chandelier', 'side_door')
        r.add(everything[n](), at.get(n, (0, 0, 0)))
        if small:
            r.shoot(sys.argv[1] + n + '.png', (0, .9, 0), 3.6, 200, 12, (300, 300), samples=8)
        else:
            r.shoot(sys.argv[1] + n + '.png', (0, 3.4, 6), 11.5, 180, 7, (300, 533), False, fov=62, samples=8)


if __name__ == '__main__':
    main()
