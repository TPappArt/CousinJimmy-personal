"""Low-poly modelling kit for Cousin Jimmy.

Models are written in Unity coordinates (x right, y up, z towards the van / the viewer)
and in metres, out of flat-coloured parts, the same way the original models look.
`save` writes the small binary format that Assets/Scripts/Models/ModelLibrary.cs reads.
"""
import math
import os
import struct

import numpy as np

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
OUT = os.path.join(ROOT, 'Assets', 'Resources', 'Models')


def rot(rx=0, ry=0, rz=0):
    """Rotation matrix, degrees, applied in the order z, x, y (like Unity)."""
    a, b, c = (math.radians(v) for v in (rx, ry, rz))
    x = np.array([[1, 0, 0], [0, math.cos(a), -math.sin(a)], [0, math.sin(a), math.cos(a)]])
    y = np.array([[math.cos(b), 0, math.sin(b)], [0, 1, 0], [-math.sin(b), 0, math.cos(b)]])
    z = np.array([[math.cos(c), -math.sin(c), 0], [math.sin(c), math.cos(c), 0], [0, 0, 1]])
    return y @ x @ z


class Part:
    """Polygons of one colour. Faces are wound so their normal (right-hand rule) points out."""

    def __init__(self, verts, faces, color, smooth=40, weights=None, glow=False):
        self.v = np.array(verts, float).reshape(-1, 3)
        self.f = [tuple(f) for f in faces]
        self.color = color
        self.smooth = smooth
        self.w = weights  # list of {bone: weight}, one per vertex
        self.glow = glow

    def move(self, x=0, y=0, z=0):
        self.v = self.v + np.array([x, y, z], float)
        return self

    def turn(self, rx=0, ry=0, rz=0, about=(0, 0, 0)):
        c = np.array(about, float)
        self.v = (self.v - c) @ rot(rx, ry, rz).T + c
        return self

    def scale(self, x=1, y=None, z=None, about=(0, 0, 0)):
        c = np.array(about, float)
        self.v = (self.v - c) * np.array([x, x if y is None else y, x if z is None else z]) + c
        return self

    def bend(self, fn):
        """Moves every vertex with fn(x, y, z) -> (x, y, z)."""
        self.v = np.array([fn(*p) for p in self.v], float)
        return self

    def bone(self, *names):
        """Ties the whole part to one bone, or evenly to two."""
        self.w = [{n: 1.0 / len(names) for n in names} for _ in self.v]
        return self

    def bone_by(self, fn):
        self.w = [fn(*p) for p in self.v]
        return self

    def copy(self, color=None):
        return Part(self.v.copy(), list(self.f), color or self.color, self.smooth,
                    None if self.w is None else [dict(w) for w in self.w], self.glow)

    def mirror(self):
        """A copy mirrored left to right."""
        p = self.copy()
        p.v[:, 0] *= -1
        p.f = [tuple(reversed(f)) for f in p.f]
        if p.w:
            swap = lambda n: n.replace('Left', '#').replace('Right', 'Left').replace('#', 'Right')
            p.w = [{swap(n): k for n, k in w.items()} for w in p.w]
        return p


def box(w, h, d, color, at=(0, 0, 0), bevel=0.0, **k):
    """A box standing on `at` (centre of its underside)."""
    x, y, z = w / 2, h / 2, d / 2
    if bevel <= 0:
        v = [(sx * x, sy * y, sz * z) for sx in (-1, 1) for sy in (-1, 1) for sz in (-1, 1)]
        f = [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)]
    else:
        b = min(bevel, x * .99, y * .99, z * .99)
        v, index = [], {}
        for sx in (-1, 1):
            for sy in (-1, 1):
                for sz in (-1, 1):
                    for a in range(3):
                        p = [sx * (x - b), sy * (y - b), sz * (z - b)]
                        p[a] = (sx * x, sy * y, sz * z)[a]
                        index[(sx, sy, sz, a)] = len(v)
                        v.append(p)
        f = []
        for a in range(3):
            o = [i for i in range(3) if i != a]
            for s in (-1, 1):
                quad = []
                for i, j in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
                    c = [0, 0, 0]
                    c[a], c[o[0]], c[o[1]] = s, i, j
                    quad.append(index[(*c, a)])
                f.append(quad)
            for i in (-1, 1):
                for j in (-1, 1):
                    q = []
                    for s, face in ((-1, 0), (1, 0), (1, 1), (-1, 1)):
                        c = [0, 0, 0]
                        c[a], c[o[0]], c[o[1]] = s, i, j
                        q.append(index[(*c, o[face])])
                    f.append(q)
        for sx in (-1, 1):
            for sy in (-1, 1):
                for sz in (-1, 1):
                    f.append([index[(sx, sy, sz, a)] for a in range(3)])
        f = _outward(np.array(v), f)
    k.setdefault('smooth', 0)
    return Part(v, f, color, **k).move(at[0], at[1] + h / 2, at[2])


