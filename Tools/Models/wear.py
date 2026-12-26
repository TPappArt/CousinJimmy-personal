"""Everything that Jimmy can mix with his outfits: glasses, beards and a few hats of their own.

`python3 wear.py` writes Assets/Resources/Models/Props, `python3 wear.py out.png` draws all of them
on heads (needs `pip install bpy`). The origin is the head bone of a man of 1.84 m, like the hats in
outfits.py; his head is a ball of 0.3 m around (0, 0.28, 0) and he looks along +z.
"""
import math
import sys

import numpy as np

from kit import ball, box, cyl, lathe, ring, rod, save, sheet, slab, star

INK, GOLD, STEEL, CREAM, RED = '#262A33', '#E8B23A', '#AEB9C5', '#F4EBD6', '#C9393B'
HAIR, GREY, GINGER, WHITE = '#4A2E1F', '#9AA0A8', '#D9702B', '#FFFFFF'
R, CY = .3, .28          # his head
EYE_X, EYE_Y, EYE_Z = .115, .29, .315


def on_head(az, el, out=0.0):
    """A place on his head: degrees to his left side and up, and how far off the skin."""
    a, e, r = math.radians(az), math.radians(el), R + out
    return (r * math.sin(a) * math.cos(e), CY + r * math.sin(e), r * math.cos(a) * math.cos(e))


def beard(color, wide, top, low, thick, longer=0.0, n=17, rows=7, wavy=0.0):
    """Hair on the lower half of the face. `top` and `low` say where it starts and ends, by angle."""
    grid = []
    for j in range(rows):
        t, row = j / (rows - 1), []
        for i in range(n):
            u = i / (n - 1) * 2 - 1
            el = top(u) + (low(u) - top(u)) * t
            x, y, z = on_head(u * wide, el, thick * math.sin(math.pi * min(1, .15 + t * .8)) * (1 - .55 * abs(u) ** 3) + .012)
            y -= longer * t ** 2 * (1 - u * u) + wavy * (i % 2) * t
            z += longer * .25 * t * (1 - u * u)
            row.append((x, y, z))
        grid.append(row)
    return [sheet(grid, color, .03)]


def moustache(color, wide=.15, up=0.0, fat=.036):
    out = []
    for s in (-1, 1):
        a, b, c = (s * .012, .185, .335), (s * wide * .6, .17, .325), (s * wide * 1.1, .175 + up, .285)
        out += [rod(a, b, fat, color, r2=fat * .85), rod(b, c, fat * .85, color, r2=.008), ball(fat, color, a, sides=9, rings=6), ball(fat * .85, color, b, sides=9, rings=6)]
    return out


def full(color):
    return beard(color, 84, lambda u: -16 - 9 * (1 - abs(u)) + 24 * max(0, abs(u) - .6), lambda u: -58 + 22 * u * u, .06, .07) + moustache(color)


def goatee():
    return beard(HAIR, 22, lambda u: -27, lambda u: -58 + 10 * u * u, .05, .09, 9) + moustache(HAIR, .11)


def chops():
    out = []
    for s in (-1, 1):
        grid = [[on_head(s * a, e, .035 if 0 < i < 4 else .008) for i, a in enumerate(np.linspace(w0, 88, 5))][::s] for e, w0 in ((8, 74), (-6, 66), (-18, 52), (-30, 40), (-38, 52))]
        out.append(sheet(grid, GINGER, .02))
    return out + moustache(GINGER, .13)


def wizard():
    return beard('#E9EDF2', 80, lambda u: -14 - 10 * (1 - abs(u)) + 22 * max(0, abs(u) - .6), lambda u: -58 + 24 * u * u, .07, .52, rows=10, wavy=.03) + moustache('#E9EDF2', .17, -.03, .04)


def stubble():
    return beard('#A8794E', 78, lambda u: -14 - 10 * (1 - abs(u)) + 20 * max(0, abs(u) - .6), lambda u: -62 + 20 * u * u, .004, 0)


