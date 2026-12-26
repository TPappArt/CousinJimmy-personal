"""The speakeasy, the scenery of the new jobs and the new guns.

Run `python3 bar_props.py` to write Assets/Resources/Models/Props.
`python3 bar_props.py hideout out.png` renders the home screen as the game camera sees it,
`python3 bar_props.py props out.png` renders everything else (both need `pip install bpy`).
Origin is on the floor, front faces +z. Guns point along +z with the grip at the origin.
"""
import math
import sys

import numpy as np

from kit import ball, box, cyl, lathe, ring, rod, save, slab

WOOD, WOOD2, OAK, INK, RED = '#8A5236', '#5E3722', '#B9804F', '#262A33', '#C9393B'
BRICK, BRICK2, BRASS, STEEL, IRON = '#8C4A3C', '#7A3E33', '#D9A441', '#AEB9C5', '#5B6470'
CREAM, GREEN, COPPER, GLASS, GOLD = '#F4EBD6', '#2F7D5B', '#C9713D', '#9FD8C8', '#F2B632'
WHITE_ = '#FFFFFF'
PINK, AMBER, TEAL = '#FF5FB2', '#FFC85A', '#5FE8FF'


def bottle(c, at=(0, 0, 0), h=.34):
    x, y, z = at
    return [cyl(.06, h * .62, c, at, sides=8), cyl(.055, h * .14, c, (x, y + h * .62, z), top=.022, sides=8),
            cyl(.022, h * .24, c, (x, y + h * .76, z), sides=6), box(.085, h * .24, .03, CREAM, (x, y + h * .2, z + .048))]


def glass(at):
    return [cyl(.035, .1, GLASS, at, top=.045, sides=8)]


# --- the room. Jimmy stands on the origin; the camera looks from the front left. ---
W, BACK, FRONT, H = 6.0, -6.6, 6.4, 7.0


def wall(length, seed):
    """A brick wall along x, front on z = 0, with dark wood panels at the bottom."""
    rng = np.random.default_rng(seed)
    out = [box(length, H, .3, BRICK, (0, 0, -.15)), box(length, 1.15, .06, WOOD2, (0, 0, .03)), box(length, .09, .14, WOOD, (0, 1.15, .05), .02), box(length, .16, .1, WOOD, (0, 0, .06), .02), box(length, .2, .16, WOOD2, (0, H - .2, .05), .03)]
    out += [box(.07, .95, .03, WOOD, (x, .17, .07)) for x in np.arange(-length / 2 + .4, length / 2 - .2, .8)]
    for _ in range(int(length * 12)):
        x, row = rng.uniform(-length / 2 + .4, length / 2 - .4), rng.integers(0, 26)
        out.append(box(.38, .15, .025, BRICK2 if rng.random() < .6 else '#A05A48', (x, 1.35 + row * .205, .012)))
    return out


def room():
    out = [box(W * 2, .012, FRONT - BACK, WOOD2, (0, 0, (FRONT + BACK) / 2))]
    xs = np.arange(-W + .3, W, .6)
    out += [box(.57, .012, FRONT - BACK, OAK if i % 3 == 1 else '#A87148' if i % 3 else '#9A633D', (x, .012, (FRONT + BACK) / 2)) for i, x in enumerate(xs)]
    out += [p.move(0, 0, BACK) for p in wall(W * 2, 1)]
    out += [p.turn(ry=-90).move(W, 0, (FRONT + BACK) / 2) for p in wall(FRONT - BACK, 2)]
    out += [p.turn(ry=90).move(-W, 0, (FRONT + BACK) / 2) for p in wall(FRONT - BACK, 3)]
    out += [box(W * 2, .1, FRONT - BACK, '#3B2318', (0, H, (FRONT + BACK) / 2))] + [box(W * 2, .28, .3, WOOD2, (0, H - .28, z)) for z in np.arange(BACK + 1, FRONT, 2.2)]
    # A round rug under Jimmy.
    out += [cyl(1.75, .012, '#8E2436', (0, .024, 0), sides=32), cyl(1.55, .012, GOLD, (0, .03, 0), sides=32), cyl(1.47, .012, '#A52D42', (0, .036, 0), sides=32)]
    return out


def bar_counter():
    n = 5.0
    out = [box(n, 1.05, .6, WOOD2, bevel=.02), box(n + .2, .09, .85, WOOD, (0, 1.05, .06), .03), rod((-n / 2, .2, .42), (n / 2, .2, .42), .035, BRASS)]
    out += [box(.62, .66, .04, WOOD, (x, .28, .3), .015) for x in np.linspace(-n / 2 + .5, n / 2 - .5, 6)]
    out += [cyl(.03, .2, BRASS, (x, 0, .42), sides=6) for x in np.linspace(-n / 2 + .1, n / 2 - .1, 5)]
    # Taps, glasses, a tray and an ice bucket.
    out += [box(.5, .34, .1, BRASS, (.3, 1.14, 0), .03), *[p for x in (.15, .3, .45) for p in (rod((x, 1.36, .05), (x, 1.36, .16), .018, STEEL), cyl(.022, .14, RED, (x, 1.46, .02), sides=6))]]
    for x, z in ((-1.5, .2), (-1.32, .26), (1.3, .2), (1.5, .28), (1.68, .18)):
        out += glass((x, 1.14, z))
    out += [cyl(.13, .2, STEEL, (2.0, 1.14, .1), top=.16, sides=14)] + bottle(GREEN, (2.0, 1.2, .1))
    out += bottle('#B5532E', (-1.9, 1.14, .1), .38) + bottle('#3D6EA8', (-2.1, 1.14, .16), .3)
    return out