def _outward(v, faces):
    out = []
    for f in faces:
        p = v[list(f)]
        n = np.cross(p[1] - p[0], p[2] - p[0])
        out.append(tuple(f) if n @ p.mean(0) >= 0 else tuple(reversed(f)))
    return out


def lathe(profile, color, at=(0, 0, 0), sides=14, smooth=40, arc=360, cap=True, **k):
    """Spins (radius, height) points, listed bottom to top on the outside, round the y axis."""
    full = arc >= 360
    n = sides if full else sides + 1
    v, f = [], []
    for r, y in profile:
        for i in range(n):
            a = math.radians(arc) * i / sides
            v.append((max(r, 1e-4) * math.sin(a), y, max(r, 1e-4) * math.cos(a)))
    for j in range(len(profile) - 1):
        for i in range(sides):
            a, b = j * n + i, j * n + (i + 1) % n
            f.append((a, b, b + n, a + n))
    if cap and full:
        if profile[0][0] > 1e-3:
            f.append(tuple(reversed(range(n))))
        if profile[-1][0] > 1e-3:
            f.append(tuple(range((len(profile) - 1) * n, len(profile) * n)))
    return Part(v, f, color, smooth, **k).move(*at)


def cyl(r, h, color, at=(0, 0, 0), top=None, sides=14, **k):
    return lathe([(r, 0), (r if top is None else top, h)], color, at, sides, **k)


def ball(r, color, at=(0, 0, 0), sides=12, rings=7, lo=-90, hi=90, **k):
    pts = [(r * math.cos(math.radians(a)), r * math.sin(math.radians(a))) for a in np.linspace(lo, hi, rings)]
    k.setdefault('smooth', 60)
    return lathe(pts, color, at, sides, **k)


def rod(a, b, r, color, sides=8, r2=None, **k):
    """A round bar from a to b."""
    a, b = np.array(a, float), np.array(b, float)
    d = b - a
    h = np.linalg.norm(d)
    p = lathe([(r, 0), (r if r2 is None else r2, h)], color, sides=sides, **k)
    y = d / h
    x = np.cross(y, (0, 0, 1) if abs(y[2]) < .9 else (1, 0, 0))
    x /= np.linalg.norm(x)
    m = np.array([x, y, np.cross(x, y)]).T
    p.v = p.v @ m.T + a
    return p


def ring(r, t, color, at=(0, 0, 0), sides=16, around=6, arc=360, **k):
    """A torus lying flat, centre `at`."""
    full = arc >= 360
    n = sides if full else sides + 1
    v, f = [], []
    for i in range(n):
        a = math.radians(arc) * i / sides
        for j in range(around):
            b = 2 * math.pi * j / around
            q = r + t * math.cos(b)
            v.append((q * math.sin(a), t * math.sin(b), q * math.cos(a)))
    for i in range(sides):
        for j in range(around):
            a, b = i * around, ((i + 1) % n) * around
            f.append((a + j, b + j, b + (j + 1) % around, a + (j + 1) % around))
    if not full:
        f.append(tuple(range(around)))
        f.append(tuple(reversed(range((n - 1) * around, n * around))))
    k.setdefault('smooth', 60)
    return Part(v, f, color, **k).move(*at)


def slab(outline, depth, color, at=(0, 0, 0), smooth=30, **k):
    """An (x, y) outline, counter-clockwise from the front, extruded back along z."""
    n = len(outline)
    v = [(x, y, depth / 2) for x, y in outline] + [(x, y, -depth / 2) for x, y in outline]
    f = [tuple(range(n)), tuple(reversed(range(n, 2 * n)))]
    f += [((i + 1) % n, i, i + n, (i + 1) % n + n) for i in range(n)]
    return Part(v, f, color, smooth, **k).move(*at)


def star(r, inner, points=5):
    return [((r if i % 2 == 0 else inner) * math.sin(-math.pi * i / points),
             (r if i % 2 == 0 else inner) * math.cos(-math.pi * i / points)) for i in range(points * 2)]


