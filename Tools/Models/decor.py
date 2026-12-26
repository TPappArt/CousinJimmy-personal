"""What Jimmy can buy for his bar, and two things from the fights: a shield and a money pigeon.

`python3 decor.py` writes Assets/Resources/Models/Props, `python3 decor.py out.png` draws the bar
with all of it (needs `pip install bpy`). Where it stands is written in Assets/Scripts/Hideout/Decor.cs.
Origin is on the floor, or on the wall, and fronts face +z.
"""
import math
import os
import re
import sys

import numpy as np

from bar_props import AMBER, BRASS, BRICK, COPPER, CREAM, GOLD, GREEN, INK, IRON, LAYOUT, OAK, PINK, RED, STEEL, TEAL, WOOD, WOOD2
from kit import ball, box, cyl, lathe, ring, rod, save, slab, star

HERE = os.path.dirname(os.path.abspath(__file__))


def portrait():
    """Nonna. She sees everything."""
    out = [box(1.5, 1.9, .1, GOLD, (0, 0, 0), .04), box(1.24, 1.64, .06, '#2F5D50', (0, .13, .05)), box(.86, .5, .06, '#5A2C58', (0, .14, .08), .12)]
    out += [ball(.3, '#E9BE95', (0, .92, .06), sides=16, rings=9).scale(1, 1.1, .35, about=(0, .92, .06)), ball(.33, '#D8DCE2', (0, 1.06, .04), sides=16, rings=9).scale(1.05, .9, .3, about=(0, 1.06, .04)), ball(.15, '#D8DCE2', (0, 1.42, .06), sides=12, rings=7).scale(1, 1, .4, about=(0, 1.42, .06))]
    for s in (-1, 1):
        out += [ring(.075, .013, INK, (s * .11, .93, .17), sides=14).turn(rx=90, about=(s * .11, .93, .17)), ball(.022, INK, (s * .11, .93, .17), sides=7, rings=5), rod((s * .03, 1.05, .16), (s * .19, 1.02, .16), .016, '#9AA0A8', sides=5)]
    return out + [rod((-.08, .76, .165), (.08, .76, .165), .017, RED, sides=5)] + [ball(.035, CREAM, (x, .6 - abs(x) * -.25, .13), sides=7, rings=5) for x in np.linspace(-.2, .2, 6)]


def dartboard():
    c = (0, .7, .06)
    out = [cyl(.72, .1, WOOD2, sides=28), cyl(.62, .13, INK, sides=28), cyl(.55, .14, CREAM, sides=28)]
    for i in range(10):
        a = i * math.pi / 5
        out.append(slab([(0, 0), (math.sin(a + .157) * .55, math.cos(a + .157) * .55), (math.sin(a - .157) * .55, math.cos(a - .157) * .55)], .02, INK).turn(rx=-90).move(0, .148, 0))
    out += [ring(.36, .02, RED, (0, .155, 0), sides=26), ring(.55, .02, GREEN, (0, .15, 0), sides=26), cyl(.07, .17, RED, sides=14)]
    out = [p.turn(rx=90).move(0, .7, 0) for p in out]
    for x, y, col in ((.02, .72, RED), (-.2, .95, TEAL), (.27, .55, GOLD)):
        out += [rod((x, y, .15), (x + .03, y + .05, .42), .014, STEEL, sides=5), box(.1, .1, .02, col, (x + .03, y, .42)).turn(rz=20, about=(x, y, 0))]
    return out


def neon_cocktail():
    line = lambda pts, c: [rod(a, b, .035, c, sides=6, glow=True) for a, b in zip(pts, pts[1:])] + [ball(.035, c, a, sides=6, rings=5, glow=True) for a in pts]
    out = [box(1.7, 2.0, .08, '#1B1D26', (0, 0, 0), .05)]
    out += line([(-.6, 1.55, .1), (0, .85, .1), (.6, 1.55, .1), (-.6, 1.55, .1)], TEAL) + line([(0, .85, .1), (0, .28, .1)], TEAL) + line([(-.32, .28, .1), (.32, .28, .1)], TEAL)
    return out + line([(-.36, 1.36, .12), (.36, 1.36, .12)], PINK) + line([(-.12, 1.15, .13), (.42, 1.82, .13)], AMBER) + [ball(.11, '#7CFF6B', (.08, 1.4, .15), sides=10, rings=7, glow=True)]


