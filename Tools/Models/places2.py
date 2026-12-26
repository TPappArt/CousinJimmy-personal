"""Ten more places: circus, museum, church, airfield, fair, bowling alley, bank, cinema, brewery and
greenhouse. Same rules as in places.py, which also draws and writes them.
"""
import math

import numpy as np

import places as p
from kit import Part, ball, box, cyl, lathe, ring, rod, slab, star
from places import AMBER, BACK, DARKRED, DOOR, DOOR_H, GLASS, GOLD, HALF, INK, RED, STEEL, WHITE, WOOD, arch, drape, front, pillar, walls, words

COPPER, GREEN, LEAF, TEAL, PINK, BONE = '#C9713D', '#2F7D5B', '#5BAE5A', '#5FE8FF', '#FF5FB2', '#F1E6C8'
LONG = BACK + 3.6

p.STROKES['M'] = [(0, 0), (0, 1), (.28, .45), (.56, 1), (.56, 0)]
p.STROKES['B'] = [(0, 0), (0, 1), (.42, 1), (.52, .88), (.52, .62), (.4, .52), (0, .52), (.42, .52), (.56, .38), (.56, .14), (.43, 0), (0, 0)]
p.STROKES['K'] = [(0, 0), (0, 1), (0, .42), (.52, 1), (.2, .62), (.56, 0)]


def runner(color, edge=GOLD, wide=2.6):
    mid = (BACK - 3.6) / 2
    return [box(wide, .04, LONG, color, (0, 0, mid)), box(wide + .3, .03, LONG, edge, (0, 0, mid))]


def circus():
    """The big top from inside: striped cloth, a ring, benches and the trapeze."""
    out, top, eave = [], 11.5, 5.4
    for s in (-1, 1):
        for i, z in enumerate(np.arange(-3, BACK, 1.6)):
            c = RED if i % 2 else WHITE
            out += [box(.3, eave, 1.6, c, (s * (HALF + .2), 0, z + .2))]
            q = Part([(s * (HALF + .35), eave, z - .6), (s * (HALF + .35), eave, z + 1.0), (s * .02, top, z + 1.0), (s * .02, top, z - .6), (s * (HALF + .35), eave + .15, z - .6), (s * (HALF + .35), eave + .15, z + 1.0), (s * .02, top + .15, z + 1.0), (s * .02, top + .15, z - .6)],
                     [(0, 1, 2, 3), (7, 6, 5, 4), (0, 4, 5, 1), (3, 2, 6, 7)], c, 0)
            if s > 0:
                q.f = [tuple(reversed(f)) for f in q.f]
            out.append(q)
            out += [slab([(-.8, 0), (.8, 0), (0, -.7)][::-1], .06, GOLD if i % 2 else RED).turn(ry=90).move(s * (HALF - .02), eave, z + .2)]
        for j in range(3):
            out += [box(.62, .42 * (j + 1), 9.5, WHITE, (s * (3.7 + j * .66), 0, 4.2)), box(.62, .08, 9.5, (RED, GOLD, '#3F6FB5')[j], (s * (3.7 + j * .66), .42 * (j + 1), 4.2))]
    side = HALF - DOOR / 2
    out += [box(side, 7.6, .4, RED, (s * (DOOR / 2 + side / 2), 0, BACK)) for s in (-1, 1)]
    for s in (-1, 1):
        out += drape(s * HALF, s * 1.7, 0, 6.9, BACK - .35, RED, 6, .16, .5)
        out += [cyl(.2, 11, WHITE, (s * 2.9, 0, 15.2), sides=12), ball(.26, GOLD, (s * 2.9, 11, 15.2), sides=10)] + [ring(.21, .05, RED, (s * 2.9, y, 15.2), sides=12) for y in range(1, 11, 2)]
        out += [cyl(.72, .75, RED, (s * 4.35, 0, 12.4), top=.58, sides=18), cyl(.6, .08, GOLD, (s * 4.35, .75, 12.4), sides=18), ball(.52, '#3F6FB5' if s < 0 else GOLD, (s * 4.35, 1.33, 12.4), sides=16), ring(.525, .05, WHITE, (s * 4.35, 1.33, 12.4), sides=16)]
        out += [slab([(a * .33, b * .33) for a, b in star(1, .45)], .07, WHITE, (s * 4.35, .38, 11.66))]
        out += [rod((s * 1.5 - .5, 10.6, 11), (s * 1.5 - .5, 7.0, 11), .03, INK, sides=5), rod((s * 1.5 + .5, 10.6, 11), (s * 1.5 + .5, 7.0, 11), .03, INK, sides=5), rod((s * 1.5 - .6, 7, 11), (s * 1.5 + .6, 7, 11), .06, GOLD)]
    out += [ball(.12, AMBER, (x, 7.3 + .35 * math.cos(x * 1.6), BACK - .6), sides=7, rings=5, glow=True) for x in np.linspace(-5, 5, 15)] + words('CIRCUS', 7.9, BACK - .4, 1.15, AMBER)
    return out + [box(HALF * 2, .02, LONG, '#F0DDB0', (0, 0, (BACK - 3.6) / 2))]


