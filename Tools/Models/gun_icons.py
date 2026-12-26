"""Draws the pictures of the guns for the gun cabinet into Assets/Resources/Icons (needs `pip install bpy`).

The first three guns are the original FBX files, which are written as text, the others come from bar_props.py.
"""
import os
import re
import sys

import numpy as np
from kit import ROOT, Part

import bar_props

ICONS = os.path.join(ROOT, 'Assets', 'Resources', 'Icons')
BLACK, BROWN = '#3B3B35', '#784A1A'

# The colours of the originals by material number. They point the other way than the new ones.
ORIGINAL = dict(PistolLugger=(BROWN, BLACK), TommyGun=(BLACK, '#4A4F4A', BROWN), Pistol=(BROWN, BLACK))
GUNS = ['PistolLugger', 'TommyGun', 'Pistol', 'gun_sawed_off', 'gun_whisper', 'gun_rifle', 'gun_grease', 'gun_pineapple']


# One in each hand: the number of the picture, and of the gun that is on it twice.
TWINS = {8: 2, 9: 3, 10: 1}


def numbers(text, name):
    block = re.search(r'\b' + name + r': (?:\*\d+ \{\s*a: )?([-\d.,\seE+]+)', text)
    return [float(x) for x in block.group(1).replace('\n', '').split(',') if x.strip()]


def original(name):
    with open(os.path.join(ROOT, 'Assets', 'Models', 'GunModels', name + '.FBX'), errors='ignore') as f:
        text = f.read()
    v = np.array(numbers(text, 'Vertices')).reshape(-1, 3)
    faces, face = [], []
    for i in numbers(text, 'PolygonVertexIndex'):
        i = int(i)
        face.append(i if i >= 0 else -i - 1)
        if i < 0:
            faces.append(tuple(face))
            face = []
    at = text.index('LayerElementMaterial:')
    slots = [int(x) for x in numbers(text[at:], 'Materials')]
    slots = slots if len(slots) == len(faces) else slots[:1] * len(faces)
    # Longest side along z, second longest up, and as long as the other guns.
    order = np.argsort(-np.ptp(v, axis=0))
    v = v[:, [order[2], order[1], order[0]]]
    v = (v - (v.max(0) + v.min(0)) / 2) / np.ptp(v[:, 2])
    return v, faces, slots


def parts(name):
    if name in bar_props.GUNS:
        return bar_props.GUNS[name]()
    v, faces, slots = original(name)
    v = v * np.array([-1, 1, -1])
    out = []
    for slot in sorted(set(slots)):
        out.append(Part(v, [q for q, s in zip(faces, slots) if s == slot], ORIGINAL[name][slot], 25))
    return out


def main():
    import render as r
    for i, name in enumerate(GUNS):
        r.reset()
        p = parts(name)
        every = np.concatenate([q.v for q in p])
        low, high = every.min(0), every.max(0)
        r.add(p)
        size = max(high[2] - low[2], (high[1] - low[1]) * 1.6) * 1.1
        r.shoot(os.path.join(sys.argv[1] if len(sys.argv) > 1 else ICONS, 'gun_%d.png' % i), (low + high) / 2, size, 80, 12, (320, 200), transparent=True, samples=24)

    from PIL import Image
    folder = sys.argv[1] if len(sys.argv) > 1 else ICONS
    for i, one in TWINS.items():
        gun = Image.open(os.path.join(folder, 'gun_%d.png' % one)).convert('RGBA')
        small, both = gun.resize((272, 170), Image.LANCZOS), Image.new('RGBA', gun.size)
        for at in ((40, 2), (4, 30)):
            layer = Image.new('RGBA', gun.size)
            layer.paste(small, at)
            both = Image.alpha_composite(both, layer)
        both.save(os.path.join(folder, 'gun_%d.png' % i))


if __name__ == '__main__':
    main()
