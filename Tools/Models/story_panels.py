"""The scenes of the comic trailers. trailer.py renders and packs them; their layout and timing
are in comic.js of the WebGL template.

"intro" (i1 to i9) plays at the start, "sal" after job 5, "docks" after job 15, "moretti"
after job 30, "tony" after job 35 and "ending" after job 40.
"""
import math
import os

import numpy as np

import bar_props as bar
from kit import ball, box, cyl, ring, rod, slab
from trailer import GOLD, INK, NAVY, RED, Stage, ease, eyes, mix, room, star_field

IDLE, CHEER, HOLD, RUN, WALK, PUSH = 'Standing W_Briefcase Idle', 'Cheering', 'Carrying', 'Jogging With Box', 'Walking (1)', 'Pushing (1)'
JIMMY = dict(wear=['Hat_02', 'Glasses', 'Beard2', 'Outfit3_Suit', 'Outfit3_Pants', 'Shoes_3'])
NONNA = dict(wear=['Outfit3_Suit', 'Outfit3_Pants', 'Shoes_3'], head='nonna', recolor={'03 - Default': '#8E2436', 'Wall Paints': '#E8D3C0', '02 - Defaultss': '#4A2A22'})
TONY = dict(wear=['Cousin Vinnie', 'Mustach', 'Outfit3_Suit', 'Outfit3_Pants', 'Shoes_1'], eyes=True, recolor={'03 - Default': '#2F7D5B', 'Ceramic': '#F2B632'})
THIEF = dict(wear=['Mask1', 'Outfit4_Suit', 'Outfit4_Pants', 'Shoes_2'], eyes=True)
SAL = dict(wear=['Mustach', 'Outfit2_Suit', 'Outfit2_Pants', 'Shoes_2'], wide=1.3, head='fedora', recolor={'02 - Defaultss': '#8E1B2C', '01 - Defaults': GOLD})
HOOK = dict(wear=['Hat_01', 'Beard1', 'Outfit1_Suit', 'Outfit1_Pants', 'Shoes_1'], eyes=True, angry=True, recolor={'Ceramic': NAVY})
MORETTI = dict(wear=['Beard1', 'Outfit2_Suit', 'Outfit2_Pants', 'Shoes_2'], head='moretti', recolor={'02 - Defaultss': '#5E3B78', '01 - Defaults': GOLD})
LOUIE = dict(wear=['Hat_03', 'Mustach', 'Outfit2_Suit', 'Outfit2_Pants', 'Shoes_2'], eyes=True, recolor={'02 - Defaultss': '#1E6B52'})
GOON = dict(wear=['Mustach', 'Outfit2_Suit', 'Outfit2_Pants', 'Shoes_2'], head='bowler')
QUICK = dict(wear=['Beard1', 'Outfit3_Suit', 'Outfit3_Pants', 'Shoes_3'], head='headband')
GREY, BRICK, FLOOR, PAPER = '#E9E6EE', '#A65443', '#B9804F', '#F7E7BE'


def heads(kind):
    angry = eyes(angry=True)
    if kind == 'nonna':
        hair = [ball(.335, GREY, (0, .27, -.05), sides=16, lo=-5, hi=90), ball(.16, GREY, (0, .64, -.1), sides=12), ball(.09, GREY, (.27, .2, -.02)), ball(.09, GREY, (-.27, .2, -.02))]
        glass = [ring(.095, .012, INK, sides=16).turn(rx=90).move(s * .11, .245, .33) for s in (-1, 1)]
        smile = [rod((-.07, .1, .3), (0, .075, .315), .012, '#8E2F2F'), rod((0, .075, .315), (.07, .1, .3), .012, '#8E2F2F')]
        return hair + eyes() + glass + smile + [ball(.02, '#FFFFFF', (x, -.09, .17), sides=8) for x in (-.09, -.045, 0, .045, .09)]
    if kind == 'fedora':
        return [p.move(0, 0, .05) for p in angry] + [p.turn(rx=-12).move(0, .47, -.05) for p in (cyl(.43, .03, '#F2C14E', sides=22), cyl(.29, .07, '#8E1B2C', (0, .02, 0), sides=18), cyl(.28, .22, '#F2C14E', (0, .08, 0), top=.21, sides=18))]
    if kind == 'moretti':
        return angry + [ball(.33, GREY, (0, .27, -.03), sides=16, lo=14, hi=90).turn(rx=-34, about=(0, .27, -.03)), rod((.06, .09, .3), (.12, .1, .52), .028, '#6B4226'), ball(.032, '#FF7A2B', (.123, .101, .53), glow=True)]
    return angry + (bar.bowler() if kind == 'bowler' else bar.headband())