p.STROKES['U'] = [(0, 1), (0, .14), (.12, 0), (.43, 0), (.55, .14), (.55, 1)]


def skeleton():
    """Somebody's great-great-grandfather. Looks to -z."""
    b = BONE
    spine = [(0, 3.0, 4.4), (0, 3.2, 2.8), (0, 3.55, 1.4), (0, 3.6, 0), (0, 3.9, -1.0), (0, 4.6, -1.7), (0, 5.2, -2.1)]
    out = [rod(q, r_, .13, b, sides=7) for q, r_ in zip(spine, spine[1:])] + [ball(.2, b, q, sides=8, rings=6) for q in spine]
    for i, z in enumerate(np.linspace(-.8, 1.3, 6)):
        w = .62 - abs(i - 2) * .06
        for s in (-1, 1):
            pts = [(0, 3.7, z), (s * w, 3.4, z), (s * w, 2.6, z + .1), (s * .15, 2.2, z + .1)]
            out += [rod(a, c, .06, b, sides=5) for a, c in zip(pts, pts[1:])]
    for s in (-1, 1):
        hip = (s * .42, 3.4, 1.0)
        out += [rod(hip, (s * .55, 2.0, .3), .16, b, r2=.1), rod((s * .55, 2.0, .3), (s * .55, .9, 1.0), .11, b), rod((s * .55, .9, 1.0), (s * .55, .25, .6), .1, b), ball(.19, b, (s * .55, 2.0, .3), sides=8, rings=6)] + [rod((s * .55, .25, .6), (s * .55 + a, .12, -.15), .07, b, r2=.03, sides=5) for a in (-.22, 0, .22)]
        out += [rod((s * .4, 3.5, -.9), (s * .55, 3.0, -1.3), .06, b, sides=5), rod((s * .55, 3.0, -1.3), (s * .45, 3.1, -1.7), .05, b, r2=.02, sides=5)]
    skull = [box(.75, .5, 1.5, b, (0, 5.15, -2.9), .16), box(.62, .2, 1.3, b, (0, 4.72, -2.75), .07).turn(rx=-16, about=(0, 4.8, -2.1))]
    skull += [ball(.15, INK, (s * .36, 5.5, -2.6), sides=9, rings=6) for s in (-1, 1)] + [box(.09, .17, .09, WHITE, (s * .27, 5.0, -3.55 + i * .22)) for s in (-1, 1) for i in range(5)]
    return out + skull + [box(2.4, .4, 6.2, WHITE, (0, -.3, 1.2), .05), box(2.5, .08, 6.3, GOLD, (0, -.02, 1.2), .02), rod((0, .1, 2.6), (0, 3.2, 2.6), .05, INK)]


def museum():
    out = walls(h=9)
    out += [q.scale(1.02).move(3.95, .3, 11.2) for q in skeleton()]
    for z in (2.0, 7.4, 16.6):
        out += pillar(-5.1, z, 8.6, .36) + (pillar(5.1, z, 8.6, .36) if z != 7.4 else [])
    # Vases on stands and a totem of pictures on the left.
    for i, z in enumerate((5.0, 10.0, 12.6)):
        c = ('#3F6FB5', COPPER, GREEN)[i]
        out += [box(.9, 1.1, .9, WHITE, (-4.5, 0, z), .04), lathe([(.16, 1.1), (.36, 1.45), (.3, 1.8), (.13, 2.0), (.2, 2.15)], c, (-4.5, 0, z), sides=14), ring(.35, .025, GOLD, (-4.5, 1.5, z), sides=14)]
    out += p.picture(-1, 14.7, 2.6, 1.7, 2.1, '#34505E', RED) + p.picture(-1, 4.6, 3.5, 1.9, 1.5, '#E8B23A', '#3F6FB5')
    for s in (-1, 1):
        out += [cyl(.07, 1.0, GOLD, (s * 1.75, 0, z), sides=8) for z in (6, 8.5, 11, 13.5)] + [ball(.1, GOLD, (s * 1.75, 1.05, z), sides=8, rings=6) for z in (6, 8.5, 11, 13.5)]
        out += [q for z in (6, 8.5, 11) for q in (rod((s * 1.75, .92, z), (s * 1.75, .72, z + 1.25), .045, RED, sides=6), rod((s * 1.75, .72, z + 1.25), (s * 1.75, .92, z + 2.5), .045, RED, sides=6))]
    return out + words('MUSEUM', 7.2, BACK - .6, 1.0, GOLD, False) + runner('#3E4A6B')