def dynamite():
    return moustache(INK, .2, .09, .034) + [ring(.032, .011, INK, (s * .235, .3, .27), sides=12, arc=300) .turn(rx=90, about=(s * .235, .3, .27)) for s in (-1, 1)]


def arms(color, y=EYE_Y):
    return [rod((s * .225, y, .25), (s * .305, y, .0), .012, color, sides=6) for s in (-1, 1)] + [rod((-.05, y + .02, .325), (.05, y + .02, .325), .013, color, sides=6)]


def rims(shape, color, lens, r=.085, glow=False):
    out = []
    for s in (-1, 1):
        p = shape(s, r)
        q = shape(s, r * .76)
        out += [slab(p, .03, color, (s * EYE_X, EYE_Y, EYE_Z)), slab(q, .036, lens, (s * EYE_X, EYE_Y, EYE_Z), glow=glow)]
    return out + arms(color)


def round_shape(s, r):
    return [(math.cos(a) * r, math.sin(a) * r) for a in np.linspace(0, 2 * math.pi, 18, False)]


def star_shape(s, r):
    return [(x * r * 1.35, y * r * 1.35) for x, y in star(1, .5)]


def heart_shape(s, r):
    k = r * 1.15
    pts = []
    for a in np.linspace(0, 2 * math.pi, 22, False):
        pts.append((-16 * math.sin(a) ** 3 / 16 * k, (13 * math.cos(a) - 5 * math.cos(2 * a) - 2 * math.cos(3 * a) - math.cos(4 * a)) / 16 * k))
    return pts


def square_shape(s, r):
    return [(-r * 1.15, -r * .75), (r * 1.15, -r * .75), (r * 1.15, r * .75), (-r * 1.15, r * .75)]


def drop_shape(s, r):
    return [(x * r * 1.1, y * r) for x, y in ((-.55 * s, .75), (-.95 * s, .3), (-.7 * s, -.45), (0, -.95), (.75 * s, -.75), (1.05 * s, .1), (.85 * s, .75))][::s]


def monocle():
    c = (EYE_X, EYE_Y, EYE_Z)
    return [ring(.095, .014, GOLD, c, sides=20).turn(rx=90, about=c), cyl(.088, .012, '#CFEFF7', sides=18).turn(rx=90).move(c[0], c[1], c[2] - .006), rod((.2, .26, .3), (.24, .05, .24), .008, GOLD, sides=5), rod((.24, .05, .24), (.17, -.1, .25), .008, GOLD, sides=5)]


def eye_patch():
    return [slab([(-.09, .06), (-.075, -.05), (0, -.1), (.075, -.05), (.09, .06)], .035, INK, (EYE_X, EYE_Y, EYE_Z)), ring(.306, .014, INK, (0, 0, 0), sides=28).turn(rz=17).move(0, .335, 0)]


def cinema():
    """One red and one blue eye."""
    out = arms('#FFFFFF')
    for s, c in ((-1, '#E0404A'), (1, '#3FA9E0')):
        out += [slab(square_shape(s, .1), .03, '#FFFFFF', (s * EYE_X, EYE_Y, EYE_Z)), slab(square_shape(s, .072), .036, c, (s * EYE_X, EYE_Y, EYE_Z))]
    return out


def goggles():
    """For men who fly open aeroplanes."""
    out = [ring(.305, .03, '#7A4A32', (0, EYE_Y + .02, 0), sides=28)]
    for s in (-1, 1):
        out += [cyl(.1, .06, GOLD, sides=18).turn(rx=90).move(s * EYE_X, EYE_Y, .29), cyl(.08, .065, '#9FE0EE', sides=18).turn(rx=90).move(s * EYE_X, EYE_Y, .292)]
    return out


def clown_nose():
    return [ball(.075, '#F03A3A', (0, .235, .345), sides=14, rings=9)]