def bottle_shelf():
    out = [box(4.6, 2.35, .08, WOOD2, (0, 0, -.12)), box(4.8, .12, .5, WOOD, (0, 2.35, .05), .03)]
    out += [box(.12, 2.35, .42, WOOD, (x, 0, .06), .02) for x in (-2.3, -.77, .77, 2.3)]
    cs = ['#B5532E', GREEN, '#D9A441', '#3D6EA8', '#7B3F8C', '#C9393B', '#E8DDC0']
    for j, y in enumerate((0, .78, 1.56)):
        out += [box(4.6, .07, .42, WOOD, (0, y, .06), .015)]
        for i in range(17):
            x = -2.12 + i * .265
            if min(abs(x - k) for k in (-.77, .77)) > .1:
                out += bottle(cs[(i * 3 + j * 2) % 7], (x, y + .07, .06), .34 + .1 * ((i * 7 + j) % 3) / 2)
    return out


def stool():
    return [cyl(.2, .05, IRON, sides=14), cyl(.035, .68, BRASS, sides=8), ring(.16, .015, BRASS, (0, .26, 0)), cyl(.21, .1, RED, (0, .68, 0), sides=16), cyl(.215, .03, BRASS, (0, .67, 0), sides=16)]


def barrel(body=OAK, hoop=IRON, scale=1.0):
    pts = [(.26, 0), (.33, .22), (.355, .45), (.33, .68), (.26, .9)]
    out = [lathe(pts, body, sides=16, smooth=30)]
    out += [lathe([(r + .008, y), (r2 + .008, y + .06)], hoop, sides=16, cap=False) for r, r2, y in ((.268, .282, .04), (.335, .343, .26), (.343, .335, .58), (.282, .268, .8))]
    out += [cyl(.23, .012, WOOD, (0, .895, 0), sides=16), cyl(.035, .03, WOOD2, (.08, .9, 0), sides=8)]
    return [p.scale(scale) for p in out]


def barrel_stack():
    def lying(x, y, z):
        return [p.turn(rx=90).move(x, y + .36, z - .45) for p in barrel()]
    out = lying(-.75, .08, 0) + lying(0, .08, 0) + lying(.75, .08, 0) + lying(-.37, .73, 0) + lying(.38, .73, 0) + lying(0, 1.38, 0)
    return out + [box(2.4, .08, .12, WOOD2, (0, 0, z)) for z in (-.3, .3)] + [box(.12, .2, .7, WOOD2, (x, 0, 0)) for x in (-1.17, 1.17)]


def still():
    """The bootleg still: a copper pot, a coil and a keg that catches the gin."""
    out = [cyl(.5, .35, BRICK, sides=12), box(.34, .22, .2, INK, (0, .04, .42)), ball(.08, '#FF8A3C', (-.05, .1, .5), glow=True), ball(.06, AMBER, (.07, .09, .51), glow=True)]
    out += [lathe([(.42, .35), (.52, .5), (.55, .85), (.46, 1.15), (.2, 1.38), (.13, 1.5), (.16, 1.62), (.1, 1.72)], COPPER, sides=18), ring(.55, .02, BRASS, (0, .86, 0), sides=18), ring(.47, .018, BRASS, (0, 1.13, 0), sides=18)]
    pts = [(0, 1.7, 0), (.12, 1.86, 0), (.4, 1.9, 0), (.85, 1.7, 0), (1.05, 1.45, 0)]
    out += [rod(a, b, .04, COPPER) for a, b in zip(pts, pts[1:])]
    coil = [(1.05 + .2 * math.cos(t), 1.45 - t * .045, .2 * math.sin(t)) for t in np.linspace(0, 6 * math.pi, 40)]
    out += [rod(a, b, .025, COPPER, sides=5) for a, b in zip(coil, coil[1:])]
    out += [p.move(1.05, 0, .1) for p in barrel(scale=.62)]
    return out + [cyl(.09, .025, CREAM, sides=14).turn(rx=90).move(.0, .95, .54), rod((0, .95, .57), (.05, 1.0, .57), .008, RED, sides=4)]


