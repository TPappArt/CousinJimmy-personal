"""Renders the panels of the comic trailers, with the people and models of the game.

    CLIPS=.../EpicHeist-personal/Assets/Models/Burglar
    python3 trailer.py shots [panel ...] [--every N] [--draft]    frames into /tmp/trailer/<panel>/
    python3 trailer.py pack [panel ...]                 film strips and words into the WebGL template
    python3 trailer.py words                            only the words
    python3 trailer.py faces                            heads for the story cards

CLIPS is the folder with the animations of Epic Heist, which has the same people. The scenes
are in story_panels.py, the page itself, with its layout and timing, is
Assets/WebGLTemplates/CousinJimmy/comic.js. It all works like the trailers of Epic Heist.
Positions are as in kit.py: y up, people look towards +z.
"""
import math
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

import kit
from kit import ball, box, cyl, rod

FRAMES = '/tmp/trailer'
CLIPS = os.environ.get('CLIPS', '')
OUT = os.path.join(kit.ROOT, 'Assets', 'WebGLTemplates', 'CousinJimmy', 'comic')
SKIN, INK, NAVY, GOLD, RED = '#F9C21C', '#16161D', '#2A3F73', '#F2B632', '#C9393B'
CLOTH = {'01 - Default': SKIN, '01 - Defaults': '#6B3A22', '02 - Defaultss': '#23252C', '03 - Default': '#5B4636', '04 - Default': INK,
         'Ceramic': '#8E2436', 'Solid Glass': '#F4EBD6', 'Wall Paints': '#F4EBD6'}


# --- stage --------------------------------------------------------------------------------

class Stage:
    """A scene that is moved by hand from frame to frame."""

    def __init__(self, sky, light=1.0, sun=2.6):
        import render
        self.r = render
        self.bpy = render.bpy
        render.reset(strength=light)
        self.scene = self.bpy.context.scene
        self.bpy.data.lights['sun'].energy = sun
        back = self.scene.world.node_tree.nodes['Background']
        back.inputs[0].default_value = (*render.linear(sky), 1)
        self.actors = []

    def group(self, objects):
        e = self.bpy.data.objects.new('group', None)
        self.scene.collection.objects.link(e)
        for o in objects:
            if o.parent is None:
                o.parent = e
        return e

    def add(self, parts, at=(0, 0, 0), ry=0, outline=.014):
        before = set(self.bpy.data.objects)
        self.r.add(parts)
        new = set(self.bpy.data.objects) - before
        for o in new:
            self.outline(o, outline)
        e = self.group(new)
        self.move(e, at, ry)
        return e

    def outline(self, o, thickness):
        """The black line around everything: a slightly larger shell, seen from the inside only."""
        if not thickness:
            return
        m = self.bpy.data.materials.get('outline')
        if m is None:
            m = self.bpy.data.materials.new('outline')
            m.use_nodes = True
            t = m.node_tree
            t.nodes.clear()
            out, mix, clear, black, geo = [t.nodes.new(n) for n in ('ShaderNodeOutputMaterial', 'ShaderNodeMixShader', 'ShaderNodeBsdfTransparent', 'ShaderNodeEmission', 'ShaderNodeNewGeometry')]
            path = t.nodes.new('ShaderNodeLightPath')
            hide = t.nodes.new('ShaderNodeMath')
            hide.operation = 'MULTIPLY'
            flip = t.nodes.new('ShaderNodeMath')
            flip.operation = 'SUBTRACT'
            flip.inputs[0].default_value = 1
            black.inputs[0].default_value = (.008, .008, .012, 1)
            t.links.new(geo.outputs['Backfacing'], flip.inputs[1])
            t.links.new(flip.outputs[0], hide.inputs[0])
            t.links.new(path.outputs['Is Camera Ray'], hide.inputs[1])
            t.links.new(hide.outputs[0], mix.inputs[0])
            t.links.new(clear.outputs[0], mix.inputs[1])
            t.links.new(black.outputs[0], mix.inputs[2])
            t.links.new(mix.outputs[0], out.inputs[0])
        self.bpy.context.view_layer.update()
        o.data.materials.append(m)
        s = o.modifiers.new('outline', 'SOLIDIFY')
        s.thickness = thickness / max(o.matrix_world.to_scale())
        s.offset = 1
        s.use_flip_normals = True
        s.use_rim = False
        s.material_offset = len(o.data.materials)

    def move(self, e, at=None, ry=None, scale=None, tilt=0, roll=0):
        if at is not None:
            e.location = (-at[0], -at[2], at[1])
        if ry is not None:
            e.rotation_euler = (math.radians(tilt), math.radians(roll), -math.radians(ry))
        if scale is not None:
            e.scale = (scale, ) * 3

    def actor(self, look, clip, start=1, speed=1.0, at=(0, 0, 0), ry=0):
        a = Actor(self, look, clip, start, speed)
        a.place(at, ry)
        self.actors.append(a)
        return a

    def lamp(self, at, color, power, size=.6):
        light = self.bpy.data.lights.new('lamp', 'POINT')
        light.energy, light.color, light.shadow_soft_size = power, self.r.linear(color), size
        o = self.bpy.data.objects.new('lamp', light)
        self.scene.collection.objects.link(o)
        o.location = (-at[0], -at[2], at[1])
        return light

    def shoot(self, path, res, eye, target, fov, roll=0, samples=10):
        from mathutils import Vector
        sc = self.scene
        cam = self.bpy.data.objects.get('eye')
        if cam is None:
            cam = self.bpy.data.objects.new('eye', self.bpy.data.cameras.new('eye'))
            sc.collection.objects.link(cam)
        cam.data.sensor_fit = 'HORIZONTAL'
        cam.data.angle = math.radians(fov)
        a, b = [Vector((-p[0], -p[2], p[1])) for p in (eye, target)]
        cam.location = a
        q = (b - a).to_track_quat('-Z', 'Y')
        cam.rotation_euler = q.to_euler()
        cam.rotation_euler.rotate_axis('Z', math.radians(roll))
        sc.camera = cam
        sc.render.resolution_x, sc.render.resolution_y = res
        sc.cycles.samples = samples
        sc.cycles.max_bounces = 3
        sc.cycles.transparent_max_bounces = 12
        sc.cycles.use_denoising = True
        sc.render.use_persistent_data = False
        sc.render.image_settings.file_format = 'PNG'
        sc.render.filepath = path
        self.bpy.ops.render.render(write_still=True)