def actor(st, look, clip, at=(0, 0, 0), ry=0, gun=None, page=False, **k):
    a = st.actor(look, clip, **k)
    if look.get('wide'):
        a.root.scale = (4 * look['wide'], 4.4, 4)
        a.hold([ring(.2, .025, GOLD, (0, .02, .16), sides=14).turn(rx=70)], 'Neck')
    if look.get('head'):
        a.hold(heads(look['head']), 'Head', upright=True)
    if gun:
        a.hold([p.scale(1.7) for p in bar.GUNS[gun]()], 'RightHand', 'LeftHand', offset=(0, .1, .12))
    if page:
        a.hold(sheet_of_paper(.44, .56), 'RightHand', 'LeftHand', offset=(0, -.46, .16))
    a.place(at, ry)
    return a


def sheet_of_paper(w=.5, h=.62):
    """A page of the recipe, with a bottle and some lines on it."""
    out = [box(w, h, .02, PAPER, (0, 0, 0))]
    out += [box(w * .74, .022, .008, '#8A6A42', (0, h * y, .013)) for y in (.14, .23, .32, .41)]
    return out + [box(w * .2, h * .24, .01, '#2F7D5B', (0, h * .54, .013)), box(w * .08, h * .12, .01, '#2F7D5B', (0, h * .78, .013))]


def frame(full):
    out = [box(1.5, 1.8, .1, GOLD, (0, 0, 0), .04), box(1.28, 1.58, .03, '#7A3E33' if not full else '#5B1F2A', (0, .11, .05))]
    if full:
        out += [p.scale(1.9).move(0, .32, .09) for p in sheet_of_paper()]
    else:
        out += [box(.2, .2, .02, PAPER, (.3, .3, .08)).turn(rz=20, about=(.3, .3, 0)), rod((.0, .9, .08), (.05, 1.5, .08), .012, INK), rod((-.3, .6, .08), (-.05, .85, .08), .012, INK)]
    return out


def speakeasy(st, lamps=True, **k):
    st.add(room(BRICK, FLOOR, 12, 6, 6), outline=0)
    st.add([box(12, 1.1, .06, '#5E3722', (0, 0, -2.86)), box(12, .1, .12, '#8A5236', (0, 1.1, -2.84))], outline=0)
    if k.get('shelf', True):
        st.add(bar.bottle_shelf(), (0, 1.3, -2.75))
    if lamps:
        st.lamp((0, 3.4, 1.6), '#FFD08A', 260)


def street(st, colors, night=False):
    st.add([box(60, .2, 16, '#3B4157' if night else '#6A6F80', (0, -.2, 0)), *[box(1.6, .02, .2, '#F2D16B', (x, .0, 2.6)) for x in range(-14, 15, 3)]], outline=0)
    st.add([box(w, h, 1, colors[i % len(colors)], (x, 0, -6)) for i, (x, w, h) in enumerate(((-9, 4, 5), (-4.6, 4, 7), (0, 4, 4.6), (4.6, 4, 6.4), (9, 4, 5)))], outline=.03)
    st.add([box(.7, .9, .06, '#FFE28A' if night else '#BFE3F2', (x, y, -5.45), glow=night) for x in (-9.8, -8.2, -5.4, -3.8, -.8, .8, 3.8, 5.4) for y in (1.6, 3.2)], outline=.01)


def flash(st):
    """Fire from a barrel. Size 0 hides it."""
    return st.add([ball(.16, '#FFF3B0', (0, 0, 0), glow=True), *[rod((0, 0, 0), (.42 * math.cos(q), .42 * math.sin(q), .16), .07, '#FFB52B', r2=.005) for q in np.linspace(0, 2 * math.pi, 7, False)], rod((0, 0, 0), (0, 0, .75), .1, '#FFD93B', r2=.005)], outline=.01)


def cartwheel(st, a, at, ry, t, side=1):
    """Everything about dodging: a turn around the waist."""
    q = side * 2 * math.pi * t
    a.place((at[0] + .95 * math.sin(q), at[1] + .95 * (1 - math.cos(q)) + .35 * math.sin(math.pi * t), at[2]), ry)
    a.root.rotation_euler = (0, q, -math.radians(ry))


# --- intro --------------------------------------------------------------------------------