def piano():
    out = [box(1.7, 1.25, .5, '#3A2219', (0, 0, -.1), .03), box(1.8, .06, .6, '#4A2C20', (0, 1.25, -.08), .02), box(1.7, .09, .36, '#3A2219', (0, .68, .3), .02), box(1.5, .025, .2, CREAM, (0, .77, .34))]
    out += [box(.035, .03, .12, INK, (-.7 + i * .1, .79, .3)) for i in range(15) if i % 7 not in (2, 6)]
    out += [box(.09, .68, .09, '#4A2C20', (x, 0, .42), .015) for x in (-.78, .78)] + [box(.5, .34, .02, CREAM, (0, .9, .17)).turn(rx=-10, about=(0, .9, .17))]
    return out + [cyl(.045, .16, CREAM, (.65, 1.31, 0), sides=8), ball(.03, AMBER, (.65, 1.5, 0), sides=6, rings=5, glow=True), *glass((-.6, 1.31, 0))] + [p.move(0, 0, .95) for p in stool()]


def lamp():
    """Hangs from its origin."""
    return [rod((0, 2, 0), (0, -1.25, 0), .012, INK, sides=6), lathe([(.42, -1.55), (.4, -1.5), (.1, -1.28), (.05, -1.2)], GREEN, sides=18, cap=False), lathe([(.05, -1.21), (.1, -1.29), (.39, -1.51), (.41, -1.555)][::-1], CREAM, sides=18, cap=False), ball(.11, '#FFE9A0', (0, -1.47, 0), sides=10, rings=6, glow=True)]


LETTERS = {'J': [(.0, .3), (.1, .06), (.3, 0), (.48, .1), (.5, 1), (.25, 1)], 'I': [(.1, 0), (.1, 1)], 'M': [(0, 0), (.08, 1), (.35, .35), (.62, 1), (.7, 0)], 'Y': [(0, 1), (.28, .5), (.56, 1), (.28, .5), (.28, 0)], "'": [(.05, 1.05), (0, .8)], 'S': [(.48, .86), (.3, 1), (.08, .92), (.04, .7), (.25, .54), (.46, .36), (.42, .1), (.2, 0), (0, .14)]}
WIDE = {'J': .66, 'I': .36, 'M': .88, 'Y': .68, "'": .2, 'S': .6}


def sign():
    word = "JIMMY'S"
    total = sum(WIDE[c] for c in word)
    out, x = [box(total + .5, 1.5, .08, INK, (0, 0, -.06), .03)], -total / 2 + .05
    for c in word:
        # Seen from the front, +x is on the left.
        p = [(-x - a, .25 + b) for a, b in LETTERS[c]]
        out += [rod((*a, .05), (*b, .05), .042, PINK, glow=True) for a, b in zip(p, p[1:])]
        out += [ball(.042, PINK, (*a, .05), sides=8, rings=5, glow=True) for a in p]
        x += WIDE[c]
    w = total / 2 + .16
    edge = [(-w, .08), (w, .08), (w, 1.42), (-w, 1.42), (-w, .08)]
    return out + [rod((*a, .03), (*b, .03), .025, TEAL, glow=True) for a, b in zip(edge, edge[1:])]


def table():
    out = [cyl(.28, .05, IRON, sides=14), cyl(.05, .72, IRON, sides=8), cyl(.52, .05, WOOD, (0, .72, 0), sides=20), cyl(.44, .012, GREEN, (0, .77, 0), sides=20)]
    out += [box(.1, .006, .15, CREAM, (x, .782, z)).turn(ry=q, about=(x, 0, z)) for x, z, q in ((-.1, .1, 20), (.02, .14, -10), (.13, .05, 40), (-.16, -.12, 70))]
    out += [cyl(.045, h, c, (x, .782, z), sides=10) for x, z, h, c in ((.2, -.15, .06, RED), (.1, -.22, .04, CREAM), (.24, -.05, .03, '#3D6EA8'))]
    return out + bottle('#B5532E', (-.02, .78, -.12), .3)


def job_board():
    out = [box(2.0, 1.35, .08, WOOD, bevel=.02), box(1.84, 1.19, .03, '#C79A62', (0, .08, .04))]
    notes = ((-.62, .85, CREAM, 6), (-.1, .9, '#F2D98A', -5), (.5, .82, CREAM, 3), (-.55, .3, '#F2D98A', -8), (.05, .28, CREAM, 4), (.6, .26, '#E8B0A0', -4))
    for x, y, c, q in notes:
        out += [box(.38, .4, .012, c, (x, y - .08, .065)).turn(rz=q, about=(x, y, 0)), ball(.03, RED, (x, y + .28, .09), sides=8, rings=5)]
    return out + [rod((x1, y1 + .28, .09), (x2, y2 + .28, .09), .007, RED, sides=4) for (x1, y1, *_), (x2, y2, *_) in zip(notes, notes[1:])]


def gun_rack():
    out = [box(1.9, 1.35, .1, WOOD2, bevel=.03), box(1.76, 1.21, .02, '#7A1F30', (0, .07, .05))]
    for i, g in enumerate((sawed_off, rifle, grease_gun)):
        out += [p.turn(ry=90).scale(1.5).move(-.45, .25 + i * .4, .13) for p in g()]
        out += [box(.05, .14, .12, BRASS, (x, .22 + i * .4, .1)) for x in (-.6, .35)]
    return out


# --- scenery and targets of the jobs ---