def church():
    """Tall windows in all colours, benches and an organ. The bullets are sorry."""
    out = walls(h=9.4)
    glass = ('#E0404A', '#3FA9E0', '#F2B632', '#4FBF6B', '#8E5BD0')
    for s in (-1, 1):
        for i, z in enumerate((3.5, 8.0, 12.5, 17.0)):
            out += [box(.12, 3.2, 1.5, '#5B6470', (s * HALF, 3.0, z)), cyl(.75, .12, '#5B6470', sides=16).turn(rz=90).move(s * HALF + .06, 6.2, z)]
            for a in range(3):
                for b in range(6):
                    out.append(box(.16, .46, .4, glass[(a * 2 + b + i) % 5], (s * HALF, 3.05 + b * .53, z - .45 + a * .45), glow=True))
            out += [box(.17, .34, .5, glass[i % 5], (s * HALF, 6.3, z), glow=True)]
        for z in (5.7, 10.2, 14.7):
            out += [cyl(.27, 7.2, WHITE, (s * (HALF - .3), 0, z), sides=12)]
        for z in np.arange(-2.4, 6.8, 1.35):
            out += [box(2.5, .1, .5, WOOD, (s * 3.5, .5, z), .02), box(2.5, .6, .1, WOOD, (s * 3.5, .58, z - .26), .02), box(.12, 1.15, .62, WOOD, (s * 2.25, 0, z - .06), .03), box(.12, 1.15, .62, WOOD, (s * 4.75, 0, z - .06), .03)]
        # Organ pipes on both sides of the door, and candles.
        out += [box(2.7, 2.2, .8, WOOD, (s * 4.0, 0, BACK - .9), .04)]
        for i in range(8):
            h = 3.2 + 2.4 * abs(math.sin(i * .55 + .5))
            out += [cyl(.14, h, GOLD, (s * (2.85 + i * .33), 2.2, BACK - .8), sides=10), box(.1, .2, .05, INK, (s * (2.85 + i * .33), 2.5, BACK - .95))]
        for x, z in ((1.9, 15.6), (4.6, 10.0)):
            out += [cyl(.05, 1.5, GOLD, (s * x, 0, z), sides=8), cyl(.25, .06, GOLD, (s * x, 0, z), sides=12), cyl(.07, .35, WHITE, (s * x, 1.5, z), sides=8), ball(.09, AMBER, (s * x, 1.98, z), sides=8, rings=6, glow=True)]
    for a in np.linspace(0, 2 * math.pi, 12, False):
        out += [ball(.3, glass[int(a * 2) % 5], (math.sin(a) * .95, 8.1 + math.cos(a) * .95, BACK - .5), sides=10, rings=6, glow=True).scale(1, 1, .3, about=(0, 8, BACK - .5))]
    return out + [ring(1.4, .1, GOLD, (0, 0, 0), sides=24).turn(rx=90).move(0, 8.1, BACK - .5), ball(.5, AMBER, (0, 8.1, BACK - .5), sides=12, rings=8, glow=True).scale(1, 1, .3, about=(0, 8, BACK - .5))] + runner(DARKRED)