def sheet(grid, color, thickness=0.02, **k):
    """A thin two-sided sheet through a rows x columns grid of points."""
    g = np.array(grid, float)
    rows, cols = g.shape[:2]
    du = np.gradient(g, axis=1)
    dv = np.gradient(g, axis=0)
    n = np.cross(du, dv)
    n /= np.linalg.norm(n, axis=2, keepdims=True) + 1e-9
    v = np.concatenate([(g + n * thickness / 2).reshape(-1, 3), (g - n * thickness / 2).reshape(-1, 3)])
    o = rows * cols
    f = []
    for i in range(rows - 1):
        for j in range(cols - 1):
            a, b, c, d = i * cols + j, i * cols + j + 1, (i + 1) * cols + j + 1, (i + 1) * cols + j
            f += [(a, b, c, d), (d + o, c + o, b + o, a + o)]
    edge = [(0, j) for j in range(cols)] + [(i, cols - 1) for i in range(1, rows)] + \
           [(rows - 1, j) for j in range(cols - 2, -1, -1)] + [(i, 0) for i in range(rows - 2, 0, -1)]
    e = [i * cols + j for i, j in edge]
    for i in range(len(e)):
        a, b = e[i], e[(i + 1) % len(e)]
        f.append((b, a, a + o, b + o))
    k.setdefault('smooth', 50)
    return Part(v, f, color, **k)


# --- normals and output -------------------------------------------------------------------

def bake(parts):
    """Returns per colour: positions, normals, triangles, weights."""
    out = {}
    for p in parts:
        p_v = p.v
        normals = []
        for f in p.f:
            q = p_v[list(f)]
            n = np.zeros(3)
            for i in range(len(q)):
                n += np.cross(q[i], q[(i + 1) % len(q)])
            l = np.linalg.norm(n)
            normals.append(n / l if l > 1e-12 else n)
        at = {}
        for i, f in enumerate(p.f):
            for c in f:
                at.setdefault(tuple(np.round(p_v[c], 5)), []).append(i)
        lim = math.cos(math.radians(p.smooth)) if p.smooth else 2
        s = out.setdefault((p.color, p.glow), ([], [], [], []))
        for i, f in enumerate(p.f):
            if not normals[i].any():
                continue
            idx = []
            for c in f:
                n = normals[i].copy()
                if p.smooth:
                    n = sum(normals[j] for j in set(at[tuple(np.round(p_v[c], 5))]) if normals[j] @ normals[i] >= lim)
                    n = n / (np.linalg.norm(n) or 1)
                idx.append(len(s[0]))
                s[0].append(p_v[c])
                s[1].append(n)
                s[3].append(p.w[c] if p.w else None)
            for t in range(1, len(idx) - 1):
                s[2].append((idx[0], idx[t], idx[t + 1]))
    return out


def _weld(v, n, t, w):
    seen, vv, nn, ww, remap = {}, [], [], [], []
    for i in range(len(v)):
        key = (*np.round(v[i], 4), *np.round(n[i], 2), tuple(sorted(w[i].items())) if w[i] else None)
        if key not in seen:
            seen[key] = len(vv)
            vv.append(v[i]); nn.append(n[i]); ww.append(w[i])
        remap.append(seen[key])
    return vv, nn, [tuple(remap[i] for i in x) for x in t], ww


def save(name, parts):
    subs = bake(parts)
    bones = sorted({b for s in subs.values() for w in s[3] if w for b in w})
    data = bytearray(b'EHM1')
    data += struct.pack('<B', len(bones))
    for b in bones:
        data += struct.pack('<B', len(b)) + b.encode()
    data += struct.pack('<B', len(subs))
    total = 0
    for (color, glow), s in subs.items():
        v, n, t, w = _weld(*s)
        total += len(t)
        c = color.lstrip('#')
        data += struct.pack('<4B', int(c[0:2], 16), int(c[2:4], 16), int(c[4:6], 16), 1 if glow else 0)
        data += struct.pack('<HI', len(v), len(t) * 3)
        data += np.array(v, '<f4').tobytes()
        data += np.clip(np.round(np.array(n) * 127), -127, 127).astype('i1').tobytes()
        if bones:
            for x in w:
                top = sorted((x or {bones[0]: 1}).items(), key=lambda q: -q[1])[:2]
                a = top[0]
                b = top[1] if len(top) > 1 else (a[0], 0)
                sm = a[1] + b[1]
                data += struct.pack('<BBB', bones.index(a[0]), bones.index(b[0]), round(255 * a[1] / sm))
        # Unity shows the side that cross(b - a, c - a) points to, which is how parts are wound.
        data += np.array(t, '<u2').tobytes()
    path = os.path.join(OUT, name + '.bytes')
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, 'wb') as f:
        f.write(data)
    return total