def i1():
    """The best moonshine in town."""
    st = Stage('#3A2018', .7, 1.8)
    speakeasy(st)
    st.add(bar.bar_counter(), (0, 0, -1.2))
    st.add(bar.still(), (-3.3, 0, -1.4), 30)
    st.add(bar.barrel_stack(), (3.6, 0, -1.6), -20)
    actor(st, NONNA, IDLE, (.2, .25, -1.95), 0, start=60)
    actor(st, JIMMY, CHEER, (-1.5, 0, .7), 40, start=70, speed=1.2)
    actor(st, TONY, CHEER, (1.7, 0, .6), -40, start=84, speed=1.2)

    def move(t):
        return dict(eye=mix((-.8, 1.7, 6.2), (.3, 1.6, 5.2), ease(t)), target=(0, 1.45, -.6), fov=50)
    return st, move


def i2():
    """The recipe."""
    st = Stage('#3A2018', .7, 1.4)
    speakeasy(st, shelf=False)
    st.add(frame(True), (0, 1.35, -2.75))
    st.add([rod((0, 3.35, -2.4), (0, 3.6, -2.8), .03, INK), box(.8, .1, .16, GOLD, (0, 3.3, -2.35))])
    light = st.lamp((0, 3.0, -1.6), '#FFE3A0', 0, .3)

    def move(t):
        light.energy = 90 * ease(t * 1.4) + 20 * math.sin(t * 9)
        return dict(eye=mix((-.6, 1.9, 2.4), (0, 2.1, 1.1), ease(t)), target=(0, 2.25, -2.75), fov=40)
    return st, move


def i3():
    """Tip toe."""
    st = Stage('#1D2547', .45, .9)
    st.add(room('#3B4377', '#2C3258'), outline=0)
    st.add([box(1.6, 2.6, .1, '#6B7FCB', (1.5, 0, -2.86), glow=True), box(.12, 2.6, .16, INK, (1.5, 0, -2.8)), box(1.6, .1, .16, INK, (1.5, 1.4, -2.8))], outline=.01)
    a = actor(st, THIEF, WALK, start=5, speed=.7)
    a.hold([ring(.09, .025, GOLD, sides=12).turn(rx=90), rod((0, -.09, 0), (0, -.4, 0), .025, GOLD), box(.12, .04, .04, GOLD, (.06, -.38, 0)), box(.09, .04, .04, GOLD, (.05, -.3, 0))], 'RightHand')
    st.lamp((1.4, 2.2, 1.5), '#9DB4FF', 130)

    def move(t):
        a.place((1.3 - 1.7 * t, .04 * abs(math.sin(t * 14)), -.6), -70)
        return dict(eye=(-.6, 1.5, 3.9), target=(.05, 1.2, -.6), fov=40, roll=-3)
    return st, move


def i4():
    """The empty frame."""
    st = Stage('#F2A93B', .9, 2.3)
    speakeasy(st, shelf=False)
    st.add(frame(False), (-1.7, 1.2, -2.75), 0)
    n = actor(st, NONNA, CHEER, (.7, 0, .3), -10, start=74, speed=1.8)

    def move(t):
        n.place((.8 + .04 * math.sin(t * 50), 0, .3), -8)
        return dict(eye=mix((-.2, 1.6, 6.0), (.1, 1.6, 4.2), ease(t)), target=(-.35, 1.65, -.6), fov=50, roll=-4)
    return st, move


def i5():
    """Eight crooks, one page each."""
    st = Stage('#C9303B', .9, 2.4)
    st.add([box(16, .2, 8, '#7D1C2C', (0, -.2, 0)), box(16, 7, .2, '#E0424B', (0, 0, -3))], outline=0)
    gang = [actor(st, look, HOLD, start=10 + 9 * i, speed=.3, page=True) for i, look in enumerate((LOUIE, HOOK, SAL, MORETTI, GOON))]

    def move(t):
        for i, a in enumerate(gang):
            k = ease(t * 2.2 - i * .18)
            a.place(((2 - i) * 1.3, 0, -3.4 + 3.2 * k + (.5 if i % 2 == 0 else 0)), (i - 2) * 7)
            if i == 2:
                a.root.scale = (5.2, 4.4, 4)
        return dict(eye=(0, .9, 6.6), target=(0, 1.35, 0), fov=54, roll=3)
    return st, move


def i6():
    """Jimmy takes the gun."""
    st = Stage('#3A2018', .6, 1.6)
    speakeasy(st)
    a = actor(st, JIMMY, HOLD, start=30, speed=.3, gun='gun_grease')
    st.lamp((-1.5, 2.6, 2.4), '#FFB060', 120)

    def move(t):
        a.place((0, 0, 0), 50 - 45 * ease(t * 1.6))
        return dict(eye=mix((.7, .9, 3.6), (.2, .9, 2.7), ease(t)), target=(0, 1.35, 0), fov=44, roll=4)
    return st, move