class Actor:
    """A character from the game's own files, playing one of its animations."""

    def __init__(self, stage, look, clip, start, speed):
        self.stage, self.start, self.speed = stage, start, speed
        bpy = stage.bpy
        before = set(bpy.data.objects)
        bpy.ops.import_scene.fbx(filepath=os.path.join(CLIPS, clip + '.fbx'))
        new = set(bpy.data.objects) - before
        self.root = stage.group(new)
        self.arm = next(o for o in new if o.type == 'ARMATURE')
        self.action = self.arm.animation_data.action
        self.last = self.action.frame_range[1]
        stage.move(self.root, scale=4)
        colors = dict(CLOTH, **look.get('recolor', {}))
        for o in new:
            if o.type != 'MESH':
                continue
            name = o.name.split('.')[0]
            if name not in look['wear'] + ['Stickman']:
                bpy.data.objects.remove(o)
                continue
            for i, m in enumerate(o.data.materials):
                key = m.name.split('.')[0]
                color = colors[key]
                if name == 'Stickman':
                    color = SKIN
                elif name in ('Beard1', 'Mustach', 'Shoes_2') and key == '02 - Defaultss':
                    color = '#5A3420' if name != 'Shoes_2' else '#23252C'
                o.data.materials[i] = stage.r.material(color)
            stage.outline(o, .016)
        self.held = []
        if look.get('eyes'):
            self.hold(eyes(look.get('angry')), 'Head', upright=True)

    def hold(self, parts, *bones, offset=(0, 0, 0), upright=False, ry=0):
        """Something that follows a bone, or the middle between two hands."""
        e = self.stage.add(parts, outline=.01)
        self.held.append((e, bones, offset, upright, ry))
        return e

    def place(self, at, ry):
        self.at, self.ry = at, ry
        self.stage.move(self.root, at, ry)

    def play(self, seconds):
        """Sets the animation; everything is timed in seconds, the clips have 30 frames in one."""
        frame = self.start + seconds * 30 * self.speed
        span = self.last - 1
        self.arm.animation_data.action = self.action
        self.stage.scene.frame_set(int(1 + (frame - 1) % span), subframe=frame % 1)

    def follow(self):
        from mathutils import Matrix
        self.stage.bpy.context.view_layer.update()
        for e, bones, offset, upright, ry in self.held:
            places = [self.arm.matrix_world @ self.arm.pose.bones['mixamorig:' + b].matrix for b in bones]
            middle = sum((p.translation for p in places[1:]), places[0].translation.copy()) / len(places)
            turn = Matrix.Rotation(-math.radians(self.ry + ry), 4, 'Z')
            if upright:  # turns with the head, whose own z axis points to the top of it
                turn = places[0].to_quaternion().to_matrix().to_4x4()
            shift = turn @ Matrix.Translation((-offset[0], -offset[2], offset[1]))
            e.matrix_world = Matrix.Translation(middle) @ shift


