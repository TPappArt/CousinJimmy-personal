"""The hats of Jimmy's outfits, the suitcase they come in and the bullseye around a grenade.

Run `python3 outfits.py` to write Assets/Resources/Models/Props.
`python3 outfits.py out.png man.blend` shows every outfit of Assets/Scripts/Guns/Outfits.cs. The
.blend file is PlayerCharacterT.fbx, opened and saved with Blender. The origin of a hat is the
head bone of a man of 1.84 m.
"""
import math
import os
import re
import sys

from bar_props import BRASS, CREAM, GOLD, INK, RED
from kit import ball, box, cyl, lathe, ring, rod, save

HERE = os.path.dirname(os.path.abspath(__file__))


def tilted(parts, by=-6):
    return [p.turn(rx=by) for p in parts]


def top_hat(color, band):
    return tilted([cyl(.43, .035, color, (0, .37, 0), sides=22), cyl(.275, .42, color, (0, .39, 0), top=.3, sides=22), cyl(.29, .1, band, (0, .4, 0), top=.292, sides=22)])


def lucky_hat():
    green = '#1F8A4C'
    out = top_hat(green, INK)
    return out + tilted([box(.17, .15, .04, GOLD, (0, .375, .28), .02), box(.09, .075, .045, INK, (0, .412, .283))])


def crown():
    out = [cyl(.33, .13, GOLD, (0, .31, 0), top=.345, sides=20), ring(.335, .028, '#FFE28A', (0, .32, 0), sides=20), cyl(.29, .2, '#8E2436', (0, .32, 0), top=.2, sides=16)]
    for i in range(8):
        a = i * math.pi / 4
        x, z = math.sin(a) * .335, math.cos(a) * .335
        out += [cyl(.085, .2, GOLD, (x, .42, z), top=.012, sides=6), ball(.042, RED if i % 2 else '#4A8BE6', (x, .64, z), sides=8)]
    return tilted(out, -4)


def hard_hat():
    yellow = '#FFC22E'
    return tilted([cyl(.4, .035, yellow, (0, .3, .05), sides=22), lathe([(.345, .31), (.34, .44), (.28, .58), (.15, .67), (.001, .69)], yellow, sides=22), box(.09, .06, .56, '#F29A1F', (0, .64, 0), .03), cyl(.075, .05, CREAM, (0, 0, 0), sides=14).turn(rx=90).move(0, .46, .32)])


def boater():
    straw = '#F0D58C'
    return tilted([cyl(.47, .035, straw, (0, .35, 0), sides=24), cyl(.31, .19, straw, (0, .37, 0), sides=24), cyl(.32, .085, '#E8506A', (0, .39, 0), sides=24)])


def chef_hat():
    white = '#FFFFFF'
    puffs = [ball(.17, white, (math.sin(i * math.pi / 3) * .2, .62, math.cos(i * math.pi / 3) * .2), sides=12) for i in range(6)]
    return tilted([cyl(.31, .24, white, (0, .32, 0), top=.33, sides=20), ball(.22, white, (0, .7, 0), sides=12)] + puffs, -4)


def fez():
    return tilted([cyl(.27, .33, '#B3202E', (0, .37, 0), top=.2, sides=20), cyl(.03, .04, INK, (0, .7, 0), sides=8), rod((0, .725, 0), (.2, .72, .05), .014, INK), rod((.2, .72, .05), (.27, .5, .07), .014, INK), cyl(.035, .1, GOLD, (.27, .42, .07), top=.02, sides=8)])


def santa_hat():
    red, white = '#D3242F', '#FFFFFF'
    out = [cyl(.33, .12, white, (0, .3, 0), sides=20), cyl(.31, .26, red, (0, .4, 0), top=.2, sides=18)]
    return tilted(out + [rod((0, .62, 0), (.17, .78, -.08), .16, red), rod((.17, .78, -.08), (.36, .62, -.12), .1, red), ball(.1, white, (.41, .54, -.13), sides=12)])


def suitcase():
    """Somebody packed in a hurry: a sleeve hangs out."""
    leather, dark = '#B9713A', '#5E3722'
    out = [box(1.3, .86, .34, leather, (0, 0, 0), .07), box(1.34, .05, .36, dark, (0, .5, 0))]
    out += [box(.13, .88, .37, dark, (x, -.01, 0), .02) for x in (-.4, .4)] + [box(.12, .13, .4, GOLD, (x, .44, 0), .02) for x in (-.4, .4)]
    out += [rod((-.16, .85, 0), (-.16, 1.02, 0), .035, dark), rod((.16, .85, 0), (.16, 1.02, 0), .035, dark), rod((-.18, 1.02, 0), (.18, 1.02, 0), .045, dark)]
    out += [box(.17, .3, .06, '#4A8BE6', (.12, .24, s * .19), .02) for s in (-1, 1)] + [box(.18, .06, .07, '#FFFFFF', (.12, .2, s * .19), .01) for s in (-1, 1)]
    return out