def i7():
    """Nonna and her pan."""
    st = Stage('#F2A93B', 1.0, 2.4)
    st.add([box(14, .2, 8, '#C46A2B', (0, -.2, 0)), box(14, 7, .2, '#F7B733', (0, 0, -3))], outline=0)
    n = actor(st, NONNA, CHEER, start=70, speed=1.3)
    n.hold([p.turn(rz=0) for p in (cyl(.3, .07, '#30343D', (0, .55, 0), top=.33, sides=20), rod((0, .1, 0), (0, .56, 0), .035, INK))], 'RightHand', offset=(0, 0, .05))

    def move(t):
        n.place((0, 0, 0), -12 + 8 * math.sin(t * 9))
        return dict(eye=(.0, 1.1, 4.0), target=(0, 1.45, 0), fov=44, roll=-4)
    return st, move


def i8():
    """Bratatatat."""
    st = Stage('#F0A36B', .9, 2.4)
    street(st, ('#A8674A', '#8E5540', '#B9785A'))
    j = actor(st, JIMMY, RUN, start=4, speed=1.4, gun='gun_grease')
    fire = flash(st)
    g = actor(st, QUICK, CHEER, start=90)
    b = actor(st, GOON, CHEER, start=76, speed=1.4)
    car = st.add(bar.car(), (3.4, 0, -2.6), 90)

    def move(t):
        x = -3.4 + 1.5 * ease(t)
        j.place((x, 0, .8), 82)
        on = int(t * 13) % 2
        st.move(fire, (x + .95, 1.02 + .02 * on, .75), 90, scale=1.3 if on else .01)
        cartwheel(st, g, (1.6 + 1.0 * t, 0, .4), -70, t)
        b.place((2.9 + .4 * t, .1 * abs(math.sin(t * 20)), 1.2), -80)
        return dict(eye=(.1, 1.1, 7.0), target=(.1, 1.35, 0), fov=50, roll=-5)
    return st, move


def i9():
    """Cousin Jimmy."""
    st = Stage('#2B2440', .8, 1.8)
    street(st, ('#3A3560', '#453F70', '#322D55'), night=True)
    st.add([ball(1.6, '#FFE9A8', (2.4, 7.2, -9), sides=24, glow=True)], outline=0)
    st.add(star_field(4, -12, 12, 6, 13, -9.5, 40), outline=0)
    st.add(bar.sign(), (0, 3.2, -5.2))
    st.add(bar.car(), (2.6, 0, -2.4), 60)
    a = actor(st, JIMMY, HOLD, start=30, speed=.3, gun='gun_rifle')
    st.lamp((-1.8, 3.0, 2.6), '#FFC27A', 260)
    st.lamp((2.4, 2.0, -1.2), '#FF8FB0', 120)

    def move(t):
        a.place((0, 0, 0), 18 - 12 * ease(t))
        return dict(eye=mix((.5, .5, 5.6), (0, .7, 4.3), ease(t)), target=(0, 1.55, 0), fov=42)
    return st, move


# --- Fat Sal ------------------------------------------------------------------------------

def dining(st):
    st.add(room('#8A2740', '#5C1428', 12, 6, 6), outline=0)
    st.add(bar.table(), (-2.7, 0, -1.4))
    st.add([box(1.0, 1.3, .06, GOLD, (x, 1.7, -2.85)) for x in (-2.6, 2.6)] + [box(.8, 1.1, .08, '#4FA3B8', (x, 1.8, -2.83)) for x in (-2.6, 2.6)])


def s1():
    """Fat, not slow."""
    st = Stage('#8A2740', .9, 2.3)
    dining(st)
    a = actor(st, SAL, CHEER, start=80)
    st.lamp((-1.0, 3.0, 3.0), '#FFE3B8', 240)
    holes = [st.add([ball(.09, INK, (0, 0, 0))], (x, y, -2.8), outline=.01) for x, y in ((-1.4, 1.5), (-1.0, 1.9), (-.6, 1.4))]

    def move(t):
        cartwheel(st, a, (-1.3 + 2.8 * t, 0, 0), 0, min(1, t * 1.15), 1)
        a.root.scale = (5.2, 4.4, 4)
        for i, h in enumerate(holes):
            st.move(h, (-1.4 + .5 * i, 1.4 + .35 * (i % 2), -2.8), scale=1 if t > .2 + .2 * i else .01)
        return dict(eye=(0, 1.3, 6.0), target=(0, 1.35, 0), fov=50, roll=-4)
    return st, move