def gramophone():
    out = [box(.52, .24, .52, WOOD, (0, 0, 0), .03), box(.58, .05, .58, WOOD2, (0, 0, 0), .02), cyl(.21, .025, INK, (0, .24, 0), sides=22), cyl(.07, .03, RED, (0, .245, 0), sides=14), rod((.26, .12, 0), (.36, .12, 0), .015, BRASS), rod((.36, .12, 0), (.36, .22, 0), .015, BRASS)]
    out += [rod((.12, .28, .05), (-.05, .36, -.28), .022, BRASS), rod((-.05, .36, -.28), (0, .56, -.24), .035, BRASS)]
    horn = [lathe([(.04, 0), (.07, .16), (.14, .32), (.28, .46), (.42, .53)], BRASS, sides=18, cap=False), lathe([(.41, .52), (.27, .45), (.13, .31), (.06, .15), (.02, .02)][::-1], '#C98A2B', sides=18, cap=False).scale(1, 1, 1), cyl(.05, .2, INK, (0, .1, 0), sides=10)]
    ring_ = ring(.42, .018, GOLD, (0, .53, 0), sides=22)
    return out + [p.turn(rx=58).move(0, .55, -.22) for p in horn + [ring_]]


def fish_tank():
    water = '#4FC3DC'
    out = [box(1.25, .08, .5, INK, (0, 0, 0), .02), box(1.2, .58, .44, water, (0, .08, 0)), box(1.25, .06, .5, INK, (0, .66, 0), .02), box(1.16, .07, .46, '#F0D58C', (0, .085, 0)), box(1.16, .02, .46, '#DFF7FC', (0, .645, 0))]
    for x, y, c in ((-.3, .4, '#FF8A2A'), (.2, .28, '#FFD23C'), (.38, .5, '#FF5FB2')):
        out += [ball(.075, c, (x, y, .22), sides=10, rings=7).scale(1.3, .85, .5, about=(x, y, .22)), slab([(0, 0), (.09, -.065), (.09, .065)], .02, c, (x + .08, y, .23)), ball(.014, INK, (x - .06, y + .015, .262), sides=6, rings=4)]
    out += [rod((-.5 + i * .09, .12, .2), (-.48 + i * .09 + .03 * (-1) ** i, .38 + .08 * (i % 2), .22), .022, GREEN, r2=.006, sides=5) for i in range(3)]
    return out + [box(.18, .17, .1, COPPER, (.05, .13, .2), .03)] + [ball(.018, '#FFFFFF', (-.12, .3 + i * .09, .23), sides=6, rings=4) for i in range(4)]


def jukebox():
    out = [box(1.15, 1.25, .66, WOOD, (0, 0, 0), .05), slab([(math.cos(a) * .575, math.sin(a) * .575) for a in np.linspace(0, math.pi, 18)], .66, WOOD, (0, 1.24, 0))]
    for r, c in ((.5, PINK), (.41, AMBER), (.32, TEAL)):
        pts = [(-r, .3), (-r, 1.24)] + [(math.cos(a) * r, 1.24 + math.sin(a) * r) for a in np.linspace(math.pi, 0, 12)[1:]] + [(r, .3)]
        out += [rod((*a, .345), (*b, .345), .036, c, sides=6, glow=True) for a, b in zip(pts, pts[1:])]
    out += [slab([(math.cos(a) * .27, math.sin(a) * .27) for a in np.linspace(0, math.pi, 12)], .03, '#FFF1B8', (0, 1.24, .335), glow=True), cyl(.17, .02, INK, sides=18).turn(rx=90).move(0, 1.32, .35), cyl(.05, .03, RED, sides=10).turn(rx=90).move(0, 1.32, .35)]
    out += [box(.52, .34, .05, CREAM, (0, .84, .33), .01)] + [box(.2, .035, .06, RED if i % 2 else INK, (x, .89 + i * .07, .335)) for x in (-.12, .12) for i in range(4)]
    out += [box(.5, .42, .04, INK, (0, .28, .33))] + [box(.035, .42, .06, GOLD, (x, .28, .33)) for x in np.linspace(-.24, .24, 6)]
    return out + [box(1.25, .14, .74, INK, (0, 0, 0), .03)]


def disco_ball():
    """Hangs from its origin."""
    out = [rod((0, 0, 0), (0, -1.4, 0), .015, STEEL, sides=5), ball(.44, '#8FA3BA', (0, -1.82, 0), sides=16, rings=11, smooth=0), cyl(.09, .07, INK, (0, -1.42, 0), sides=10)]
    tint = ['#FFFFFF', PINK, TEAL, AMBER, '#DCE6F2']
    for j, e in enumerate(range(-65, 66, 22)):
        n = max(4, round(14 * math.cos(math.radians(e))))
        for i in range(n):
            a, b = 2 * math.pi * (i + .5 * (j % 2)) / n, math.radians(e)
            p = box(.1, .1, .02, tint[(i * 2 + j) % 5], (0, -.05, 0), glow=(i + j) % 3 == 0)
            out.append(p.turn(rx=-e, ry=math.degrees(a)).move(.445 * math.sin(a) * math.cos(b), -1.82 + .445 * math.sin(b), .445 * math.cos(a) * math.cos(b)))
    return out