def duck_hat():
    """The prize of the easter egg: a rubber duck that found a home."""
    y = '#FFD23C'
    out = [lathe([(.12, 0), (.27, .06), (.31, .17), (.24, .28), (.001, .33)], y, (0, .5, -.02), sides=18), ball(.17, y, (0, .92, .13), sides=14, rings=9), slab([(-.09, 0), (.09, 0), (0, .16)], .05, '#FF8A2A').turn(rx=90) .move(0, .9, .26)]
    out += [cyl(.075, .05, '#FF8A2A', sides=12).scale(1.1, .6, 1).turn(rx=90).move(0, .88, .27), slab([(-.1, 0), (.1, 0), (0, .2)], .08, y).turn(rx=-55).move(0, .68, -.27)]
    for s in (-1, 1):
        out += [ball(.028, INK, (s * .075, .97, .26), sides=8, rings=5), ball(.12, '#F7BE1E', (s * .25, .67, -.03), sides=10, rings=7).scale(.45, .8, 1.2, about=(s * .25, .67, -.03))]
    return out


def viking():
    out = [lathe([(.33, .33), (.33, .43), (.25, .58), (.001, .68)], STEEL, sides=20), ring(.335, .03, GOLD, (0, .34, 0), sides=20)]
    for s in (-1, 1):
        out += [rod((s * .28, .47, 0), (s * .47, .53, 0), .075, CREAM, r2=.06), rod((s * .47, .53, 0), (s * .56, .78, 0), .06, CREAM, r2=.006), ball(.06, CREAM, (s * .47, .53, 0), sides=9, rings=6)]
    return out


def party_hat():
    out = [cyl(.2, .48, '#FF5FB2', (0, .5, 0), top=.012, sides=18), ball(.055, '#FFE14A', (0, .99, 0), sides=9, rings=6)]
    for i in range(9):
        a, h = i * 2.4, .06 + i * .042
        q = .2 * (1 - h / .48)
        out.append(ball(.026, ('#FFE14A', '#5FE8FF', '#FFFFFF')[i % 3], (math.sin(a) * q, .5 + h, math.cos(a) * q), sides=7, rings=5))
    return out


EYES = dict(eye_round=lambda: rims(round_shape, INK, '#CFEFF7'), eye_pilot=lambda: rims(drop_shape, GOLD, '#4A5A3C', .098), eye_heart=lambda: rims(heart_shape, '#FF5FB2', '#FF9CCB', .1),
            eye_star=lambda: rims(star_shape, '#FFD23C', '#7B3F8C', .092), eye_monocle=monocle, eye_patch=eye_patch, eye_cinema=cinema, eye_goggles=goggles, eye_clown=clown_nose)
BEARDS = dict(beard_stubble=stubble, beard_moustache=lambda: moustache(HAIR), beard_dynamite=dynamite, beard_goatee=goatee, beard_full=lambda: full(HAIR), beard_ginger=lambda: full(GINGER), beard_chops=chops, beard_wizard=wizard)
HATS = dict(hat_duck=duck_hat, hat_viking=viking, hat_party=party_hat)
MODELS = {**EYES, **BEARDS, **HATS}

if __name__ == '__main__':
    if len(sys.argv) < 2:
        print(sum(save('Props/' + n, f()) for n, f in MODELS.items()), 'triangles in', len(MODELS), 'models')
    else:
        import render as r
        r.reset()
        for k, f in enumerate(MODELS.values()):
            at = ((k % 7) * 1.0, -(k // 7) * 1.25, 0)
            r.add([ball(R, '#FFB45A', (0, CY, 0), sides=26, rings=18), cyl(.12, .3, '#FFB45A', (0, -.2, 0)), box(.8, .5, .3, '#4A5568', (0, -.65, 0), .1)] + f(), at, 14)
        r.shoot(sys.argv[1], (3, -.85, 0), 7.2, 0, 4, (1300, 760), samples=10)