def s2():
    """OK, OK."""
    st = Stage('#8A2740', .9, 2.3)
    dining(st)
    a = actor(st, SAL, HOLD, start=20, speed=.4, page=True)

    def move(t):
        a.place((.03 * math.sin(t * 60), 0, 0), 10)
        a.root.scale = (5.2, 4.4, 4)
        return dict(eye=mix((-.3, 1.8, 4.6), (0, 1.7, 3.7), ease(t)), target=(0, 1.2, 0), fov=40)
    return st, move


def s3():
    """Page one."""
    st = Stage('#3A2018', .8, 2.0)
    speakeasy(st)
    actor(st, JIMMY, IDLE, (-1.0, 0, -.2), 25, start=60)
    n = actor(st, NONNA, HOLD, start=20, speed=.4, page=True)

    def move(t):
        n.place((.75, .05 * abs(math.sin(t * 12)), 0), -8)
        return dict(eye=mix((.1, 1.6, 4.8), (.1, 1.55, 3.9), ease(t)), target=(-.05, 1.35, 0), fov=46)
    return st, move


# --- the docks ----------------------------------------------------------------------------

def sea(st):
    st.add([box(60, .2, 30, '#2F7F96', (0, -1.6, -8))], outline=0)
    st.add([box(1.4, .05, .12, '#9ADBE8', (x, -1.38, z)) for x, z in ((-5, -3), (3.6, -4), (-2, -6), (6, -7), (1, -2.6))], outline=0)
    st.add([box(.5, .16, 5, '#8C7354', (-4.2 + .54 * i, -.16, 0)) for i in range(9)] + [cyl(.16, 2.2, '#5A4632', (.2, -1.6, z), sides=10) for z in (-1.8, 1.8)])


def d1():
    """The sea took it."""
    st = Stage('#8FD0DC', 1.0, 2.5)
    sea(st)
    h = actor(st, HOOK, IDLE, (-.5, 0, 0), 20, start=60)
    j = actor(st, JIMMY, HOLD, (-3.0, 0, .2), 80, start=20, speed=.3, gun='gun_sawed_off')
    st.add(bar.barrel_stack(), (-4.0, 0, -1.6), 40)

    def move(t):
        h.place((-.6 + .35 * ease(t), 0, 0), -60)
        return dict(eye=mix((-.6, 1.5, 6.4), (-1.0, 1.5, 5.4), ease(t)), target=(-1.2, 1.2, 0), fov=50)
    return st, move


def d2():
    """Splash."""
    st = Stage('#8FD0DC', 1.0, 2.5)
    sea(st)
    h = actor(st, HOOK, CHEER, start=76, speed=1.6)
    drops = [(st.add([ball(r, '#E8FAFF', (0, 0, 0), sides=10)], outline=.012), q, v) for r, q, v in zip(np.linspace(.08, .22, 22), np.linspace(0, 6.2, 22), np.random.RandomState(3).uniform(1.6, 4.4, 22))]

    def move(t):
        h.place((1.9, 1.6 - 3.4 * min(1, t * 2.4), 0), 0)
        h.root.rotation_euler = (math.radians(-25), math.radians(20), 0)
        k = max(0, t - .3) / .7
        for e, q, v in drops:
            st.move(e, (1.9 + math.cos(q) * v * k * .7, -1.4 + v * k * 2.6 - 4.4 * k * k, math.sin(q) * v * k * .5), scale=1.5 if k > 0 else .01)
        return dict(eye=(1.4, .9, 6.2), target=(1.6, .3, 0), fov=48, roll=5)
    return st, move


def d3():
    """A little wet."""
    st = Stage('#F2C48A', 1.0, 2.4)
    sea(st)
    a = actor(st, JIMMY, HOLD, start=30, speed=.4)
    rod_ = a.hold([rod((0, 0, 0), (0, 1.5, 1.6), .03, '#8A5236', r2=.012)], 'RightHand', 'LeftHand', ry=0)
    line = st.add([rod((0, 0, 0), (0, -1.1, 0), .008, INK)], outline=0)
    page = st.add(sheet_of_paper(.6, .74), outline=.012)
    drip = [st.add([ball(.05, '#9ADBE8', (0, 0, 0), sides=8)], outline=.008) for _ in range(5)]

    def move(t):
        a.place((-1.5, 0, 0), 80)
        x, y = 1.12 + .06 * math.sin(t * 6), 2.75
        st.move(line, (x, y, .35), 0, roll=5 * math.sin(t * 6))
        st.move(page, (x + .05, y - 1.85, .4), 14 * math.sin(t * 5), roll=6 * math.sin(t * 6))
        for i, e in enumerate(drip):
            st.move(e, (x - .2 + .11 * i, y - 1.9 - 1.3 * ((t * 2 + i * .23) % 1), .42))
        return dict(eye=mix((-.4, 1.4, 6.0), (-.1, 1.4, 5.0), ease(t)), target=(-.2, 1.4, 0), fov=50)
    return st, move