def bulldog():
    fur, pale, dark = '#C98A5A', '#F4EBD6', '#7A4A32'
    out = [ball(.34, fur, (0, .4, -.08), sides=14, rings=9).scale(1, .95, 1.25, about=(0, .4, -.08)), ball(.27, pale, (0, .37, .2), sides=12, rings=8), ball(.3, fur, (0, .74, .32), sides=14, rings=9).scale(1.12, .9, .95, about=(0, .74, .32))]
    for s in (-1, 1):
        out += [cyl(.095, .3, fur, (s * .23, .02, .22), sides=9), cyl(.11, .1, pale, (s * .23, 0, .25), sides=9), cyl(.1, .28, fur, (s * .22, .02, -.32), sides=9), cyl(.11, .1, pale, (s * .22, 0, -.3), sides=9)]
        out += [ball(.13, pale, (s * .1, .65, .55), sides=10, rings=7).scale(1, 1, .8, about=(s * .1, .65, .55)), ball(.035, INK, (s * .13, .83, .575), sides=7, rings=5), slab([(-.08, 0), (.08, 0), (s * .05, .15)], .05, dark, (s * .24, .93, .27)), box(.035, .06, .03, '#FFFFFF', (s * .1, .59, .65), .01)]
    out += [ball(.055, INK, (0, .76, .63), sides=9, rings=6).scale(1.3, .8, .8, about=(0, .76, .63)), ring(.24, .035, RED, (0, .55, .24), sides=16).turn(rx=22, about=(0, .55, .24)), cyl(.05, .02, GOLD, sides=10).turn(rx=90).move(0, .46, .5), ball(.08, fur, (0, .55, -.5), sides=8, rings=6)]
    # Of course he has a hat.
    return out + [cyl(.2, .02, INK, (0, .98, .28), sides=16), cyl(.13, .13, INK, (0, .99, .28), top=.115, sides=16), cyl(.133, .04, RED, (0, 1.0, .28), sides=16)]


def dance_floor():
    out = [cyl(1.78, .05, INK, (0, .02, 0), sides=36), ring(1.76, .035, GOLD, (0, .075, 0), sides=36)]
    colors = (PINK, TEAL, AMBER, '#A98BFF')
    for i in range(-3, 4):
        for j in range(-3, 4):
            if math.hypot(abs(i * .46) + .2, abs(j * .46) + .2) < 1.76:
                out.append(box(.42, .02, .42, colors[(i + 2 * j) % 4], (i * .46, .068, j * .46), glow=True))
    return out


def golden_jimmy():
    """Modest, as always."""
    g, d = GOLD, '#C98A2B'
    out = [cyl(.62, .16, WOOD2, sides=20), cyl(.5, .5, '#F4EBD6', (0, .16, 0), top=.46, sides=20), cyl(.56, .1, WOOD2, (0, .66, 0), sides=20), box(.5, .18, .04, g, (0, .32, .48), .01)]
    b = .76
    for s in (-1, 1):
        out += [cyl(.1, .5, d, (s * .13, b, 0), top=.12, sides=10), box(.16, .08, .3, d, (s * .13, b, .05), .03)]
    out += [lathe([(.26, .46), (.24, .7), (.29, .95), (.2, 1.12), (.08, 1.18)], g, (0, b, 0), sides=14).scale(1, 1, .7, about=(0, b, 0)), ball(.31, g, (0, b + 1.44, 0), sides=18, rings=11), cyl(.4, .035, d, (0, b + 1.62, 0), sides=20), cyl(.25, .2, g, (0, b + 1.65, 0), top=.2, sides=18), cyl(.255, .06, d, (0, b + 1.66, 0), sides=18)]
    out += [rod((-.26, b + 1.02, 0), (-.5, b + 1.0, .25), .075, g), rod((-.5, b + 1.0, .25), (-.42, b + 1.3, .42), .065, g), box(.07, .1, .4, d, (-.42, b + 1.36, .55), .02), rod((.26, b + 1.02, 0), (.42, b + .72, .05), .075, g), rod((.42, b + .72, .05), (.24, b + .62, .2), .065, g)]
    return out