def powder_keg():
    out = barrel('#D23B36', '#3A3F4A')
    out += [slab([(-.13, 0), (.13, 0), (0, .24)], .02, GOLD, (0, .34, .355)), box(.03, .1, .01, INK, (0, .41, .37)), box(.03, .025, .01, INK, (0, .37, .37))]
    return out + [rod((.08, .92, 0), (.12, 1.05, .02), .014, CREAM, sides=5), ball(.035, AMBER, (.12, 1.07, .02), sides=6, rings=5, glow=True)]


def stash_crate():
    s = .85
    out = [box(s, .62, s * .75, OAK, bevel=.01), *[box(s + .04, .07, s * .75 + .04, WOOD, (0, y, 0)) for y in (0, .55)], *[box(.09, .62, .03, WOOD, (x, 0, s * .375 + .01)) for x in (-.38, 0, .38)]]
    out += [p for i in range(4) for k in range(2) for p in bottle(('#B5532E', GREEN)[k], (-.28 + i * .19, .42, -.14 + k * .26), .42)]
    return out + [box(.44, .2, .01, RED, (0, .2, s * .375 + .03)), box(.3, .03, .01, CREAM, (0, .285, s * .375 + .036))]


def cover_crates():
    out = []
    for x, z, h, q in ((-.52, 0, 1.0, 3), (.5, .04, 1.0, -4)):
        s = .98
        out += [p.turn(ry=q).move(x, 0, z) for p in [box(s - .03, h - .02, .8, OAK, bevel=.01), *[box(s, .1, .84, WOOD, (0, y, 0)) for y in (0, h - .1)], *[box(.1, h, .84, WOOD, (k * (s / 2 - .05), 0, 0)) for k in (-1, 1)], rod((-.36, .14, .42), (.36, h - .14, .42), .04, WOOD, sides=4)]]
    return out


def sandbags():
    out = []
    for r in range(4):
        for i in range(5 - r % 2):
            x = (i - (4 - r % 2) / 2) * .44
            out.append(ball(.25, '#C2AC7D' if (r + i) % 2 else '#AF9868', (0, 0, 0), sides=10, rings=6).scale(1, .5, .8).move(x, .13 + r * .235, 0))
    return out


def street_lamp():
    return [cyl(.17, .25, INK, sides=8, top=.1), cyl(.055, 2.7, INK, (0, .25, 0), sides=8), ring(.09, .025, INK, (0, 1.4, 0)), box(.26, .05, .26, INK, (0, 2.95, 0)), cyl(.11, .32, '#FFE9A0', (0, 3.0, 0), top=.15, sides=6, glow=True), cyl(.2, .16, INK, (0, 3.32, 0), top=.03, sides=6)]


def dock_post():
    out = [cyl(.13, 1.0, WOOD2, (x, 0, 0), sides=10) for x in (-.9, .9)] + [cyl(.15, .06, CREAM, (x, 1.0, 0), sides=10) for x in (-.9, .9)]
    p = [(-.9 + i * .225, .85 - .28 * math.sin(math.pi * i / 8), 0) for i in range(9)]
    return out + [rod(a, b, .035, '#C9A86A', sides=6) for a, b in zip(p, p[1:])]


def container(c='#2F6F8F'):
    out = [box(2.3, 2.2, 5.0, c, bevel=.03)]
    out += [box(.05, 1.9, .12, c, (s * 1.16, .15, z)) for s in (-1, 1) for z in np.arange(-2.2, 2.3, .4)]
    out += [box(.04, 1.95, .03, STEEL, (x, .12, 2.52)) for x in (-.75, -.25, .25, .75)] + [box(.02, 2.0, .02, INK, (0, .1, 2.51))]
    return out + [box(2.36, .1, 5.06, INK, (0, y, 0)) for y in (0, 2.14)]


def boxcar():
    out = [box(2.4, 2.1, 5.6, '#8E3B2E', (0, .6, 0), .03), box(2.6, .14, 5.8, '#4A2A22', (0, 2.68, 0), .04), box(2.3, .18, 5.7, INK, (0, .45, 0))]
    out += [box(.04, 2.0, .06, '#73291F', (s * 1.21, .66, z)) for s in (-1, 1) for z in np.arange(-2.6, 2.7, .37)]
    out += [box(.06, 1.7, 1.5, '#5A3A2C', (s * 1.23, .72, 0), .02) for s in (-1, 1)]
    return out + [cyl(.36, .12, IRON, sides=16).turn(rz=90).move(s * 1.05 + .06, .36, z) for s in (-1, 1) for z in (-2.0, -1.2, 1.2, 2.0)]


def rails():
    return [box(.3, .05, 1.9 * 1.05, WOOD2, (0, 0, 0)).turn(ry=90).move(0, 0, z) for z in np.arange(-4.6, 4.8, .8)] + [box(.09, .12, 9.6, STEEL, (x, .05, 0)) for x in (-.72, .72)]