# --- Don Moretti --------------------------------------------------------------------------

def mansion(st):
    st.add(room('#EADFC6', '#9A7B4F', 13, 6, 6), outline=0)
    for x in (-3.6, 3.6):
        st.add(bar.column(), (x, 0, -2.0))
    st.add([box(2.0, 2.4, .08, GOLD, (0, 1.6, -2.85)), box(1.7, 2.1, .1, '#5B1F2A', (0, 1.75, -2.83))])


def m1():
    """Page six."""
    st = Stage('#EADFC6', .9, 2.2)
    mansion(st)
    a = actor(st, MORETTI, HOLD, start=20, speed=.4, page=True)
    actor(st, JIMMY, HOLD, (-1.9, 0, .5), 70, start=30, speed=.3, gun='gun_rifle')

    def move(t):
        a.place((1.2 + .02 * math.sin(t * 60), 0, 0), -50)
        return dict(eye=mix((-.4, 1.5, 6.0), (0, 1.5, 5.0), ease(t)), target=(-.2, 1.3, 0), fov=48)
    return st, move


def m2():
    """Lost at cards."""
    st = Stage('#EADFC6', .7, 1.8)
    mansion(st)
    a = actor(st, MORETTI, IDLE, start=60, speed=1.2)

    def move(t):
        a.place((0, 0, 0), 8 + 10 * math.sin(t * 6))
        return dict(eye=mix((-.4, 1.5, 3.6), (-.2, 1.6, 2.9), ease(t)), target=(0, 1.45, 0), fov=42, roll=-3)
    return st, move


def m3():
    """The house always wins."""
    st = Stage('#3A1B2A', .7, 1.8)
    st.add(room('#9C2F3E', '#5C1428', 12, 6, 6), outline=0)
    for x in (-3.3, -2.0, 2.0, 3.3):
        st.add(bar.slot_machine(), (x, 0, -1.9))
    st.add(bar.roulette_table(), (0, 0, 1.0))
    a = actor(st, LOUIE, CHEER, start=74, speed=1.2)
    st.lamp((0, 3.4, 2.0), '#FFD98A', 240)
    coins = [(st.add([cyl(.09, .025, GOLD, sides=12)], outline=.008), x, y, q) for x, y, q in np.random.RandomState(6).uniform((-3, 1.4, 0), (3, 4.6, 360), (22, 3))]

    def move(t):
        a.place((0, 0, -.6), 0)
        for e, x, y, q in coins:
            st.move(e, (x, y - 1.6 * t, .2), q + 300 * t, tilt=60 * math.sin(q + t * 6), roll=70)
        return dict(eye=mix((.3, 1.9, 6.0), (0, 1.8, 4.9), ease(t)), target=(0, 1.35, 0), fov=50)
    return st, move


# --- Tony ---------------------------------------------------------------------------------

def t1():
    """Who sold them?"""
    st = Stage('#3A1B2A', .8, 2.0)
    st.add(room('#9C2F3E', '#5C1428', 12, 6, 6), outline=0)
    for x in (-3.4, 3.4):
        st.add(bar.slot_machine(), (x, 0, -1.9))
    a = actor(st, LOUIE, HOLD, start=20, speed=.4, page=True)
    actor(st, JIMMY, HOLD, (-1.7, 0, .5), 65, start=30, speed=.3, gun='gun_grease')
    st.lamp((-1.5, 2.8, 3.2), '#FFE3B8', 220)

    def move(t):
        a.place((1.1, 0, 0), -40 + 8 * math.sin(t * 8))
        return dict(eye=mix((-.4, 1.5, 6.0), (0, 1.5, 5.0), ease(t)), target=(-.2, 1.35, 0), fov=48)
    return st, move


def t2():
    """Tony?!"""
    st = Stage('#C9303B', .9, 2.4)
    st.add([box(14, .2, 8, '#7D1C2C', (0, -.2, 0)), box(14, 7, .2, '#E0424B', (0, 0, -3))], outline=0)
    a = actor(st, JIMMY, CHEER, start=74, speed=1.6)

    def move(t):
        a.place((.03 * math.sin(t * 70), 0, 0), 0)
        return dict(eye=mix((0, 1.4, 4.6), (0, 1.55, 2.6), ease(t * 1.6)), target=(0, 1.5, 0), fov=44, roll=5)
    return st, move