def biplane():
    """Nose to -z, on its wheels."""
    r, c = RED, WHITE
    body = [lathe([(.42, 0), (.62, .3), (.66, 1.6), (.45, 3.4), (.16, 5.0)], r, sides=14).turn(rx=90).move(0, 1.55, -1.3), cyl(.44, .3, INK, sides=14).turn(rx=90).move(0, 1.55, -1.5), cyl(.12, .35, GOLD, top=.02, sides=10).turn(rx=-90).move(0, 1.55, -1.5)]
    body += [box(.17, 2.4, .06, WOOD, (0, -1.2, 0), .02).turn(rz=62).move(0, 1.55, -1.72), box(8.6, .13, 1.35, c, (0, 2.95, -.3), .05), box(7.8, .13, 1.25, c, (0, 1.05, -.1), .05)]
    for s in (-1, 1):
        body += [box(1.5, .15, 1.37, r, (s * 3.3, 2.94, -.3), .05), *[rod((s * x, 1.15, z), (s * x, 2.98, z - .15), .045, WOOD, sides=6) for x in (1.2, 3.3) for z in (-.5, .35)], rod((s * 1.2, 1.2, -.1), (s * 3.3, 2.95, -.25), .015, STEEL, sides=4), rod((s * 1.2, 2.9, -.1), (s * 3.3, 1.2, -.1), .015, STEEL, sides=4)]
        body += [cyl(.42, .16, INK, sides=16).turn(rz=90).move(s * .85 + .08, .42, -.5), cyl(.2, .2, GOLD, sides=12).turn(rz=90).move(s * .85 + .1, .42, -.5), rod((s * .35, 1.15, -.3), (s * .85, .42, -.5), .06, INK), slab([(0, 0), (1.35, .1), (1.35, .6), (0, .9)] if s > 0 else [(0, 0), (0, .9), (-1.35, .6), (-1.35, .1)], .08, c).turn(rx=90).move(0, 1.75, 2.7)]
    return body + [slab([(0, 0), (1.0, 0), (1.0, 1.15), (.45, 1.15)], .08, c).turn(ry=-90).move(0, 1.7, 2.65), ball(.27, '#FFB45A', (0, 2.42, .85), sides=10, rings=8), cyl(.28, .12, WOOD, (0, 2.5, .85), sides=12), slab([(-.3, 0), (.3, 0), (.24, .3), (-.24, .3)], .04, GLASS).turn(rx=-20).move(0, 2.15, .3)]


def hangar():
    """Round roof, open towards Jimmy; he runs through it. The front is at z = 0."""
    r, out = 6.6, []
    for z in (0, 2.4, 4.8):
        out += arch(z, r, 1.6, .4, .4) + [box(.4, 1.7, .4, WHITE, (s * r, 0, z)) for s in (-1, 1)]
    n = 16
    pts = [(math.cos(a) * (r + .25), 1.6 + math.sin(a) * (r + .25)) for a in np.linspace(0, math.pi, n)]
    v = [(x, y, z) for z in (.1, 4.7) for x, y in pts] + [(x * .985, y * .985, z) for z in (.1, 4.7) for x, y in pts]
    f = [(i, i + n, i + n + 1, i + 1) for i in range(n - 1)] + [(i + 2 * n + 1, i + 3 * n + 1, i + 3 * n, i + 2 * n) for i in range(n - 1)] + [(i + 1, i + 1 + 2 * n, i + 2 * n, i) for i in range(n - 1)]
    out += [Part(v, f, WHITE, 40)]
    out += [box(2.3, .9, .1, RED, (0, 6.1, -.25), .02)] + [slab([(a * .34, b * .34) for a, b in star(1, .45)], .06, GOLD, (x, 6.55, -.33)) for x in (-.7, 0, .7)]
    return out + [box(.3, 1.7, 4.8, WHITE, (s * (r + .1), 0, 2.4)) for s in (-1, 1)]


def windsock():
    out = [cyl(.12, 6, WHITE, sides=10), ball(.16, RED, (0, 6.05, 0), sides=8)]
    return out + [cyl(.42 - i * .06, .5, RED if i % 2 == 0 else WHITE, top=.36 - i * .06, sides=12).turn(rz=-82).move(.1 + i * .5, 5.75 + i * -.07, 0) for i in range(4)]


def ferris_wheel():
    """Turns in the game: its origin is the axle."""
    r, out = 5.6, []
    for z in (-.7, .7):
        out += [ring(r, .11, WHITE, sides=32).turn(rx=90).move(0, 0, z), ring(r * .55, .07, WHITE, sides=24).turn(rx=90).move(0, 0, z)]
        for i in range(10):
            a = i * math.pi / 5
            out.append(rod((0, 0, z), (math.sin(a) * r, math.cos(a) * r, z), .07, WHITE, sides=6))
    for i in range(10):
        a = i * math.pi / 5
        x, y, c = math.sin(a) * r, math.cos(a) * r, (RED, GOLD, '#3F6FB5', GREEN, PINK)[i % 5]
        out += [ball(.17, AMBER, (math.sin(a + .314) * r, math.cos(a + .314) * r, -.85), sides=8, rings=5, glow=True), ball(.62, c, (x, y, 0), sides=14, rings=9), ring(.63, .05, WHITE, (x, y, 0), sides=14)]
    return out + [cyl(.5, 2.0, GOLD, sides=16).turn(rx=90).move(0, 0, -1)]