def shield():
    """A door that somebody took off its hinges, seen from its front."""
    out = [box(1.15, 1.62, .1, WOOD, (0, 0, 0), .03), box(1.25, .13, .14, IRON, (0, .2, 0), .02), box(1.25, .13, .14, IRON, (0, 1.28, 0), .02)]
    out += [box(.03, 1.5, .12, WOOD2, (x, .06, 0)) for x in (-.28, 0, .28)] + [ball(.035, STEEL, (x, y, .08), sides=7, rings=5) for x in (-.5, -.17, .17, .5) for y in (.265, 1.345)]
    return out + [slab(star(.27, .12), .06, RED, (0, .8, .07)), ball(.055, BRASS, (.44, .76, .1), sides=9, rings=6)]


def pigeon():
    """Carries somebody's savings. Flies to +x."""
    grey, dark = '#A9B6C8', '#6E7C92'
    out = [ball(.24, grey, (0, .5, 0), sides=14, rings=9).scale(1.45, .85, .8, about=(0, .5, 0)), ball(.15, '#5E8F86', (.33, .68, 0), sides=12, rings=8), slab([(0, -.04), (.14, 0), (0, .05)], .06, '#FFB23C', (.45, .67, 0)), slab([(0, -.05), (-.3, -.1), (-.32, .1), (0, .07)][::-1], .25, dark, (-.28, .53, 0)).turn(rx=0)]
    for s in (-1, 1):
        out += [ball(.028, INK, (.4, .72, s * .1), sides=6, rings=5), slab([(-.24, 0), (.2, 0), (.05, .55), (-.2, .62)], .05, dark, (0, .55, s * .12)).turn(rx=s * 38, about=(0, .55, s * .12))]
    out += [rod((.05, .32, 0), (.05, .12, 0), .015, CREAM, sides=5), lathe([(.13, -.36), (.24, -.22), (.23, -.06), (.08, .08), (.13, .14)], '#C99A55', (.05, 0, 0), sides=12)]
    return out + [box(.05, .2, .02, GREEN, (.05, -.26, .235)), box(.13, .04, .02, GREEN, (.05, -.18, .238)), ring(.085, .02, RED, (.05, .08, 0), sides=12)]


DECOR = dict(decor_portrait=portrait, decor_darts=dartboard, decor_neon=neon_cocktail, decor_gramophone=gramophone, decor_fish=fish_tank, decor_jukebox=jukebox, decor_disco=disco_ball, decor_dog=bulldog, decor_floor=dance_floor, decor_jimmy=golden_jimmy)
MODELS = {**DECOR, 'shield': shield, 'pigeon': pigeon}


def places():
    text = open(os.path.join(HERE, '../../Assets/Scripts/Hideout/Decor.cs')).read()
    for m in re.finditer(r'Model = "(\w+)".*?At = new Vector3\(([^)]*)\), Turn = (-?[\d.]+)f', text):
        yield (m.group(1), *[float(v.strip().rstrip('f')) for v in m.group(2).split(',')], float(m.group(3)))


def main():
    if len(sys.argv) < 2:
        print(sum(save('Props/' + n, f()) for n, f in MODELS.items()), 'triangles in', len(MODELS), 'models')
        return
    import render as r
    import bar_props as b
    r.reset()
    if sys.argv[1].endswith('_all.png'):
        for i, f in enumerate(MODELS.values()):
            q = f()
            r.add([p.move(0, 2.4, 0) for p in q] if f is disco_ball else q, ((i % 6) * 2.2, -(i // 6) * 3, 0), 18)
        r.shoot(sys.argv[1], (5.5, -.3, 0), 13.4, 0, 8, (1300, 640), samples=8)
        return
    import bpy
    bpy.data.objects['sun'].data.use_shadow = False
    for n, x, y, z, q in LAYOUT:
        r.add(({**b.BAR, **b.SCENERY}[n])(), (x, y, z), q)
    for n, x, y, z, q in places():
        r.add(DECOR[n](), (x, y, z), q)
    r.add([box(.5, .8, .3, '#2E3440', (0, .75, 0), .1), box(.2, .8, .22, '#2E3440', (-.13, 0, 0), .05), box(.2, .8, .22, '#2E3440', (.13, 0, 0), .05), ball(.4, '#FFE166', (0, 2.05, 0))], (0, 0, 0), -38)
    d = np.array([-3.39, 1.0, 4.33])
    r.shoot(sys.argv[1], (0, 1.495, 0), float(np.linalg.norm(d)), math.degrees(math.atan2(d[0], d[2])), math.degrees(math.asin(d[1] / np.linalg.norm(d))), (432, 768), False, fov=60, samples=12)


if __name__ == '__main__':
    main()