def t3():
    """Business."""
    st = Stage('#2B2440', .8, 1.8)
    street(st, ('#3A3560', '#453F70', '#322D55'), night=True)
    a = actor(st, TONY, RUN, start=4, speed=1.5)
    a.hold([p.scale(.7) for p in bar.barrel()], 'RightHand', 'LeftHand', offset=(0, -.05, .22))
    st.lamp((0, 3.0, 3.0), '#FFC27A', 260)
    notes = [(st.add(sheet_of_paper(.3, .37), outline=.008), dx, y, q) for dx, y, q in np.random.RandomState(9).uniform((.4, .8, 0), (3.2, 2.4, 360), (7, 3))]

    def move(t):
        x = -2.6 + 3.2 * t
        a.place((x, 0, .6), 80)
        for e, dx, y, q in notes:
            st.move(e, (x - dx * (.4 + t), y + .2 * math.sin(t * 8 + q), .3), q + 160 * t, tilt=40 * math.sin(q), roll=30)
        return dict(eye=(-.6, 1.2, 5.6), target=(-.6, 1.3, 0), fov=50, roll=3)
    return st, move


# --- the end ------------------------------------------------------------------------------

def e1():
    """I just wanted my own bar."""
    st = Stage('#3A4A6A', .8, 2.0)
    st.add(room('#5C7FA8', '#6B4A3A', 12, 6, 6), outline=0)
    st.add(bar.still(), (3.4, 0, -1.4), -30)
    st.add(bar.barrel_stack(), (-3.8, 0, -1.6), 30)
    a = actor(st, TONY, CHEER, start=80, speed=.5)
    actor(st, JIMMY, HOLD, (-1.8, 0, .4), 75, start=30, speed=.3, gun='gun_pineapple')
    st.lamp((-1.5, 2.8, 3.2), '#FFE3B8', 220)

    def move(t):
        a.place((1.1 + .02 * math.sin(t * 60), 0, 0), -45)
        return dict(eye=mix((-.4, 1.5, 6.2), (0, 1.5, 5.2), ease(t)), target=(-.2, 1.4, 0), fov=50)
    return st, move


def e2():
    """The last page."""
    st = Stage('#3A2018', .8, 2.0)
    speakeasy(st, shelf=False)
    a = actor(st, JIMMY, HOLD, start=20, speed=.4, page=True)

    def move(t):
        a.place((0, 0, 0), 12)
        return dict(eye=mix((-.4, 1.6, 4.4), (-.2, 1.5, 3.2), ease(t)), target=(0, 1.35, 0), fov=42)
    return st, move


def e3():
    """Water."""
    st = Stage('#F2A93B', 1.0, 2.4)
    st.add([box(14, .2, 8, '#C46A2B', (0, -.2, 0)), box(14, 7, .2, '#F7B733', (0, 0, -3))], outline=0)
    n = actor(st, NONNA, IDLE, start=60)
    n.hold([cyl(.09, .26, '#BFEFFF', (0, 0, 0), top=.11, sides=14)], 'RightHand', offset=(0, -.02, .08))

    def move(t):
        n.place((0, 0, 0), -10 + 5 * math.sin(t * 5))
        return dict(eye=mix((.3, 1.5, 3.8), (.1, 1.5, 2.8), ease(t)), target=(0, 1.35, 0), fov=44)
    return st, move


def e4():
    """The bar is open."""
    st = Stage('#3A2018', .8, 2.0)
    speakeasy(st)
    st.add(bar.bar_counter(), (0, 0, -1.3))
    st.add(frame(True), (-3.6, 1.5, -2.75))
    t_ = actor(st, TONY, PUSH, (1.9, .2, -2.0), 0, start=20, speed=1.2)
    actor(st, NONNA, CHEER, (0, 0, .5), 0, start=70, speed=1.1)
    actor(st, JIMMY, CHEER, (-1.5, 0, .4), 12, start=82, speed=1.2)
    actor(st, GOON, CHEER, (-3.0, 0, 0), 20, start=94, speed=1.1)
    actor(st, SAL, CHEER, (3.2, 0, .1), -18, start=100, speed=1.1)
    confetti = [(st.add([box(.09, .012, .13, c)], outline=0), x, y, q) for c, (x, y, q) in zip((RED, GOLD, '#4FA3B8', '#58C76B') * 9, np.random.RandomState(7).uniform((-4, 1.6, 0), (4, 5.4, 360), (36, 3)))]

    def move(t):
        for e, x, y, q in confetti:
            st.move(e, (x + .2 * math.sin(q + t * 5), y - 1.6 * t, .9), q + 200 * t, tilt=50 * math.sin(q + t * 7), roll=50)
        return dict(eye=mix((.3, 1.7, 6.6), (0, 1.6, 5.5), ease(t)), target=(0, 1.45, 0), fov=54)
    return st, move