def ferris_stand():
    return [rod((s * 3.0, 0, z), (0, 7.4, z), .22, WHITE, sides=8) for s in (-1, 1) for z in (-1.3, 1.3)] + [box(7.5, .4, 4, WHITE, (0, 0, 0), .05)]


def stall():
    """A shooting gallery with prizes. How fitting."""
    out = [box(3.6, 1.1, .5, WHITE, (0, 0, .9), .03), box(3.8, .12, .7, WOOD, (0, 1.1, .9), .03), box(3.6, 3.4, .15, '#3F6FB5', (0, 0, -.9))] + [cyl(.08, 3.3, WHITE, (s * 1.75, 0, z), sides=8) for s in (-1, 1) for z in (-.8, 1.0)]
    for i in range(8):
        out.append(box(.475, .1, 2.5, RED if i % 2 else WHITE, (-1.66 + i * .475, 3.3, .1)).turn(rx=14, about=(0, 3.3, .1)))
        out.append(cyl(.237, .12, RED if i % 2 else WHITE, sides=12).turn(rx=90).move(-1.66 + i * .475, 3.02, 1.32))
    for i, c in enumerate(('#FFD23C', PINK, '#FFD23C', TEAL)):
        x = -1.2 + i * .8
        out += [box(3.4, .06, .3, WOOD, (0, 1.75, -.7))] if i == 0 else []
        out += [ball(.2, c, (x, 1.98, -.65), sides=10, rings=7), ball(.13, c, (x, 2.24, -.55), sides=10, rings=7), box(.12, .04, .1, '#FF8A2A', (x, 2.2, -.42))]
    return [q.turn(ry=180) for q in out]


def bowling():
    """Shiny lanes on both sides, and the biggest pin in town."""
    out = walls('#FFFFFF', 7.2)
    def pin(x, z, k, y=0.0):
        return [lathe([(.1, 0), (.19, .3), (.2, .45), (.1, .8), (.085, .92), (.125, 1.08), (.1, 1.2), (.001, 1.26)], WHITE, sides=14).scale(k).move(x, y, z), ring(.092, .02, RED, (0, .86, 0), sides=14).scale(k).move(x, y, z), ring(.1, .018, RED, (0, .8, 0), sides=14).scale(k).move(x, y, z)]
    for s in (-1, 1):
        out += [box(1.35, .06, 15.5, '#D9A86C', (s * x, 0, 6.6)) for x in (2.55, 4.55)] + [box(.42, .05, 15.5, '#5B6470', (s * x, 0, 6.6)) for x in (1.65, 3.55, 5.45)]
        out += [slab([(-.12, 0), (.12, 0), (0, .5)], .02, RED).turn(rx=90).move(s * x + a, .075, 3) for x in (2.55, 4.55) for a in (-.4, 0, .4)]
        for x in (2.55, 4.55):
            out += [q for i, (a, b) in enumerate(((0, 0), (-.2, .35), (.2, .35), (-.4, .7), (0, .7), (.4, .7))) for q in pin(s * x + a, 12.8 + b, .75, .05)]
        out += [box(4.0, 1.6, .4, '#2B2F55', (s * 3.7, 1.7, 14.4), .05)] + [slab([(a * .4, b * .4) for a, b in star(1, .45)], .08, c, (s * x, 2.5, 14.15), glow=True) for x, c in ((2.4, AMBER), (3.7, PINK), (5.0, TEAL))]
        for i, c in enumerate((RED, '#3F6FB5', GREEN, INK)):
            out += [ball(.24, c, (s * (HALF - .45), .95, -1.6 + i * .55), sides=14, rings=9)]
        out += [box(.7, .75, 2.4, WHITE, (s * (HALF - .45), 0, -.8), .05)]
        out += [box(.1, .14, 17, c, (s * (HALF - .06), y, 6), glow=True) for y, c in ((4.4, PINK), (4.75, TEAL))]
        out += pin(s * 3.9, 17.4, 3.4)
    return out + words("BOWL", 5.95, BACK - .55, .95, PINK) + [box(2.4, .03, LONG, '#3A3E6B', (0, 0, (BACK - 3.6) / 2))]