def police_desk():
    out = [box(1.9, 1.05, .7, WOOD, bevel=.02), box(2.05, .08, .85, WOOD2, (0, 1.05, 0), .02), slab([(math.cos(a) * .24, math.sin(a) * .24) for a in np.linspace(0, 2 * math.pi, 6, False)], .04, GOLD, (0, .56, .37))]
    return out + [cyl(.1, .03, INK, (.6, 1.13, 0)), rod((.6, 1.15, 0), (.6, 1.5, 0), .015, BRASS), ball(.13, GREEN, (.6, 1.5, .03), sides=12, rings=5, lo=0), box(.34, .07, .26, CREAM, (-.45, 1.13, .05)), box(.2, .16, .16, INK, (.05, 1.13, 0), .03)]


def jail_bars():
    return [box(2.4, .1, .12, IRON, (0, y, 0)) for y in (0, 1.15, 2.3)] + [rod((x, 0, 0), (x, 2.35, 0), .028, IRON, sides=6) for x in np.linspace(-1.15, 1.15, 12)]


def column():
    out = [box(.85, .2, .85, CREAM, bevel=.03), lathe([(.36, .2), (.3, .32), (.27, .5), (.25, 2.7), (.32, 2.85)], '#EFE3CB', sides=16, smooth=30), box(.8, .18, .8, CREAM, (0, 2.85, 0), .03)]
    return out + [ball(.33, '#3E8E4E', (0, 3.25, 0), sides=10, rings=6)]


def hedge():
    out = [box(2.0, .75, .6, '#3A8549', (0, .12, 0), .12), box(2.1, .16, .7, CREAM, (0, 0, 0), .03)]
    return out + [ball(.055, c, (x, y, .32), sides=6, rings=4) for x, y, c in ((-.7, .55, RED), (-.3, .7, PINK), (.1, .5, RED), (.5, .68, PINK), (.8, .45, RED))]


def fountain():
    return [lathe([(1.1, 0), (1.15, .1), (1.1, .45), (1.0, .5), (.95, .3)], CREAM, sides=22, smooth=30), cyl(.96, .02, '#58BEE0', (0, .34, 0), sides=22), cyl(.14, .9, '#EFE3CB', (0, .2, 0), sides=12), lathe([(.12, 1.0), (.5, 1.18), (.52, 1.24), (.4, 1.22)], CREAM, sides=18), cyl(.4, .02, '#58BEE0', (0, 1.2, 0), sides=16), ball(.13, GOLD, (0, 1.4, 0))]


def car():
    c = '#27303F'
    out = [box(1.6, .5, 3.6, c, (0, .4, 0), .1), box(1.4, .7, 1.7, c, (0, .88, -.45), .12), box(1.42, .4, 1.2, '#A9D6E6', (0, 1.02, -.45), .03), box(1.2, .4, 1.72, '#A9D6E6', (0, 1.02, -.45), .03), box(1.1, .25, 1.1, c, (0, .85, 1.05), .08)]
    out += [box(.7, .42, .06, STEEL, (0, .5, 1.81), .02), box(1.7, .1, .12, STEEL, (0, .36, 1.88), .03)] + [ball(.13, '#FFE9A0', (x, .82, 1.72), sides=10, rings=6, glow=True) for x in (-.6, .6)]
    for s in (-1, 1):
        out += [box(.22, .08, 2.0, '#161B25', (s * .88, .38, 0), .03)]
        for z in (-1.15, 1.15):
            out += [cyl(.38, .18, INK, sides=18).turn(rz=90).move(s * .8 + .09, .38, z), cyl(.2, .2, CREAM, sides=14).turn(rz=90).move(s * .8 + .1, .38, z), box(.26, .1, .95, c, (s * .84, .74, z), .04)]
    return out


def target_mark():
    """Hovers over the marked man."""
    return [cyl(.0, .32, RED, top=.24, sides=4), ring(.3, .03, GOLD, (0, .36, 0), sides=14)]


# --- guns, along +z, grip at the origin ---

def sawed_off():
    out = [cyl(.024, .34, IRON, sides=10).turn(rx=90).move(x, .045, .06) for x in (-.024, .024)]
    return out + [box(.075, .075, .16, STEEL, (0, .005, .0), .012), box(.066, .045, .17, WOOD, (0, -.01, .16), .015), box(.055, .15, .075, WOOD, (0, -.13, -.05), .02).turn(rx=28, about=(0, 0, -.05)), box(.012, .05, .05, INK, (0, -.045, .03))]


def whisper():
    out = [box(.05, .055, .26, '#30343D', (0, .02, .06), .01), cyl(.032, .24, '#454B57', sides=12).turn(rx=90).move(0, .048, .18), cyl(.034, .02, BRASS, sides=12).turn(rx=90).move(0, .048, .18)]
    return out + [box(.046, .16, .075, '#1E2128', (0, -.125, -.025), .012).turn(rx=12, about=(0, 0, 0)), box(.012, .045, .05, INK, (0, -.03, .045))]