WIDE, TALL = (760, 460), (420, 540)
PANELS = dict(i1=((760, 400), 16, i1), i2=(TALL, 14, i2), i3=(TALL, 14, i3), i4=(WIDE, 14, i4), i5=((760, 420), 14, i5), i6=((440, 560), 12, i6), i7=((440, 560), 12, i7), i8=((760, 480), 16, i8), i9=((560, 700), 14, i9),
              s1=((760, 480), 14, s1), s2=(TALL, 12, s2), s3=((640, 560), 12, s3),
              d1=((760, 480), 12, d1), d2=((640, 640), 14, d2), d3=((760, 440), 14, d3),
              m1=((760, 480), 12, m1), m2=(TALL, 12, m2), m3=((640, 560), 14, m3),
              t1=((760, 480), 12, t1), t2=(TALL, 12, t2), t3=((640, 560), 14, t3),
              e1=((760, 420), 12, e1), e2=(TALL, 12, e2), e3=(TALL, 12, e3), e4=((760, 500), 16, e4))

COMIC_RED, YELLOW, WHITE = '#E8262F', '#FFD93B', '#FFFFFF'

WORDS = dict(
    i_best=('caption', "Nonna's moonshine.\nThe best in town.", 25), i_cheers=('left', 'CHEERS!', 28),
    i_recipe=('caption', 'Her recipe:\neight pages, top secret.', 22),
    i_tiptoe=('sound', 'tip toe tip toe', 26, WHITE), i_key=('caption', 'Who has a key?', 20),
    i_gone=('burst', 'JIMMYYYY!', 34), i_empty=('caption', 'Gone!', 25),
    i_crooks=('caption', 'Sold to eight crooks.\nOne page each.', 25),
    i_click=('sound', 'CLICK CLACK', 34, YELLOW), i_nobody=('left', 'Nobody steals\nfrom Nonna.', 23),
    i_bread=('right', 'And bring\nbread!', 26),
    i_brat=('sound', 'BRATATATAT!', 50, YELLOW), i_jump=('left', 'Whoa!', 26),
    i_jimmy=('sound', 'COUSIN JIMMY', 52, YELLOW), i_back=('caption', 'Eight bosses. Eight pages.\nOne very angry grandma.', 24),
    s_bang=('sound', 'BANG! BANG!', 44, COMIC_RED), s_miss=('left', 'Too slow!', 28),
    s_ok=('left', 'OK! OK!\nTake it!', 26),
    s_page=('caption', 'Page one: "First, take\na very clean bathtub."', 23), s_seven=('left', 'Seven to go.', 25),
    d_sea=('right', 'The sea took\nyour page!', 25),
    d_splash=('sound', 'SPLASH!', 60, '#8FE3FF'),
    d_wet=('caption', 'Page three.\nA little wet.', 25), d_thanks=('left', 'Thanks, sea.', 24),
    m_six=('right', 'Page six!\nTake it, take it!', 25),
    m_cards=('left', 'Seven? I lost\nit at cards...', 24),
    m_louie=('sound', "LUCKY LOUIE'S", 46, YELLOW), m_house=('caption', 'The house always wins. Until tonight.', 22),
    t_who=('right', 'Who sold us the pages?\nThe guy who pours\nyour drinks!', 22),
    t_tony=('burst', 'TONY?!', 44),
    t_sorry=('left', "Sorry, cousin!\nIt's just business!", 24), t_run=('caption', 'Page eight is running away.', 23),
    e_bar=('right', 'I only wanted\nmy own bar!', 24),
    e_secret=('caption', 'Page eight: "And the secret\ningredient is..."', 20),
    e_water=('left', 'Water.', 32),
    e_end=('sound', 'THE END', 52, YELLOW), e_tony=('caption', 'Tony washes the glasses. For thirty years.', 22))


def faces(folder):
    """The people of the story cards: heads on a clear background."""
    for name, look, ry in (('jimmy', JIMMY, 12), ('nonna', NONNA, 12), ('tony', TONY, 12)):
        st = Stage('#FFFFFF', .9, 2.4)
        st.scene.render.film_transparent = True
        a = actor(st, look, IDLE, start=60)
        a.place((0, 0, 0), ry)
        a.play(0)
        a.follow()
        st.shoot(os.path.join(folder, name + '.png'), (256, 256), (0, 1.55, 3.0), (0, 1.56, 0), 26, samples=24)