p.STROKES['W'] = [(0, 1), (.14, 0), (.32, .6), (.5, 0), (.64, 1)]
p.STROKES['L'] = [(0, 1), (0, 0), (.5, 0)]


def gold_pile(rows):
    out = []
    for j in range(rows):
        for i in range(rows - j):
            for k in range(2):
                out.append(slab([(-.17, 0), (.17, 0), (.12, .15), (-.12, .15)], .62, GOLD if (i + k) % 2 else '#F6CB57', ((i - (rows - j - 1) / 2) * .37, j * .155, k * .66 - .33)))
    return out


def bank():
    """The vault stands open. Jimmy only wants a page, really."""
    out = walls(h=8.6)
    for s in (-1, 1):
        for z in (0.2, 5.4, 15.8):
            out += pillar(s * 5.1, z, 8.2, .38, WHITE, GOLD)
        # Counters with a brass grille.
        out += [box(1.1, 1.25, 3.6, WOOD, (s * 5.0, 0, 9.6), .03), box(1.25, .1, 3.8, WHITE, (s * 5.0, 1.25, 9.6), .02), box(.08, .1, 3.6, GOLD, (s * 4.7, 2.7, 9.6))] + [cyl(.03, 1.4, GOLD, (s * 4.7, 1.3, z), sides=6) for z in np.linspace(7.9, 11.3, 12)]
        out += [box(.05, .8, .9, AMBER, (s * (HALF - .02), 4.2, z), glow=True) for z in (7.4, 9.6, 11.8)]
        out += [q.move(s * 3.95, 0, 14.2) for q in gold_pile(5 if s > 0 else 4)]
        out += [lathe([(.28, 0), (.4, .2), (.34, .55), (.12, .72), (.2, .82)], '#D8C08A', (s * x, 0, z), sides=12) for x, z in ((3.0, 13.3), (4.9, 13.0), (2.9, 15.3))]
    # The round door, swung open to the right.
    z = BACK - .55
    out += [ring(3.15, .36, STEEL, sides=40).turn(rx=90).move(0, 3.35, z), ring(3.5, .13, GOLD, sides=40).turn(rx=90).move(0, 3.35, z - .1)] + [cyl(.13, .2, GOLD, sides=8).turn(rx=-90).move(math.sin(a) * 3.15, 3.35 + math.cos(a) * 3.15, z - .3) for a in np.linspace(0, 2 * math.pi, 16, False)]
    d = [cyl(2.6, .6, STEEL, sides=36).turn(rx=90), cyl(2.2, .7, '#C9D1DB', sides=36).turn(rx=90).move(0, 0, -.05), cyl(.3, 1.0, GOLD, sides=14).turn(rx=90).move(0, 0, -.35), ring(.95, .09, GOLD, sides=24).turn(rx=90).move(0, 0, -.3)]
    d += [rod((0, 0, -.3), (math.sin(a) * 1.15, math.cos(a) * 1.15, -.3), .06, GOLD) for a in np.linspace(0, 2 * math.pi, 6, False)] + [cyl(.16, .5, GOLD, sides=10).turn(rx=90).turn(ry=0).move(math.sin(a) * 2.35, math.cos(a) * 2.35, .1) for a in np.linspace(0, 2 * math.pi, 12, False)]
    out += [q.scale(.84).turn(ry=58).move(4.35, 3.35, z - 1.5) for q in d]
    return out + words('BANK', 7.3, z - .2, .95, GOLD, False) + runner('#2F5D50')


def cinema():
    out = front('CINEMA', PINK)
    # The big sign over the door with a frame of bulbs, and a stripe of film.
    out += [box(6.4, .9, 1.7, INK, (0, 6.5, -1.0), .05), box(6.0, .62, .06, '#FFF1B8', (0, 6.64, -1.88), glow=True)] + [box(w, .22, .05, INK, (x, 6.84, -1.92)) for x, w in ((-2.2, .9), (-1.1, .8), (.1, 1.1), (1.2, .5), (2.1, .9))]
    out += [ball(.1, AMBER, (x, y, -1.9), sides=6, rings=5, glow=True) for y in (6.45, 7.45) for x in np.linspace(-3.1, 3.1, 14)]
    for s in (-1, 1):
        reel = [cyl(1.15, .3, STEEL, sides=26).turn(rx=90), cyl(.2, .4, INK, sides=12).turn(rx=90).move(0, 0, -.05)] + [cyl(.27, .34, INK, sides=12).turn(rx=90).move(math.sin(a) * .68, math.cos(a) * .68, -.02) for a in np.linspace(0, 2 * math.pi, 5, False)]
        out += [q.move(s * 6.2, 10.7, .1) for q in reel]
    return out