def rifle():
    out = [cyl(.018, .62, IRON, sides=10).turn(rx=90).move(0, .055, .16), box(.055, .07, .42, WOOD, (0, -.005, .14), .015), box(.05, .07, .2, STEEL, (0, .015, 0), .01), box(.052, .1, .32, WOOD, (0, -.075, -.24), .02).turn(rx=8, about=(0, 0, -.1))]
    out += [cyl(.03, .26, INK, sides=12).turn(rx=90).move(0, .13, -.06), cyl(.038, .04, INK, sides=12).turn(rx=90).move(0, .13, .18), rod((.03, .05, -.02), (.08, .03, -.03), .01, STEEL)]
    return out + [box(.02, .04, .03, INK, (0, .08, z)) for z in (-.01, .13)] + [box(.045, .1, .06, WOOD, (0, -.09, -.06), .015)]


def grease_gun():
    out = [cyl(.042, .3, IRON, sides=12).turn(rx=90).move(0, .045, -.08), cyl(.018, .24, STEEL, sides=10).turn(rx=90).move(0, .045, .2), cyl(.03, .05, IRON, sides=10).turn(rx=90).move(0, .045, .2)]
    out += [box(.04, .28, .06, INK, (0, -.24, .13), .008), box(.045, .15, .06, '#30343D', (0, -.12, -.02), .012).turn(rx=10)]
    return out + [rod((x, .03, -.08), (x, .0, -.34), .008, STEEL, sides=5) for x in (-.03, .03)] + [rod((-.03, 0, -.34), (.03, -.1, -.34), .008, STEEL, sides=5)]


def pineapple():
    """A short, fat grenade launcher."""
    out = [cyl(.065, .34, '#4C6B3C', sides=14).turn(rx=90).move(0, .05, .04), cyl(.075, .04, BRASS, sides=14).turn(rx=90).move(0, .05, .35), cyl(.05, .01, INK, sides=14).turn(rx=90).move(0, .05, .388)]
    out += [box(.06, .09, .2, STEEL, (0, .0, -.08), .015), box(.05, .16, .075, WOOD, (0, -.13, -.05), .018).turn(rx=16), box(.05, .08, .1, WOOD, (0, -.07, .2), .018)]
    return out + [ball(.035, GOLD, (.06, .06, -.05), sides=8, rings=5)]


# --- what tough enemies wear. The origin is the head or chest bone of a man of 1.84 m ---
def bowler():
    out = [cyl(.42, .035, '#23252C', (0, .36, 0), sides=22), cyl(.31, .09, RED, (0, .39, 0), sides=20)]
    return [p.turn(rx=-6) for p in out + [lathe([(.305, .47), (.3, .58), (.24, .68), (.12, .74), (.001, .755)], '#30343D', sides=20)]]


def steel_hat():
    """A cooking pot with a handle: the best helmet that money can steal."""
    out = [cyl(.365, .36, STEEL, (0, .3, 0), top=.35, sides=20), ring(.365, .022, IRON, (0, .31, 0), sides=20), cyl(.33, .02, IRON, (0, .655, 0), sides=20), ball(.05, INK, (0, .7, 0))]
    return out + [rod((.36, .52, 0), (.68, .56, 0), .032, INK)]


def headband():
    out = [ring(.325, .05, RED, (0, .37, 0), sides=20).scale(1, 1, 1)]
    return out + [ball(.075, RED, (0, .37, -.35)), slab([(0, 0), (.3, -.16), (.34, -.02)], .03, RED, (.02, .36, -.36)), slab([(0, 0), (.22, -.32), (.32, -.22)], .03, '#A52D2F', (.02, .34, -.38))]


def iron_vest():
    out = [box(.5, .5, .1, STEEL, (0, -.36, .2), .04), box(.5, .5, .1, STEEL, (0, -.36, -.2), .04)]
    out += [box(.09, .1, .42, IRON, (s * .19, .1, 0), .02) for s in (-1, 1)]
    return out + [ball(.028, INK, (x, y, .255), sides=6) for x in (-.2, .2) for y in (-.3, -.11, .08)] + [box(.3, .03, .02, IRON, (0, -.12, .255)), box(.3, .03, .02, IRON, (0, -.2, .255))]


def heart():
    pink = '#FF4152'
    out = [cyl(.105, .12, pink, sides=16).turn(rx=90).move(x, .2, -.06) for x in (-.09, .09)] + [slab([(-.176, .14), (-.05, .27), (.05, .27), (.176, .14), (0, -.06)], .12, pink)]
    for p in out:
        p.glow = True
    return out


def prize_target():
    """A thick bullseye with raised rings, the same from both sides. Its origin is in the middle."""
    return [cyl(r, h, c, sides=40).turn(rx=90).move(0, 0, -h / 2) for r, h, c in ((1.08, .2, '#D42A33'), (.86, .27, '#FFFFFF'), (.63, .34, '#D42A33'), (.4, .4, '#FFFFFF'), (.18, .46, '#D42A33'))]