def eyes(angry=False):
    out = []
    for s in (-1, 1):
        out += [ball(.075, '#FFFFFF', (s * .105, .27, .235), sides=12), ball(.04, INK, (s * .095, .265, .3), sides=10)]
        a, b = ((s * .04, .33, .32), (s * .2, .4, .27)) if angry else ((s * .05, .385, .3), (s * .18, .395, .27))
        out.append(rod(a, b, .02, '#5A3420'))
    return out


def star_field(seed, x0, x1, y0, y1, z, n=26):
    r = np.random.RandomState(seed)
    return [box(s, s, .02, '#FFF6C9', (r.uniform(x0, x1), r.uniform(y0, y1), z), glow=True) for s in r.uniform(.03, .09, n)]


def room(wall, floor, w=9, h=5, d=6):
    return [box(w, .2, d, floor, (0, -.2, 0)), box(w, h, .2, wall, (0, 0, -d / 2)), box(w, .35, .1, INK, (0, 0, -d / 2 + .12)), box(.2, h, d, wall, (-w / 2, 0, 0))]


def police_car():
    out = [box(1.7, .5, 3.9, '#F4F6FA', (0, .32, 0), .14), box(1.74, .3, 1.5, NAVY, (0, .42, .0), .03), box(1.45, .55, 1.9, '#F4F6FA', (0, .8, -.2), .16), box(1.35, .36, 1.96, '#22304F', (0, .86, -.2), .05), box(1.5, .3, 1.2, '#22304F', (0, .88, -.2), .04)]
    out += [cyl(.36, .22, INK, sides=16).turn(rz=90).move(s * .95 + .1, .36, z) for s in (-1, 1) for z in (-1.2, 1.2)] + [cyl(.18, .24, '#C9D0DA', sides=12).turn(rz=90).move(s * .96 + .11, .36, z) for s in (-1, 1) for z in (-1.2, 1.2)]
    out += [ball(.13, '#FFF6C9', (s * .6, .62, 1.9), sides=10, glow=True) for s in (-1, 1)] + [box(1.2, .1, .2, INK, (0, .45, 1.93), .02), box(1.0, .06, .3, INK, (0, 1.34, -.2))]
    return out


def siren(color, x):
    return [box(.42, .18, .28, color, (x, 1.4, -.2), .05, glow=True)]


def ease(t):
    t = min(max(t, 0), 1)
    return 1 - (1 - t) ** 3


def mix(a, b, t):
    return tuple(p + (q - p) * t for p, q in zip(a, b))


FPS = 12


def shots(names, panels, every=1):
    for name in names or panels:
        size, count, setup = panels[name]
        os.makedirs(os.path.join(FRAMES, name), exist_ok=True)
        st, frame = setup()
        for i in range(0, count, every):
            t = i / (count - 1)
            view = frame(t)
            for a in st.actors:
                a.play(i / FPS)
            for a in st.actors:
                a.follow()
            st.shoot(os.path.join(FRAMES, name, '%02d.png' % i), size, **view)


# --- words --------------------------------------------------------------------------------

FONT = os.path.join(kit.ROOT, 'Assets', 'Fonts', 'Odin Rounded - Bold.otf')
COMIC_RED, YELLOW = '#E8262F', '#FFD93B'

# WORDS, name: (kind, text, letter size), are in story_panels.py. The page puts them on the panels.