def brewery():
    """Nonna's recipe, made in kettles as big as a house."""
    out = walls(h=8.8)
    def kettle(k):
        q = [cyl(1.0, .5, '#8C4A3C', sides=20), lathe([(.95, .5), (1.25, .9), (1.3, 2.0), (1.05, 2.7), (.45, 3.2), (.24, 3.5), (.2, 5.2)], COPPER, sides=22)] + [ring(r_, .05, GOLD, (0, y, 0), sides=22) for r_, y in ((1.27, 1.0), (1.31, 2.0), (1.07, 2.7))]
        q += [cyl(.32, .1, '#FFF6DC', sides=16).turn(rx=-90).move(0, 1.5, -1.27), ring(.32, .05, GOLD, sides=16).turn(rx=90).move(0, 1.5, -1.34), box(.04, .22, .03, RED, (0, 0, 0)).turn(rz=-40).move(0, 1.5, -1.39), box(.4, .3, .2, INK, (0, .08, -.92)), ball(.13, '#FF7A2A', (0, .2, -1.0), sides=8, rings=6, glow=True)]
        return [a.scale(k) for a in q]
    for s in (-1, 1):
        for z in (6.4, 10.4, 14.4):
            out += [q.move(s * 4.2, 0, z) for q in kettle(1.0)]
            out += [rod((s * 4.2, 5.1, z), (s * 4.2, 6.2, z), .2, COPPER, sides=10)]
        out += [rod((s * 4.2, 6.2, 4.5), (s * 4.2, 6.2, 18.6), .22, COPPER, sides=10), rod((s * 4.2, 6.2, 18.6), (s * 4.2, 1.6, 18.6), .22, COPPER, sides=10)] + [ring(.24, .06, GOLD, sides=12).turn(rx=90).move(s * 4.2, 6.2, z) for z in (5.2, 8.4, 12.4, 16.4)]
        out += [q.scale(1.35).turn(rx=0).move(s * 4.85, 0, z) for z in (-2.4, -.9, .6) for q in [lathe([(.26, 0), (.33, .22), (.355, .45), (.33, .68), (.26, .9)], '#B9804F', sides=14), ring(.345, .02, INK, (0, .28, 0), sides=14), ring(.345, .02, INK, (0, .62, 0), sides=14)]]
        out += [rod((s * 5.0, 6.9, -3), (s * 5.0, 6.9, 19), .09, STEEL), rod((s * 5.0, 7.3, -3), (s * 5.0, 7.3, 19), .09, STEEL)]
    out += [rod((-4.2, 7.4, 12.4), (4.2, 7.4, 12.4), .2, COPPER), rod((-4.2, 6.2, 12.4), (-4.2, 7.4, 12.4), .2, COPPER), rod((4.2, 6.2, 12.4), (4.2, 7.4, 12.4), .2, COPPER)]
    return out + [cyl(1.0, .2, GOLD, sides=24).turn(rx=-90).move(0, 7.7, BACK - .45), cyl(.85, .24, '#2F5D50', sides=24).turn(rx=-90).move(0, 7.7, BACK - .43), slab([(a * .6, b * .6) for a, b in star(1, .45)], .1, GOLD, (0, 7.7, BACK - .72))] + [box(2.6, .03, LONG, '#AEB9C5', (0, 0, (BACK - 3.6) / 2))]