def bullseye():
    """Rings to aim at. The camera looks along +z, at the back of it."""
    out = [ring(.86, .075, RED, sides=28).turn(rx=90), ring(.7, .075, '#FFFFFF', sides=28).turn(rx=90), ring(.54, .075, RED, sides=28).turn(rx=90)]
    out += [box(*size, .06, '#FFFFFF', at) for size, at in (((.05, .26), (0, .88, 0)), ((.05, .26), (0, -1.14, 0)), ((.26, .05), (1.01, -.025, 0)), ((.26, .05), (-1.01, -.025, 0)))]
    for p in out:
        p.glow = True
    return out


MODELS = dict(hat_top=lambda: top_hat(INK, RED), hat_top_white=lambda: top_hat('#F4EBD6', GOLD), hat_lucky=lucky_hat, crown=crown, hard_hat=hard_hat, boater=boater, chef_hat=chef_hat,
              fez=fez, santa_hat=santa_hat, suitcase=suitcase, bullseye=bullseye)


def outfits():
    text = open(os.path.join(HERE, '../../Assets/Scripts/Guns/Outfits.cs')).read()
    for line in re.findall(r'new Outfit \{ (.*) \}', text):
        yield {k: s if s or not n else int(n) for k, s, n in re.findall(r'(\w+) = (?:"([^"]*)"|(\d+))', line)}


def preview(path, man):
    import bpy
    import render as r
    bpy.ops.wm.open_mainfile(filepath=man)
    graph, meshes = bpy.context.evaluated_depsgraph_get(), {}
    for o in [o for o in bpy.data.objects if o.type == 'MESH']:
        meshes[o.name] = (bpy.data.meshes.new_from_object(o.evaluated_get(graph)), o.matrix_world.copy())
    rig = next(o for o in bpy.data.objects if o.type == 'ARMATURE')
    head = rig.matrix_world @ next(b for b in rig.pose.bones if b.name.endswith('Head')).head
    keep = {n: (m.copy(), w) for n, (m, w) in meshes.items()}
    head, scale = head.copy(), .478 / 1.84
    for o in list(bpy.data.objects):
        bpy.data.objects.remove(o)
    sc = bpy.context.scene
    light = bpy.data.objects.new('sun', bpy.data.lights.new('sun', 'SUN'))
    light.data.energy, light.rotation_euler = 2.6, (.75, .3, .5)
    sc.collection.objects.link(light)
    sc.render.engine, sc.cycles.samples, sc.view_settings.view_transform = 'CYCLES', 6, 'Standard'
    sc.world = bpy.data.worlds.new('w')
    sc.world.use_nodes = True
    sc.world.node_tree.nodes['Background'].inputs[0].default_value = (.5, .55, .6, 1)

    def put(name, colors, x, z):
        mesh = keep[name][0].copy()
        # Unity counts the materials in the order in which the faces use them.
        order = list(dict.fromkeys(p.material_index for p in mesh.polygons))
        for n, i in enumerate(order):
            mesh.materials[i] = r.material(colors[min(n, len(colors) - 1)])
        o = bpy.data.objects.new(name, mesh)
        o.matrix_world = keep[name][1]
        o.location.x += x
        o.location.z += z
        sc.collection.objects.link(o)

    for n, o in enumerate(outfits()):
        x, z = (n % 6) * .42, -(n // 6) * .68
        put('Stickman', ['#FFD9A0'], x, z)
        for part, names in (('Suit', ['Outfit2_Suit', 'Outfit3_Suit', 'Outfit1_Suit']), ('Pants', ['Outfit3_Pants', 'Outfit2_Pants', 'Outfit1_Pants']), ('Shoes', ['Shooes_2', 'Shooes_3', 'Shooes_1']), ('Hat', [None, 'Hat_01', 'Hat_02', 'Hat_03'])):
            name = names[o.get(part, 0)]
            if name:
                put(name, o.get(part + 'Colors', '#777777').split(), x, z)
        if 'HatModel' in o:
            before = set(bpy.data.objects)
            r.add([p.scale(scale) for p in MODELS[o['HatModel']]()])
            for new in set(bpy.data.objects) - before:
                new.location = (head.x + x, head.y, head.z + z)
    cam = bpy.data.objects.new('c', bpy.data.cameras.new('c'))
    cam.data.type, cam.data.ortho_scale = 'ORTHO', 2.55
    cam.location, cam.rotation_euler = (1.05, -5, -.42), (math.pi / 2, 0, 0)
    sc.collection.objects.link(cam)
    sc.camera = cam
    sc.render.resolution_x, sc.render.resolution_y, sc.render.filepath = 1300, 1080, path
    bpy.ops.render.render(write_still=True)


if __name__ == '__main__':
    if len(sys.argv) > 2:
        preview(os.path.abspath(sys.argv[1]), os.path.abspath(sys.argv[2]))
    else:
        print(sum(save('Props/' + n, f()) for n, f in MODELS.items()), 'triangles in', len(MODELS), 'models')
