"""Renders kit models with Blender's Python module (pip install bpy). Used for icons and previews."""
import math
import os
import sys

import numpy as np

sys.path.insert(0, os.environ.get('BPY_PATH', ''))
import bpy  # noqa: E402
from mathutils import Vector  # noqa: E402

import kit  # noqa: E402


def linear(c):
    c = c.lstrip('#')
    f = [int(c[i:i + 2], 16) / 255 for i in (0, 2, 4)]
    return tuple(x / 12.92 if x <= .04045 else ((x + .055) / 1.055) ** 2.4 for x in f)


def to_blender(v):
    v = np.asarray(v, float)
    return np.stack([-v[:, 0], -v[:, 2], v[:, 1]], 1)


def reset(sky='#8EC9F0', strength=1.0):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sc = bpy.context.scene
    sc.render.engine = 'CYCLES'
    sc.cycles.samples = 16
    sc.cycles.use_denoising = False
    sc.view_settings.view_transform = 'Standard'
    w = bpy.data.worlds.new('w')
    sc.world = w
    w.use_nodes = True
    bg = w.node_tree.nodes['Background']
    bg.inputs[0].default_value = (.75, .85, 1, 1)
    bg.inputs[1].default_value = .55 * strength
    light = bpy.data.lights.new('sun', 'SUN')
    light.energy = 2.6
    light.angle = .02
    o = bpy.data.objects.new('sun', light)
    sc.collection.objects.link(o)
    o.rotation_euler = (math.radians(42), math.radians(18), math.radians(28))


def material(color, glow=False):
    key = color + ('g' if glow else '')
    if key in bpy.data.materials:
        return bpy.data.materials[key]
    m = bpy.data.materials.new(key)
    m.use_nodes = True
    b = m.node_tree.nodes['Principled BSDF']
    b.inputs['Base Color'].default_value = (*linear(color), 1)
    b.inputs['Roughness'].default_value = .85
    if glow:
        b.inputs['Emission Color'].default_value = (*linear(color), 1)
        b.inputs['Emission Strength'].default_value = 1
    return m


def add(parts, at=(0, 0, 0), ry=0):
    r = kit.rot(0, ry, 0)
    for (color, glow), (v, n, t, w) in kit.bake(parts).items():
        me = bpy.data.meshes.new('m')
        p = np.array(v) @ r.T + np.array(at)
        me.from_pydata(to_blender(p).tolist(), [], [list(reversed(x)) for x in t])
        me.polygons.foreach_set('use_smooth', [True] * len(me.polygons))
        me.normals_split_custom_set_from_vertices(to_blender(np.array(n) @ r.T).tolist())
        me.materials.append(material(color, glow))
        bpy.context.scene.collection.objects.link(bpy.data.objects.new('o', me))


def shoot(path, target, size, yaw=25, pitch=20, res=(400, 400), ortho=True, transparent=False, samples=None, fov=None):
    sc = bpy.context.scene
    cam = bpy.data.cameras.new('c')
    if ortho:
        cam.type = 'ORTHO'
        cam.ortho_scale = size
    elif fov:
        cam.sensor_fit = 'VERTICAL'
        cam.angle = math.radians(fov)
    o = bpy.data.objects.new('c', cam)
    sc.collection.objects.link(o)
    y, p = math.radians(yaw), math.radians(pitch)
    d = np.array([math.sin(y) * math.cos(p), math.sin(p), math.cos(y) * math.cos(p)])
    t = Vector(to_blender([target])[0])
    o.location = t + Vector(to_blender([d])[0]) * (20 if ortho else size)
    o.rotation_euler = (t - o.location).to_track_quat('-Z', 'Y').to_euler()
    sc.camera = o
    sc.render.resolution_x, sc.render.resolution_y = res
    sc.render.film_transparent = transparent
    if samples:
        sc.cycles.samples = samples
    sc.render.filepath = path
    bpy.ops.render.render(write_still=True)