def word(kind, text, size, color=None):
    """Draws one bubble at three times its size on the page."""
    k = 3
    font = ImageFont.truetype(FONT, size * k)
    probe = ImageDraw.Draw(Image.new('L', (8, 8)))
    x0, y0, x1, y1 = probe.multiline_textbbox((0, 0), text, font=font, align='center', spacing=6 * k)
    w, h, line = int(x1 - x0), int(y1 - y0), 4 * k
    if kind == 'sound':
        edge = max(3, size // 9) * k
        im = Image.new('RGBA', (w + 4 * edge, h + 4 * edge))
        d = ImageDraw.Draw(im)
        at = (2 * edge - x0, 2 * edge - y0)
        d.text((at[0] + edge * .6, at[1] + edge * .7), text, font=font, fill=INK, stroke_width=edge, stroke_fill=INK)
        d.text(at, text, font=font, fill=color, stroke_width=edge, stroke_fill=INK)
        d.text(at, text, font=font, fill=color)
        return im
    px, py = (16 * k, 12 * k) if kind == 'caption' else (24 * k, 17 * k)
    if kind == 'burst':
        px, py = int(w * .22) + 22 * k, int(h * .5) + 20 * k
    W, H = w + 2 * px, h + 2 * py
    tail = 26 * k if kind in ('left', 'right') else 0
    im = Image.new('RGBA', (W + 2 * k, H + tail + 2 * k))
    d = ImageDraw.Draw(im)
    if kind == 'caption':
        d.rectangle((0, 0, W, H), fill=YELLOW, outline=INK, width=line)
    elif kind == 'burst':
        n = 16
        for grow, c in ((1, INK), (.93, YELLOW), (.82, '#FFFFFF')):
            d.polygon([(W / 2 + math.cos(math.pi * i / n) * grow * (1 if i % 2 == 0 else .76) * W / 2, H / 2 + math.sin(math.pi * i / n) * grow * (1 if i % 2 == 0 else .74) * H / 2) for i in range(2 * n)], fill=c)
    else:
        a = W * (.3 if kind == 'left' else .7)
        s = -1 if kind == 'left' else 1
        tip = (a + s * 20 * k, H + tail - k)
        d.polygon([(a - 13 * k, H - 14 * k), (a + 13 * k, H - 14 * k), tip], fill=INK)
        d.rounded_rectangle((0, 0, W, H), min(W, H) * .42, fill='#FFFFFF', outline=INK, width=line)
        d.polygon([(a - 13 * k + 1.6 * line, H - 2 * line), (a + 13 * k - 1.6 * line, H - 2 * line), (tip[0] - s * 5 * k, tip[1] - 10 * k)], fill='#FFFFFF')
    d.multiline_text((px - x0, py - y0), text, font=font, fill=COMIC_RED if kind == 'burst' else INK, align='center', spacing=6 * k)
    return im


# --- files for the page -------------------------------------------------------------------

def comic_ink(im):
    """Printed look: dots in the dark parts."""
    a = np.asarray(im.convert('RGB')).copy()
    light = np.asarray(im.convert('L')).astype(np.int16)
    y, x = np.mgrid[:a.shape[0], :a.shape[1]]
    step = 6
    u, v = (x + y) % step, (x - y) % step
    dot = (u - step // 2) ** 2 + (v - step // 2) ** 2
    dark = (light < 92) & (dot <= np.clip((92 - light) // 16, 0, 5))
    a[dark] = (a[dark] * .72).astype(np.uint8)
    return Image.fromarray(a)


def pack(names, panels, all_words):
    os.makedirs(OUT, exist_ok=True)
    for name in names or panels:
        size, count, _ = panels[name]
        across = 4
        strip = Image.new('RGB', (size[0] * across, size[1] * math.ceil(count / across)))
        for i in range(count):
            strip.paste(comic_ink(Image.open(os.path.join(FRAMES, name, '%02d.png' % i))), (i % across * size[0], i // across * size[1]))
        strip.save(os.path.join(OUT, name + '.webp'), quality=72, method=5)
    words(all_words)


def words(all_words):
    os.makedirs(OUT, exist_ok=True)
    for name, spec in all_words.items():
        im = word(*spec)
        im.resize((im.width * 2 // 3, im.height * 2 // 3), Image.LANCZOS).save(os.path.join(OUT, name + '.webp'), quality=88)


if __name__ == '__main__':
    import story_panels
    from story_panels import PANELS, WORDS
    args = sys.argv[2:]
    every = 1
    if '--draft' in args:
        args.remove('--draft')
        for name, (size, count, setup) in PANELS.items():
            PANELS[name] = ((size[0] // 2, size[1] // 2), count, setup)
    if '--every' in args:
        every = int(args[args.index('--every') + 1])
        del args[args.index('--every'):args.index('--every') + 2]
    if sys.argv[1] == 'shots':
        shots(args, PANELS, every)
    elif sys.argv[1] == 'pack':
        pack(args, PANELS, WORDS)
    elif sys.argv[1] == 'words':
        words(WORDS)
    elif sys.argv[1] == 'faces':
        folder = os.path.join(kit.ROOT, 'Assets', 'Resources', 'Faces')
        os.makedirs(folder, exist_ok=True)
        story_panels.faces(folder)