def plant(kind, k, seed=0):
    rng = np.random.default_rng(seed)
    out = [cyl(.42, .6, '#C46A45', top=.55, sides=14), ring(.55, .06, '#C46A45', (0, .58, 0), sides=14)]
    if kind == 'palm':
        out += [cyl(.16, 2.6, WOOD, (0, .5, 0), top=.11, sides=9)]
        for i in range(9):
            a = i * 2.4
            mid, end = (math.sin(a) * .9, 3.5 + rng.uniform(-.1, .2), math.cos(a) * .9), (math.sin(a) * 1.7, 2.7 + rng.uniform(-.2, .3), math.cos(a) * 1.7)
            out += [rod((0, 3.05, 0), mid, .05, LEAF, r2=.2, sides=5), rod(mid, end, .2, (LEAF, GREEN)[i % 2], r2=.01, sides=5)]
    elif kind == 'cactus':
        out += [cyl(.3, 2.0, GREEN, (0, .55, 0), sides=12), ball(.3, GREEN, (0, 2.55, 0), sides=12), ball(.14, PINK, (0, 2.88, 0), sides=8)]
        for s, y in ((-1, 1.2), (1, 1.6)):
            out += [rod((0, y, 0), (s * .6, y, 0), .17, GREEN), ball(.17, GREEN, (s * .6, y, 0), sides=9), rod((s * .6, y, 0), (s * .6, y + .7, 0), .17, GREEN), ball(.17, GREEN, (s * .6, y + .7, 0), sides=9)]
    else:
        for i in range(9):
            a, h, w = i * 2.4, 1.3 + rng.uniform(0, .9), .2 + .07 * (i % 4)
            c = (math.sin(a) * w * 2, h, math.cos(a) * w * 2)
            out += [rod((0, .5, 0), c, .035, GREEN, sides=5), ball(.2, (PINK, RED, GOLD, WHITE)[(i + seed) % 4], c, sides=9, rings=6).scale(1, .6, 1, about=c), ball(.08, AMBER, (c[0], c[1] + .1, c[2]), sides=7, rings=5)]
    return [q.scale(k) for q in out]


def greenhouse():
    """A palace of glass, full of plants that nobody has fed for days."""
    out = []
    for z in (-1, 3, 7, 11, 15, 19):
        out += arch(z, HALF + .1, 3.6, .2, .24) + [box(.24, 3.7, .24, WHITE, (s * (HALF + .1), 0, z)) for s in (-1, 1)]
    for a in (22, 45, 68, 90, 112, 135, 158):
        out += [box(.1, .1, 22, WHITE, (math.cos(math.radians(a)) * (HALF + .12), 3.6 + math.sin(math.radians(a)) * (HALF + .12), 9))]
    side = HALF + .2 - DOOR / 2
    out += [box(side, 3.8, .3, WHITE, (s * (DOOR / 2 + side / 2), 0, BACK)) for s in (-1, 1)]
    for s in (-1, 1):
        out += [box(.3, .9, 23.4, WHITE, (s * (HALF + .15), 0, 8.2)), *[box(.1, .08, 23, WHITE, (s * (HALF + .12), y, 8.2)) for y in (2.0, 3.1)], *[box(.06, 2.4, 3.6, GLASS, (s * (HALF + .2), 1.0, z)) for z in (1, 9, 17)]]
        rows = (('palm', 4.6, 1.15), ('flowers', 7.2, 1.0), ('cactus', 9.2, 1.0), ('flowers', 11.4, 1.15), ('palm', 13.6, 1.3), ('cactus', 16.2, 1.25), ('palm', 18.2, 1.1)) if s < 0 else (('cactus', 4.4, 1.0), ('palm', 6.8, 1.25), ('flowers', 9.6, 1.1), ('palm', 12.0, 1.1), ('flowers', 14.6, 1.2), ('palm', 17.0, 1.35))
        for i, (kind, z, k) in enumerate(rows):
            out += [q.move(s * (4.55 if kind != 'palm' else 4.75), 0, z) for q in plant(kind, k, i + (s > 0) * 7)]
    # A wreath of flowers over the way out.
    return out + [ring(1.5, .14, GREEN, sides=26).turn(rx=90).move(0, 6.6, BACK)] + [ball(.27, (PINK, GOLD, RED, WHITE)[i % 4], (math.sin(a) * 1.5, 6.6 + math.cos(a) * 1.5, BACK - .15), sides=9, rings=6) for i, a in enumerate(np.linspace(0, 2 * math.pi, 14, False))] + [box(2.6, .03, LONG, '#E9D9B4', (0, 0, (BACK - 3.6) / 2))]


PLACES = dict(circus_hall=circus, museum_hall=museum, church_hall=church, biplane=biplane, hangar=hangar, windsock=windsock, ferris_wheel=ferris_wheel, ferris_stand=ferris_stand, stall=stall, bowling_hall=bowling, bank_hall=bank,
              cinema_front=cinema, brewery_hall=brewery, green_hall=greenhouse)