def tied_rope():
    """From a post at the origin to somebody 1.5 m to the right, with a knot and loops at both ends."""
    rope = '#A8672E'
    out = [rod((0, 0, 0), (1.35, .05, 0), .085, rope, sides=8), ball(.17, '#7F4A1E', (.68, .03, 0), sides=10)]
    out += [ring(.27, .07, rope, (0, y, 0), sides=14) for y in (-.13, 0, .13)]
    return out + [ring(.5, .075, rope, (1.5, y, 0), sides=18) for y in (-.13, .02, .17)]


def church_bell():
    """Hangs from its origin."""
    return [lathe([(.0, -2.0), (1.15, -2.0), (1.02, -1.7), (.78, -1.0), (.66, -.5), (.4, -.22), (.0, -.18)], WHITE_, sides=24), rod((0, 0, 0), (0, -.25, 0), .09, WHITE_), ball(.2, WHITE_, (0, -2.1, 0)), rod((-1.4, 0, 0), (1.4, 0, 0), .1, WHITE_)]


def tower_roof():
    return [cyl(4.1, 6.2, WHITE_, top=.05, sides=4, smooth=0).turn(ry=45), ball(.28, WHITE_, (0, 6.3, 0)), box(.14, 1.5, .14, WHITE_, (0, 6.4, 0)), box(.8, .14, .14, WHITE_, (0, 7.3, 0))]


def sniper_bullet():
    """Flies along +z, much bigger than life."""
    return [lathe([(.052, 0), (.06, .02), (.06, .2), (.05, .3), (.03, .4), (.0, .47)], '#E0A23C', sides=18).turn(rx=90), cyl(.062, .03, '#8C5A22', sides=18).turn(rx=90).move(0, 0, .1)]


def air_ring():
    return [ring(.4, .006, '#FFFFFF', sides=28, around=4, glow=True).turn(rx=90)]


def gun_sniper():
    """The hunting rifle with everything longer, a big scope and two legs."""
    out = [cyl(.02, .95, IRON, sides=10).turn(rx=90).move(0, .055, .2), cyl(.034, .13, INK, sides=10).turn(rx=90).move(0, .055, 1.12), box(.06, .08, .46, WOOD, (0, -.01, .16), .016), box(.054, .08, .24, STEEL, (0, .015, 0), .01), box(.056, .11, .36, WOOD, (0, -.085, -.27), .02).turn(rx=8, about=(0, 0, -.1))]
    out += [cyl(.036, .34, INK, sides=14).turn(rx=90).move(0, .15, -.1), cyl(.052, .08, INK, sides=14).turn(rx=90).move(0, .15, .22), cyl(.046, .05, INK, sides=14).turn(rx=90).move(0, .15, -.14), rod((.03, .05, -.02), (.1, .03, -.04), .012, STEEL)]
    out += [rod((0, .03, .5), (s * .13, -.2, .56), .011, IRON) for s in (-1, 1)]
    return out + [box(.02, .06, .03, INK, (0, .08, z)) for z in (-.02, .13)] + [box(.045, .1, .06, WOOD, (0, -.09, -.06), .015)]


def blueprint():
    """A big blue sheet with a gun drawn on it."""
    blue, line = '#2468C8', '#EAF4FF'
    out = [box(1.3, .9, .05, blue, (0, .05, 0)), *[cyl(.075, 1.4, '#4A8BE6', sides=12).turn(rz=90).move(.7, y, 0) for y in (.05, .95)]]
    for s in (-1, 1):  # both sides, he may see the back
        out += [box(w, h, .02, line, (x, y, s * .03), glow=True) for x, y, w, h in ((.08, .56, .72, .13), (-.3, .3, .15, .3), (-.06, .4, .04, .17), (.0, .4, .16, .035), (0, .18, .9, .025), (0, .8, .9, .025))]
    return out


def slot_machine():
    out = [box(1.1, 1.9, .8, RED, (0, 0, 0), .08), box(1.2, .16, .9, BRASS, (0, .72, .02), .03), box(.9, .5, .08, CREAM, (0, 1.05, .4), .02), box(1.0, .34, .5, GOLD, (0, 1.9, 0), .1), box(.8, .16, .04, '#FFE28A', (0, 1.98, .26), glow=True)]
    out += [box(.24, .4, .05, '#FFFFFF', (x, 1.1, .44)) for x in (-.29, 0, .29)] + [ball(.085, c, (x, 1.3, .47), sides=10) for x, c in ((-.29, RED), (0, GOLD), (.29, RED))]
    return out + [rod((.6, 1.0, 0), (.72, 1.5, 0), .035, STEEL), ball(.09, RED, (.73, 1.56, 0)), box(.6, .16, .1, INK, (0, .35, .4))]


def roulette_table():
    out = [box(2.4, .16, 1.3, WOOD, (0, .84, 0), .05), box(2.2, .03, 1.1, GREEN, (0, 1.0, 0)), *[cyl(.08, .84, WOOD2, (x, 0, z), sides=8) for x in (-1, 1) for z in (-.5, .5)]]
    out += [cyl(.46, .1, WOOD2, (-.55, 1.02, 0), sides=22), cyl(.4, .05, BRASS, (-.55, 1.09, 0), sides=22), cyl(.08, .16, GOLD, (-.55, 1.1, 0), sides=10)]
    out += [box(.09, .03, .09, RED if i % 2 else INK, (-.55 + .3 * math.cos(a), 1.13, .3 * math.sin(a))) for i, a in enumerate(np.linspace(0, 2 * math.pi, 12, False))]
    return out + [box(.18, .015, .22, RED if (i + j) % 2 else INK, (.1 + i * .24, 1.03, -.28 + j * .28)) for i in range(4) for j in range(3)] + [cyl(.07, .1, c, (x, 1.03, .45), sides=10) for x, c in ((.2, GOLD), (.4, RED), (.85, CREAM))]


WEAR = dict(hat_bowler=bowler, hat_steel=steel_hat, headband=headband, iron_vest=iron_vest, heart=heart, blueprint=blueprint)
GUNS = dict(gun_sawed_off=sawed_off, gun_whisper=whisper, gun_rifle=rifle, gun_grease=grease_gun, gun_pineapple=pineapple)
SCENERY = dict(powder_keg=powder_keg, stash_crate=stash_crate, cover_crates=cover_crates, sandbags=sandbags, street_lamp=street_lamp, dock_post=dock_post, container=container, prize_target=prize_target, tied_rope=tied_rope, church_bell=church_bell, tower_roof=tower_roof, sniper_bullet=sniper_bullet, air_ring=air_ring, gun_sniper=gun_sniper, boxcar=boxcar, rails=rails,
               police_desk=police_desk, jail_bars=jail_bars, column=column, hedge=hedge, fountain=fountain, car=car, slot_machine=slot_machine, roulette_table=roulette_table, target_mark=target_mark)
BAR = dict(bar_room=room, bar_counter=bar_counter, bottle_shelf=bottle_shelf, stool=stool, barrel=barrel, barrel_stack=barrel_stack, still=still, piano=piano, bar_lamp=lamp, bar_sign=sign, card_table=table, job_board=job_board, gun_rack=gun_rack)

# Where everything stands in the bar: name, x, y, z, turn. Hideout.cs reads the same list from Resources.
LAYOUT = [('bar_room', 0, 0, 0, 0), ('bar_counter', 3.0, 0, -4.3, 0), ('bottle_shelf', 3.0, 1.15, -6.35, 0), ('bar_sign', 3.0, 4.05, -6.45, 0),
          ('stool', 1.2, 0, -3.3, 0), ('stool', 2.3, 0, -3.3, 0), ('stool', 3.5, 0, -3.3, 0), ('still', 4.6, 0, -1.7, -70), ('barrel_stack', 5.1, 0, 1.2, -90),
          ('bar_lamp', 1.4, 4.75, -4.0, 0), ('bar_lamp', 3.2, 4.75, -4.0, 0), ('bar_lamp', 5.0, 4.75, -4.0, 0), ('card_table', 2.3, 0, -.9, 0), ('piano', -3.6, 0, -5.9, 0),
          ('job_board', -5.75, 1.35, -1.5, 90), ('gun_rack', -5.75, 1.35, 1.5, 90), ('barrel', -5.3, 0, 3.6, 0), ('barrel', -5.2, 0, 4.5, 0)]


def main():
    everything = {**WEAR, **GUNS, **SCENERY, **BAR}
    if len(sys.argv) < 2:
        print(sum(save('Props/' + n, f()) for n, f in everything.items()), 'triangles in', len(everything), 'models')
        import os
        path = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Assets', 'Resources', 'Hideout.txt')
        with open(path, 'w') as f:
            f.write('\n'.join(' '.join(str(v) for v in line) for line in LAYOUT) + '\n')
        return
    import render as r
    r.reset()
    if sys.argv[1] == 'hideout':
        import bpy
        bpy.data.objects['sun'].data.use_shadow = False  # the ceiling casts none in the game either
        for n, x, y, z, q in LAYOUT:
            r.add(everything[n](), (x, y, z), q)
        r.add([box(.5, .8, .3, '#2E3440', (0, .75, 0), .1), box(.2, .8, .22, '#2E3440', (-.13, 0, 0), .05), box(.2, .8, .22, '#2E3440', (.13, 0, 0), .05), ball(.4, '#FFE166', (0, 2.05, 0))], (0, 0, 0), -38)
        d = np.array([-3.39, 1.0, 4.33])
        r.shoot(sys.argv[2], (0, 1.495, 0), float(np.linalg.norm(d)), math.degrees(math.atan2(d[0], d[2])), math.degrees(math.asin(d[1] / np.linalg.norm(d))), (432, 768), False, fov=60, samples=12)
    else:
        for i, (n, f) in enumerate(SCENERY.items()):
            r.add(f(), ((i % 6) * 3.6, 0, -(i // 6) * 6.5), 20)
        for i, (n, f) in enumerate(GUNS.items()):
            r.add([p.turn(ry=70).scale(3.2) for p in f()], (i * 3.4 + .5, 1.2, 4.5), 0)
        r.shoot(sys.argv[2], (9, 0, -4), 24, 12, 32, (1200, 900), samples=12)


if __name__ == '__main__':
    main()
