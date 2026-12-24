"""Paint Ochre Divide and the Underworks as natural land, in the style of country.png.

Run from the game folder:  python source/natural_districts.py
Writes art/frontier/{ochre,conduit}{,Walk,Ink}.png. Object placement files and
C# code are not touched: every settlement, site, lane and camp stays on open ground.
Needs Pillow, NumPy and SciPy. Do not run expedition_art.py or tools/City.cs
afterwards, or the old grid maps come back.
"""
import math, random, sys
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage
from scipy.sparse import coo_matrix
from scipy.sparse.csgraph import dijkstra
from district_anchors import anchors, keepmask, hubs

ROOT = Path(__file__).resolve().parents[1]
W, H, C = 4224, 2376, 8
GW, GH = W // C, H // C

def pal(s): return np.array([list(bytes.fromhex(v)) for v in s.split()], np.uint8)
def ramp(values, colors):
    p = pal(colors)
    return p[np.clip(values, 0, len(p) - 1).astype('uint8')]
def noise(rng, w, h):
    a = Image.fromarray((rng.random((h, w)).astype('f') * 2 - 1))
    return np.array(a.resize((W, H), Image.Resampling.BILINEAR), 'f')
def idist(mask):
    """Screen-isometric distance from every True pixel to the nearest False one."""
    return ndimage.distance_transform_edt(mask, sampling=(1.6, 1)).astype('f')
def to_mask(draw_fn):
    im = Image.new('L', (W, H), 0)
    draw_fn(ImageDraw.Draw(im))
    return np.array(im) > 0

class Grid:
    """Eight-way routing on a coarse isometric grid."""
    def __init__(self, cost):
        idx = np.arange(GW * GH).reshape(GH, GW)
        r, c, d = [], [], []
        for dy, dx in [(0, 1), (1, 0), (1, 1), (1, -1)]:
            a = idx[max(0, -dy):GH - max(0, dy), max(0, -dx):GW - max(0, dx)]
            b = idx[max(0, dy):GH - max(0, -dy), max(0, dx):GW - max(0, -dx)]
            step = math.hypot(dx, dy * 1.6)
            w = (cost.ravel()[a] + cost.ravel()[b]) * .5 * step
            r += [a.ravel(), b.ravel()]; c += [b.ravel(), a.ravel()]; d += [w.ravel(), w.ravel()]
        self.g = coo_matrix((np.concatenate(d), (np.concatenate(r), np.concatenate(c))),
                            shape=(GW * GH, GW * GH)).tocsr()
    def cell(self, p):
        return min(GH - 1, max(0, int(p[1]) // C)) * GW + min(GW - 1, max(0, int(p[0]) // C))
    def path(self, a, targets):
        dist, pred, _ = dijkstra(self.g, indices=targets, return_predecessors=True, min_only=True)
        n = self.cell(a); out = []
        while n >= 0:
            out.append((n % GW * C + C // 2, n // GW * C + C // 2))
            n = pred[n]
        return out

def smooth(path, r, amp=7, k=4):
    if len(path) < 3: return path
    a = np.array(path, float)
    pad = np.concatenate([[a[0]] * k, a, [a[-1]] * k])
    ker = np.ones(2 * k + 1) / (2 * k + 1)
    s = np.stack([np.convolve(pad[:, i], ker, 'valid') for i in (0, 1)], 1)
    ph = r.random() * 7
    for i in range(1, len(s) - 1):
        s[i] += (amp * math.sin(i / 3.1 + ph), amp * .6 * math.cos(i / 4.3 + ph))
    return [tuple(map(float, p)) for p in s]

# ---------------------------------------------------------------- terrain plan
def plan(zone, seed):
    cave = zone == 2
    r = random.Random(seed); rng = np.random.default_rng(seed)
    keep = keepmask(zone)
    near = keepmask(zone, pad=34)
    a, b, c = noise(rng, 14, 11), noise(rng, 47, 40), noise(rng, 170, 120)
    yy, xx = np.mgrid[0:H, 0:W].astype('f')
    # Irregular outer wall with a handful of deep bays.
    border = np.minimum(np.minimum(xx, W - 1 - xx), np.minimum(yy, H - 1 - yy) * 1.4)
    land = border + b * 75 + c * 30 > 92 + a * 70
    bays = [(1450, 0, 250, 200), (3520, 0, 330, 170), (0, 940, 210, 290), (0, 1930, 330, 210),
            (4224, 560, 230, 260), (4224, 1900, 380, 300), (2060, 2376, 420, 210), (640, 2376, 250, 150)]
    if cave:
        bays = [(2110, 0, 260, 190), (690, 0, 210, 130), (0, 620, 330, 200), (0, 1420, 200, 250),
                (4224, 260, 180, 250), (4224, 1400, 330, 300), (1420, 2376, 300, 230), (2830, 2376, 380, 190)]
    for x, y, rx, ry in bays:
        land &= ((xx - x + b * 90 + c * 30) / rx) ** 2 + ((yy - y + a * 60 + c * 30) / ry) ** 2 > 1
    land |= keep
    del a, border

    def guided(points, width, keep_cost=45):
        cost = 1 + 1.7 * np.maximum(0, b[C // 2::C, C // 2::C] + .5 * c[C // 2::C, C // 2::C] + .35)
        cost = cost + rng.random((GH, GW)) * .8
        cost[near[C // 2::C, C // 2::C]] += keep_cost
        g = Grid(cost)
        out = []
        for p, q in zip(points, points[1:]):
            seg = g.path(p, [g.cell(q)])
            out += seg if not out else seg[1:]
        return smooth(out, r, 4, 5)

    if not cave:
        rivers = [(guided([(1330, -20), (1460, 500), (2020, 960), (1900, 1420), (1380, 1920), (1420, 2400)], 0), 76),
                  (guided([(4240, 940), (3560, 980), (2860, 1420), (1990, 1400)], 0), 46)]
        gorges = [(guided([(2820, -20), (2860, 520), (3520, 1340), (3480, 1900), (4240, 2090)], 0), 92)]
    else:
        rivers = [(guided([(-20, 1500), (700, 1420), (1420, 880), (2110, 860), (2760, 1420), (3560, 1380), (4240, 820)], 0), 84),
                  (guided([(2110, -20), (1960, 440), (2110, 860)], 0), 48),
                  (guided([(2760, 1420), (2820, 1920), (2720, 2400)], 0), 58)]
        gorges = [(guided([(700, -20), (760, 520), (700, 960), (-20, 640)], 0), 100),
                  (guided([(4240, 1400), (3520, 1880), (3520, 2400)], 0), 108),
                  (guided([(1420, 2400), (1420, 1600), (840, 1360)], 0), 66)]

    def band(lines):
        def draw(d):
            for path, width in lines:
                w = width
                for p, q in zip(path, path[1:]):
                    w = min(width * 1.45, max(width * .62, w + r.uniform(-7, 7)))
                    d.line([p, q], 255, int(w))
                    d.ellipse((q[0] - w / 2, q[1] - w * .4, q[0] + w / 2, q[1] + w * .4), 255)
        return to_mask(draw)

    water = band(rivers)
    gorge = band(gorges)

    # Pools settle in the roomiest ground, each with its own lumpy outline.
    free = idist(~(keep | water | gorge) & land)
    # One broad lake, a couple of middling ones, then strings of small ponds.
    sizes = [330, 190, 150] if not cave else [260, 210, 140]
    pools = []
    for want in sizes:
        small = free[::4, ::4]
        score = np.minimum(small, want * .55) + rng.random(small.shape) * 14
        y, x = np.unravel_index(np.argmax(score), small.shape)
        x, y = x * 4, y * 4
        pools.append((x, y, want))
        free[((xx - x) / 900) ** 2 + ((yy - y) / 620) ** 2 < 1] = 0
    spots = np.argwhere(idist(~(keep | water | gorge) & land)[::8, ::8] > 52) * 8
    strings = []
    for _ in range(3 if not cave else 4):
        y, x = map(int, spots[r.randrange(len(spots))])
        for _ in range(r.randint(2, 5)):
            strings.append((x, y, r.uniform(28, 66)))
            x += r.choice([-1, 1]) * r.randint(60, 130); y += r.randint(-50, 70)
    def draw_pools(d):
        for x, y, size in pools:
            angle = r.uniform(-.5, .5)
            for i in range(r.randint(7, 11)):
                t = r.uniform(-1, 1)
                u = x + t * size * math.cos(angle) + r.uniform(-.25, .25) * size
                v = y + t * size * math.sin(angle) * .7 + r.uniform(-.22, .22) * size
                k = size * r.uniform(.22, .52) * (1.15 - abs(t) * .45)
                d.ellipse((u - k, v - k * .55, u + k, v + k * .55), 255)
        for x, y, size in strings:
            d.ellipse((x - size, y - size * .5, x + size, y + size * .5), 255)
            d.ellipse((x, y - size * .2, x + size * 1.3, y + size * .55), 255)
    water |= to_mask(draw_pools)

    def rough(m, amount):
        soft = ndimage.uniform_filter(m.astype('f'), 17)
        return soft + c * amount + b * amount * .5 > .5
    water = rough(water, .34) & ~keep
    gorge = rough(gorge, .42) & ~keep
    water &= ~ndimage.binary_dilation(gorge, iterations=6)
    land &= ~gorge
    land = ndimage.binary_opening(land, iterations=3) | keep
    water &= land
    del free
    def big(m, n):
        lab, _ = ndimage.label(m)
        size = np.bincount(lab.ravel()); size[0] = 0
        return size[lab] >= n
    water = big(water, 2600)
    land = ~big(~land, 9000)
    water |= land & ~water & ~big(land & ~water, 900)

    # Crossings at intervals along every river and gorge.
    spans = []
    def usable(x, y):
        x, y = int(x), int(y)
        return 30 < x < W - 30 and 30 < y < H - 30 and land[y, x] and not water[y, x]
    for path, width in rivers + gorges:
        last = -999
        for i in range(6, len(path) - 6):
            if i - last < 46: continue
            x, y = path[i]
            if not (0 <= x < W and 0 <= y < H) or usable(x, y): continue
            tx = path[i + 6][0] - path[i - 6][0]; ty = (path[i + 6][1] - path[i - 6][1]) * 2
            n = math.hypot(tx, ty) or 1
            nx, ny = -ty / n, tx / n / 2
            ends = []
            for side in (-1, 1):
                for t in range(8, 260, 4):
                    u, v = x + nx * t * side, y + ny * t * side
                    if all(usable(u + du, v + dv) for du, dv in [(0, 0), (side * nx * 30, side * ny * 30), (-16, 0), (16, 0)]):
                        ends.append((u + side * nx * 30, v + side * ny * 30)); break
            if len(ends) == 2 and 50 < math.dist(*ends) < 360:
                spans.append(tuple(ends)); last = i

    # ------------------------------------------------ trails
    wet = water | ~land
    cost = 1 + 2.6 * np.maximum(0, b[C // 2::C, C // 2::C] + .7 * c[C // 2::C, C // 2::C] + .2) + rng.random((GH, GW)) * .9
    cost[wet[C // 2::C, C // 2::C]] = 900
    deck = to_mask(lambda d: [d.line(s, 255, 20) for s in spans])
    cost[deck[C // 2::C, C // 2::C]] = 1.2
    H_ = hubs(zone)
    trunks = ([[0, 7, 14, 15, 22, 29], [24, 19, 14, 9, 4, 5], [12, 7, 2], [15, 26], [22, 17, 11]] if not cave else
              [[0, 7, 8, 16, 23, 29], [6, 12, 19, 26, 27, 22], [8, 3, 5], [19, 14, 15, 10, 4], [23, 17, 11]])
    roads = []
    trail = np.zeros((GH, GW), bool)
    def lay(path):
        for x, y in path:
            i, j = int(x) // C, int(y) // C
            if not trail[j, i] and not wet[min(H - 1, int(y)), min(W - 1, int(x))]:
                cost[j, i] *= .45
            trail[j, i] = True
        roads.append(smooth(path, r, 5, 3))
    for chain in trunks:
        g = Grid(cost)
        parts = [g.path(H_[i], [g.cell(H_[j])]) for i, j in zip(chain, chain[1:])]
        for p in parts: lay(p)
    linked = {i for chain in trunks for i in chain}
    for i in sorted(set(H_) - linked, key=lambda i: r.random()):
        g = Grid(cost)
        targets = np.flatnonzero(trail.ravel())
        lay(g.path(H_[i], targets))

    used = []
    for p, q in spans:
        pts = [(p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t) for t in np.linspace(.25, .75, 9)]
        cells = [(int(y) // C, int(x) // C) for x, y in pts]
        if sum(trail[max(0, j - 2):j + 3, max(0, i - 2):i + 3].any() for j, i in cells) >= 5:
            used.append((p, q))
    def apart(u, v): return math.hypot(u[0] - v[0], (u[1] - v[1]) * 1.6)
    def to_span(pt, p, q):
        ax, ay, bx, by = p[0], p[1] * 1.6, q[0], q[1] * 1.6
        px, py = pt[0], pt[1] * 1.6
        t = max(0, min(1, ((px - ax) * (bx - ax) + (py - ay) * (by - ay)) / ((bx - ax) ** 2 + (by - ay) ** 2)))
        return math.hypot(px - ax - t * (bx - ax), py - ay - t * (by - ay))
    for p, q in used:
        for k, path in enumerate(roads):
            idx = [i for i, pt in enumerate(path) if to_span(pt, p, q) < 40]
            if len(idx) < 2: continue
            before, after = path[:max(0, idx[0] - 5)], path[idx[-1] + 6:]
            a0 = before[-1] if before else path[idx[0]]
            b0 = after[0] if after else path[idx[-1]]
            end = lambda pt: p if apart(pt, p) < apart(pt, q) else q
            roads[k] = before + [end(a0), end(b0)] + after
    road = to_mask(lambda d: [d.line(p, 255, 3, joint='curve') for p in roads])
    return dict(cave=cave, r=r, rng=rng, keep=keep, land=land, water=water, gorge=gorge,
                road=road, roads=roads, spans=used, allspans=spans, pools=pools, rivers=rivers,
                xx=xx, yy=yy, b=b, c=c)

def deck_polys(spans, half=25):
    out = []
    for (x, y), (u, v) in spans:
        length = math.hypot(u - x, 2 * (v - y)) or 1
        dx, dy = (u - x) / length, (v - y) / length
        def at(a, s, x=x, y=y, dx=dx, dy=dy): return (x + dx * a - 2 * dy * s, y + dy * a + .5 * dx * s)
        out.append((length, at, [at(-10, -half), at(length + 10, -half), at(length + 10, half), at(-10, half)]))
    return out

# ---------------------------------------------------------------- relief
def place_relief(P):
    """Escarpments and rock stacks. They only take ground nobody needs."""
    r, cave = P['r'], P['cave']
    forbidden = keepmask(2 if cave else 1, pad=14) | P['water'] | ~P['land']
    forbidden |= idist(~P['road']) < 44
    forbidden |= to_mask(lambda d: [d.polygon(q, 255) for _, _, q in deck_polys(P['allspans'], 58)])
    forbidden = forbidden.copy()
    ridges, rocks = [], []
    centers = [(x.uniform(150, W - 150), x.uniform(120, H - 120)) for x in [r] for _ in range(14)]
    def strata(x, y): return .30 * math.sin(x / 900 + y / 640) - .14
    for _ in range(2600):
        if len(ridges) >= (17 if not cave else 30): break
        x, y = r.uniform(60, W - 420), r.uniform(70, H - 150)
        w = int(r.choice([r.uniform(190, 260), r.uniform(270, 390), r.uniform(400, 620)]))
        h = int(min(w * .22, r.uniform(34, 80))); tilt = strata(x, y) + r.uniform(-.09, .09)
        line = []
        for i in range(w):
            u = int(x + i); v = int(y + tilt * i + 9 * math.sin(i / 31) + 3 * math.cos(i / 9))
            depth = int(h * min(1, i / 60, (w - i) / 55) * (.82 + .18 * math.sin(i / 47 + x)))
            line.append((u, v, depth))
        if any(u >= W - 2 or v < 6 or v + d + 14 >= H or forbidden[v - 6:v + d + 14, u].any() for u, v, d in line):
            continue
        ridges.append(line)
        for u, v, d in line: forbidden[max(0, v - 30):v + d + 34, max(0, u - 4):u + 5] = True
    clusters = 0
    for _ in range(900):
        if clusters >= (16 if not cave else 24): break
        x, y = int(r.uniform(90, W - 90)), int(r.uniform(100, H - 90))
        if forbidden[y, x]: continue
        made = 0
        for _ in range(r.randint(3, 14)):
            u, v = int(x + r.gauss(0, 52)), int(y + r.gauss(0, 26))
            rad, high = r.randint(9, 30), r.randint(14, 62)
            if not (rad + 3 < u < W - rad - 3 and high + rad < v < H - rad): continue
            if forbidden[v - rad // 2 - 6:v + rad // 2 + 8, u - rad - 5:u + rad + 6].any(): continue
            rocks.append((u, v, rad, high)); made += 1
        if made:
            clusters += 1
            forbidden[max(0, y - 190):y + 190, max(0, x - 300):x + 300] = True
    return ridges, sorted(rocks, key=lambda t: t[1])

def walk_mask(P, ridges, rocks):
    walk = P['land'] & ~P['water']
    bridges = to_mask(lambda d: [d.polygon(q, 255) for _, _, q in deck_polys(P['spans'])])
    walk |= bridges
    block = Image.new('L', (W, H), 0); d = ImageDraw.Draw(block)
    for line in ridges:
        for u, v, depth in line:
            if depth > 2: d.line((u, v - 3, u, v + depth + 1), 255)
    for u, v, rad, high in rocks:
        d.ellipse((u - rad, v - rad * .45, u + rad, v + rad * .55), 255)
    walk &= ~(np.array(block) > 0)
    walk[:6, :] = walk[-6:, :] = False
    walk[:, :10] = walk[:, -10:] = False
    footprint = np.ones((7, 13), bool)
    stand = ndimage.binary_erosion(walk, footprint)
    labels, _ = ndimage.label(stand, structure=np.ones((3, 3)))
    start = (296, 285) if P['cave'] else (315, 281)
    main = labels == labels[start[1], start[0]]
    walk &= ndimage.binary_dilation(main, footprint)
    return walk

# ---------------------------------------------------------------- paint
OCHRE_BIOMES = [  # x, y, palette
    (500, 300, '574544 71554b 88614e 9b714c b68a55 c9995f cda566 dcbb7b'),       # clay
    (1300, 1100, '5f5a40 746a47 89794d 9f8b55 b39c5e c2ab6a cfb977 dbc888'),     # dry grass
    (1850, 700, '434b40 54604c 627154 708155 82905b 94995f aca56b c0ae74'),      # oasis green
    (3650, 350, '776459 8a7565 9e8a75 b09d84 bfad91 cbbb9e d6c7a9 ded1b3'),     # salt
    (3900, 1500, '353942 42414a 575052 685955 7c695f 937965 a18b70 b89a77'),     # ash
    (600, 1750, '553a38 6e4239 87503d 9e5f42 b37048 c28252 ce945f dba872'),      # red earth
    (2600, 1950, '606451 777960 878667 99936e a29a72 a99f76 b4a678 bfac7a'),     # sage steppe
    (2500, 250, '634c42 7d5c47 966d4d ab7f55 bd915f c9a16b d5b17a e0c28c'),
    (300, 1050, '606451 777960 878667 99936e a29a72 a99f76 b4a678 bfac7a'),
    (2500, 1080, '574544 71554b 88614e 9b714c b68a55 c9995f cda566 dcbb7b'),
]
CAVE_BIOMES = [
    (400, 300, '232b34 2d3742 37434f 42505b 4d5d66 586a71 65787c 728587'),       # receiving hall
    (1500, 1500, '1b2a2c 233638 2c4343 36514e 415f58 4e6e62 5d7d6c 6f8c77'),     # moss grotto
    (3300, 500, '282630 35313c 433d48 514953 5f565d 6d6366 7c716f 8b7f79'),      # slate
    (3700, 1900, '2e2229 3d2b30 4d3537 5d403d 6c4b43 7b574a 8a6553 99735e'),     # slag
    (700, 2000, '3a404a 4b535d 5d666f 6e7880 808a90 929b9e a3abab b4bbb8'),      # salt beds
    (2500, 1900, '222533 2b3042 353c51 404960 4b566e 57647b 647287 728193'),     # blue rock
    (2300, 500, '25272e 30333b 3c4048 494d55 565a61 63686d 707579 7e8385'),
]

def paint(P, ridges, rocks, walk):
    cave, r, rng = P['cave'], P['r'], P['rng']
    xx, yy, b, c = P['xx'], P['yy'], P['b'], P['c']
    land, water = P['land'], P['water']
    e, g = noise(rng, 967, 923), noise(rng, 2200, 1500)
    a = noise(rng, 36, 31)
    light = .35 * np.sin(xx / 54 + yy / 37 + 2 * b) * .7 + a * 1.2 + b * .81 + c * .42 + e * .17 + g * .08
    biomes = CAVE_BIOMES if cave else OCHRE_BIOMES
    u = xx + 260 * a + 150 * b + 46 * c
    v = yy + 190 * b + 130 * a + 40 * c + 25 * e
    best = np.full((H, W), 1e18, 'f'); region = np.zeros((H, W), np.uint8)
    for i, (x, y, _) in enumerate(biomes):
        d = (u - x) ** 2 + ((v - y) * 1.35) ** 2
        m = d < best; best[m] = d[m]; region[m] = i
    del best, u, v
    table = np.stack([pal(p) for _, _, p in biomes])
    ground = table[region, np.clip(4 + light * 2.1, 0, 7).astype('uint8')]

    # Trails, as on the surface map: a soft earth shoulder and a paler middle.
    road = idist(~P['road'])
    trail = road + 1.4 * (b * 6 + c * 4 + e * 2.2 + g) + a * 5
    tracks = ([(30, '635742 716149 837351 907e58 a58b5d b9a06e c6ac79 d4bd90'),
               (19, '856d53 907758 a48a66 b49d73 c0a879 d0b88b decea0 e6dcaf')] if not cave else
              [(29, '49444e 555058 615a62 6e656b 7b7074 887c7e 958887 a29490'),
               (18, '6a6068 7b7075 8c8083 9d908f ada09c bdb0a9 ccbfb5 dacdc1')])
    for width, colors in tracks:
        pick = trail < width
        ground[pick] = ramp(3.4 + light[pick] * 1.45 + c[pick] * .5, colors)

    # Water, banks and shallows.
    wetd = idist(~water) - idist(water) + c * 3 + e * 1.6 + g * .7
    bank = (['514a40 615442 776749 89734e 928150 978e65 a4956b bbae89', '2d373a 353e40 454a47 505047 605749 6f6350 87755d a08568']
            if not cave else ['26222c 302a34 3b333c 463c43 52464b 5e5153 6a5d5c 776967', '15151f 1b1b26 22222e 2a2a36 33323e 3d3b46 47444e 524e57'])
    for width, colors in zip((11, 4), bank):
        pick = (wetd < width) & land
        ground[pick] = ramp(3.4 + light[pick] * 1.4 + e[pick], colors)
    wash = noise(rng, 160, 1300) * .65 + noise(rng, 480, 1900) * .5
    pick = (wetd < 0) & water
    deep = ('293e46 384e56 455e62 536e70 64827b 75928a 93a69a c0c6ac' if not cave
            else '050d14 08161f 0b212a 0f2d34 133a3f 19494c 23595a 34706c')
    ground[pick] = ramp(2.25 + np.maximum(0, 4 + wetd[pick] / 12) + wash[pick] * 1.9 + a[pick] * .84, deep)
    foam = water & (wetd < 0) & (wetd > -2.5 - 3 * wash)
    ground[foam] = ramp(wash[foam] + 1.2, '8eaa9c b4c1af d8d8be' if not cave else '1f484c 2d605f 417a75')

    # Everything off the land drops away: stepped rock faces under each lip.
    void = ~land
    floor = ('45353f 533b41 654648 76504a 87594e 976553' if not cave else '0a0d16 0f1420 141b29 1a2432 1f2f3d 263a48')
    low = ramp(2.6 + light * 1.2 + wash * .5, floor)
    if not cave:
        stone = pal('3a2d38 443542 533d45 624549 7a524b 895d50 976857 a6765c b88664')
        depth_max = 84
    else:
        stone = pal('0c0d17 12141f 1a1d2a 232836 2e3644 3b4653 4a5761 5a6970 6b7c80')
        depth_max = 112
    cuts = np.searchsorted(np.cumsum(rng.integers(5, 22, 1200)), np.arange(W))
    tone = rng.integers(2, 7, 1200)[cuts]
    tone[1:] -= 2 * (cuts[1:] != cuts[:-1])
    drop = (np.sin(np.arange(W) / 61) * 9 + np.sin(np.arange(W) / 23) * 5).astype(int)
    for off in range(30, 0, -1):
        for side in (1, -1):
            hit = np.zeros_like(void)
            if side == 1: hit[:, off:] = void[:, off:] & land[:, :-off]
            else: hit[:, :-off] = void[:, :-off] & land[:, off:]
            y, x = np.nonzero(hit)
            ok = off <= 21 + 7 * np.sin(y / 37 + side) + 3 * np.sin(y / 11)
            y, x = y[ok], x[ok]
            level = (2 if side == 1 else 4) + ((y + x // 3) // 17) % 3 - (off < 3) * 2 + (off % 9 == 0)
            low[y, x] = stone[np.clip(level, 0, len(stone) - 1)]
    for h in range(depth_max + 14, 0, -1):
        y, x = np.nonzero(land[:-h] & void[h:])
        ok = h <= depth_max + drop[x]; y, x = y[ok], x[ok]
        level = tone[x] + (h < 22) - 2 * (h < 4) - (h > 52) - (h > 72) - (h > 94) + (h % 23 == 7) + (c[y + h, x] > .45)
        low[y + h, x] = stone[np.clip(level, 0, len(stone) - 1)]
    ground[void] = low[void]
    lip = land & (~np.roll(land, -3, 0) | ~np.roll(land, 3, 0) | ~np.roll(land, -3, 1) | ~np.roll(land, 3, 1))
    ground[lip] = np.clip(ground[lip].astype(int) + (28 if not cave else 20), 0, 255)
    brink = land & ~np.roll(land, -1, 0)
    ground[brink] = (232, 190, 132) if not cave else (112, 134, 138)

    im = Image.fromarray(ground); d = ImageDraw.Draw(im)
    del ground, low

    def shade(x, y, k):
        return tuple(max(0, min(255, int(n) + k)) for n in im.getpixel((x, y))[:3])
    # Fine grain.
    for _ in range(42000):
        x, y = r.randrange(W - 20), r.randrange(4, H - 4)
        wet_here = water[y, x]
        col = shade(x, y, r.choice([-17, -10, 13, 20]))
        d.line((x, y, x + (r.randrange(4, 15) if wet_here else r.randrange(4)), y if wet_here else y - r.randint(0, 2)), col)

    def open_spot(x, y, clear=30):
        return walk[y, x] and road[y, x] > clear and wetd[y, x] > 12

    # Pebbles along the trails.
    for path in P['roads']:
        for (x, y), (u, v) in zip(path, path[1:]):
            if r.random() < .34:
                px, py = int(x + r.uniform(-24, 24)), int(y + r.uniform(-12, 12))
                if 6 < px < W - 6 and 4 < py < H - 4 and walk[py, px]:
                    s = r.choice([2, 3, 4])
                    d.polygon([(px - s, py), (px, py - s // 2), (px + s, py), (px, py + s // 2)], fill=shade(px, py, r.choice([-24, 22, 34])))

    # Vegetation and mineral growth come in drifts, never evenly.
    drifts = 330 if not cave else 300
    under = im.copy()
    def soil(x, y, k):
        return tuple(max(0, min(255, int(n) + k)) for n in under.getpixel((x, y))[:3])
    for _ in range(drifts):
        x, y = r.randrange(60, W - 60), r.randrange(50, H - 50)
        if not open_spot(x, y): continue
        reg = region[y, x]
        kind = r.random()
        for _ in range(r.randint(8, 46)):
            px, py = int(x + r.gauss(0, 30)), int(y + r.gauss(0, 15))
            if not (12 < px < W - 12 and 10 < py < H - 10) or not open_spot(px, py, 22): continue
            if not cave:
                if reg == 3:  # cracked salt
                    q = [(px, py)]
                    for _ in range(4): q.append((q[-1][0] + r.randint(-12, 12), q[-1][1] + r.randint(-4, 7)))
                    d.line(q, fill=soil(px, py, -28))
                elif kind < .62:
                    greens = ['#5c6540', '#7c8449', '#a09a50'] if reg in (2, 6, 8) else ['#8a6a3e', '#b47f45', '#e0b465']
                    for k in range(-2, 3, 2):
                        d.line((px + k, py, px + k + r.randint(-2, 2), py - r.randint(2, 7)), fill=r.choice(greens))
                elif kind < .86:
                    s = r.randint(2, 6)
                    d.ellipse((px - s, py - 1, px + s + 2, py + 3), fill=soil(px, py, -38))
                    d.polygon([(px - s, py), (px - s // 2, py - s), (px + s // 2, py - s + 1), (px + s, py)], fill=soil(px, py, -12))
                    d.line((px - s // 2, py - s, px + s // 2, py - s + 1), fill=soil(px, py, 40))
                else:
                    d.line((px, py, px + r.randint(-9, 9), py + r.randint(-4, 4)), fill=soil(px, py, -30))
            else:
                if reg == 1 and kind < .75:  # pale cave fungus
                    s = r.randint(1, 4)
                    d.line((px, py, px, py - s - 1), fill='#6f8a78')
                    d.ellipse((px - s, py - s - 3, px + s, py - s), fill=r.choice(['#8fc7a6', '#6aa891', '#b6dcb8']))
                elif reg == 3 and kind < .5:  # cooling slag seams
                    q = [(px, py)]
                    for _ in range(3): q.append((q[-1][0] + r.randint(-11, 11), q[-1][1] + r.randint(-5, 5)))
                    d.line(q, fill='#2b1a20', width=3); d.line(q, fill=r.choice(['#d8643a', '#b94a34', '#f09145']))
                elif kind < .25:  # crystal
                    s = r.randint(3, 9)
                    d.polygon([(px - 2, py), (px - 1, py - s), (px + 1, py - s - 2), (px + 3, py)], fill='#63a9a8')
                    d.line((px - 1, py - s, px + 1, py - s - 2), fill='#bdf0df')
                else:  # rubble
                    s = r.randint(2, 6)
                    d.ellipse((px - s, py - 1, px + s + 2, py + 3), fill=soil(px, py, -30))
                    d.polygon([(px - s, py), (px, py - s), (px + s, py - 1), (px + s, py)], fill=soil(px, py, 10))
                    d.line((px - s, py - 1, px, py - s), fill=soil(px, py, 46))

    # Reeds hug the water in broken clumps.
    edge = np.argwhere((wetd > 3) & (wetd < 22) & walk)
    for k in rng.choice(len(edge), min(330, len(edge)), replace=False):
        y, x = map(int, edge[k])
        if road[y, x] < 34 or not (14 < x < W - 14 and 16 < y < H - 8): continue
        for _ in range(r.randint(3, 11)):
            px, py = x + r.randint(-11, 11), y + r.randint(-4, 4)
            d.line((px, py, px + r.randint(-2, 2), py - r.randint(5, 13)),
                   fill=r.choice(['#5d6b3e', '#7f8a48', '#b0a355'] if not cave else ['#2f5a52', '#4a7a66', '#7aa283']))

    # Underworks: what is left of the old city shows through as broken plate.
    if cave:
        H_ = hubs(2)
        for i in (0, 2, 4, 9, 11, 16, 20, 25):
            x, y = H_[i]; x += r.randint(-130, 130); y += r.randint(-70, 90)
            for m in range(-7, 8):
                for n in range(-7, 8):
                    px = x + (m - n) * 26; py = y + (m + n) * 13
                    if m * m + n * n > r.uniform(10, 48) or r.random() < .2: continue
                    if not (30 < px < W - 30 and 20 < py < H - 20) or not (walk[py, px - 24] and walk[py, px + 24] and walk[py - 12, px] and walk[py + 12, px]):
                        continue
                    q = [(px - 24, py), (px, py - 12), (px + 24, py), (px, py + 12)]
                    k = r.choice([-7, 0, 6])
                    d.polygon(q, fill=(70 + k, 78 + k, 88 + k), outline=(38, 40, 51))
                    d.line((q[0], q[1]), fill=(120, 126, 130))
                    if r.random() < .12: d.line((px - 9, py - 1, px + 9, py + 1), fill=(188, 119, 80), width=2)
                    for s, t in ((-15, 0), (15, 0)): d.point((px + s, py + t), fill=(132, 138, 142))

    # ------------------------------------------------ bridges
    polys = deck_polys(P['spans'])
    deck = to_mask(lambda dd: [dd.polygon(q, 255) for _, _, q in polys])
    base = np.array(im)
    paint_ = base.copy()
    shadow = np.roll(deck, (24, 8), axis=(0, 1)) & (water | void)
    paint_[shadow] = (base[shadow] * .5).astype('uint8')
    for dy in range(9, 0, -1):
        pick = np.roll(deck, dy, axis=0) & ~deck & (water | void)
        paint_[pick] = [42, 36, 37] if dy in (3, 8, 9) else [86, 62, 49] if dy <= 5 else [65, 51, 45]
    im = Image.fromarray(paint_); d = ImageDraw.Draw(im)
    del base, paint_
    for length, at, q in polys:
        for s in (25,):
            posts = [at(t, s) for t in range(4, int(length), 30)]
            for i, (x, y) in enumerate(posts):
                if not (8 < x < W - 8 and 8 < y < H - 40) or not (water | void)[int(y) + 14, int(x)]: continue
                if i + 1 < len(posts):
                    u, v = posts[i + 1]
                    d.line((x, y + 4, u, v + 22), '#372e2f', 4); d.line((x, y + 4, u, v + 22), '#725645', 2)
                d.line((x, y + 6, x, y + 27), '#252932', 6); d.line((x - 1, y + 6, x - 1, y + 25), '#704f3d', 2)
        a_ = -10
        while a_ < length + 10:
            z = min(a_ + 6, length + 10)
            k = r.choice([-9, -3, 0, 5, 9])
            col = (139 + k, 105 + k, 76 + k) if not cave else (101 + k, 96 + k, 98 + k)
            plank = [at(a_, -25), at(z, -25), at(z, 25), at(a_, 25)]
            d.polygon(plank, fill=col)
            d.line((plank[0], plank[3]), fill='#4d3a30' if not cave else '#34313b')
            d.line((plank[1], plank[2]), fill='#b48c62' if not cave else '#8d8887')
            a_ += 7
        for s in (-25, 25):
            d.line((at(-10, s), at(length + 10, s)), fill='#3b2e2c' if not cave else '#23222c', width=4)
            d.line((at(-10, s - 2), at(length + 10, s - 2)), fill='#c29a6c' if not cave else '#b07a58', width=1)

    # ------------------------------------------------ escarpments, country.png method
    for line in ridges:
        warm = line[0][1]
        if not cave:
            col = pal('332e35 40383b 524445 69514a 846953 b7a16a') if warm > 900 else pal('382c3d 4b3541 643f42 7f4d46 9e6655 d3a86c')
        else:
            col = pal('14141f 1d1f2c 2a2e3b 3b424d 505a62 7f9290')
        hue, bump = 2, 0
        for i, (x, y, depth) in enumerate(line):
            if depth < 3: continue
            if i % 13 == 0 or r.random() < .1:
                hue, bump = r.choice([1, 2, 2, 3, 3, 4]), r.randint(-4, 4)
            y += bump
            d.line((x, y + depth, x, y + depth + 10), tuple(int(n) for n in col[0]))
            for top, bottom, m in [(0, depth, hue), (int(depth * .74), depth, max(0, hue - 1)), (2, int(depth * .19), max(0, hue - 1)), (0, 1, 5)]:
                d.line((x, y + top, x, y + bottom), tuple(int(n) for n in col[m]))
            if r.random() < .3:
                d.line((x, y - 1, x, y + r.randint(1, 7)), r.choice(['#888851', '#a2a165', '#636e44'] if not cave else ['#3f6a5c', '#5b8a70', '#2f4a48']))
            if r.random() < .06:
                s = r.randint(2, 6)
                d.ellipse((x - s, y + depth + 6, x + s, y + depth + 6 + s), tuple(int(n) for n in col[2]))
    # Rock stacks.
    tones = (pal('543946 704950 865955 9e6655 b98060 d29769 ebb47e') if not cave else pal('1b1c29 282b3a 353b4a 444d5a 55616b 6b7b81 8aa09c'))
    T = lambda i: tuple(int(n) for n in tones[i])
    for x, y, rad, high in rocks:
        d.ellipse((x - rad, y - rad * .3, x + rad * 1.6, y + rad * .66), fill=shade(x, y, -30))
        spike = cave and high > 34 and rad < 22
        high = high if spike else max(8, int(min(high * .7, rad * 1.1)))
        n = 9; turn = r.random()
        ring = [(math.cos(turn + i * 2 * math.pi / n), math.sin(turn + i * 2 * math.pi / n), r.uniform(.66, 1.16)) for i in range(n)]
        base = [(int(x + rad * u * k * 1.08), int(y + rad * v * .54 * k * 1.08)) for u, v, k in ring]
        if spike:
            tip = (x + r.randint(-4, 4), y - high - rad)
            for i in sorted(range(n), key=lambda i: base[i][1] + base[(i + 1) % n][1]):
                p, q = base[i], base[(i + 1) % n]
                side = (p[0] + q[0]) / 2 - x
                d.polygon([p, q, tip], fill=T(4 if side < -rad * .3 else 3 if side < rad * .3 else 2))
            d.line((tip, (tip[0] - 2, tip[1] + rad)), fill=T(6))
            continue
        lean = r.randint(-3, 3)
        top = [(int(x + lean + rad * u * k * .8), int(y - high + rad * v * .46 * k + r.randint(-3, 3))) for u, v, k in ring]
        for i in sorted(range(n), key=lambda i: base[i][1] + base[(i + 1) % n][1]):
            j = (i + 1) % n
            side = (base[i][0] + base[j][0]) / 2 - x
            tint = 4 if side < -rad * .35 else 3 if side < rad * .3 else 1
            d.polygon([top[i], top[j], base[j], base[i]], fill=T(tint))
            d.line((top[i], base[i]), fill=T(max(0, tint - 1)))
        d.polygon(top, fill=T(5))
        for i in range(n):
            p, q = top[i], top[(i + 1) % n]
            if p[1] + q[1] < 2 * (y - high): d.line((p, q), fill=T(6), width=2)
        if rad > 14:
            p = top[r.randrange(n)]; m = (x + r.randint(-4, 4), y - high + r.randint(-3, 3))
            d.line((p, m, (m[0] + r.randint(-8, 8), m[1] + r.randint(2, 7))), fill=T(3))
        for _ in range(r.randint(1, 4)):
            u, v = x + r.randint(-rad, rad), y + r.randint(rad // 4, rad // 2 + 3)
            k = r.randint(2, 5)
            d.polygon([(u - k, v), (u - k // 2, v - k), (u + k // 2, v - k + 1), (u + k, v)], fill=T(r.choice([2, 3, 4])))

    # Loose stones gathered on the floor far below.
    for _ in range(1500):
        x, y = r.randrange(30, W - 30), r.randrange(60, H - 20)
        rad = r.randint(3, 15)
        if land[max(0, y - 130):y + 10, x - rad:x + rad].any(): continue
        col = shade(x, y, r.choice([-14, 12, 22]))
        d.ellipse((x - rad, y - rad // 3, x + rad, y + rad // 3), fill=shade(x, y, -20))
        d.polygon([(x - rad, y), (x - rad // 2, y - rad), (x + rad // 3, y - rad - 2), (x + rad, y)], fill=col)

    ink = np.zeros((H, W), np.uint8)
    def outline(m): return m ^ ndimage.binary_erosion(m, iterations=3)
    ink[outline(land)] = 122
    ink[outline(water)] = 150
    ink[water & ((yy.astype(int) % 18) < 2) & ((xx.astype(int) % 46) < 18)] = 80
    ink[P['road']] = 62
    ink[idist(~P['road']) < 3] = 150
    ink[outline(deck)] = 200
    ai = Image.fromarray(ink); da = ImageDraw.Draw(ai)
    for line in ridges:
        pts = [(u, v) for u, v, q in line if q > 2]
        da.line(pts, fill=170, width=4)
        for u, v in pts[::14]: da.line((u, v, u, v + 20), fill=91, width=3)
    for u, v, rad, high in rocks:
        da.line([(u - rad, v), (u, v - high), (u + rad, v)], fill=91, width=3)
    small = np.array(ai).reshape(H // 2, 2, W // 2, 2).max((1, 3))
    return im, Image.fromarray(small)

# ---------------------------------------------------------------- checks
def on_mesa(walk, x, y):
    x, y = int(x), int(y)
    if x < 7 or x >= W - 7 or y < 4 or y >= H - 4: return False
    return bool(walk[y - 3:y + 4:3, x - 6:x + 7:3].all())

def verify(zone, walk):
    bad = []
    for kind, x, y, rx, ry in anchors(zone):
        pts = [(x, y)]
        if kind in ('hub', 'camp', 'stall', 'start', 'lab', 'gate', 'site'):
            pts += [(x + s * rx // 2, y) for s in (-1, 1)] + [(x, y + s * ry // 2) for s in (-1, 1)]
        if any(not on_mesa(walk, u, v) for u, v in pts): bad.append((kind, x, y))
    return bad

def build(zone, seed, out):
    name = 'ochre' if zone == 1 else 'conduit'
    P = plan(zone, seed)
    ridges, rocks = place_relief(P)
    walk = walk_mask(P, ridges, rocks)
    bad = verify(zone, walk)
    if bad and len(P['spans']) < len(P['allspans']):
        P['spans'] = P['allspans']; walk = walk_mask(P, ridges, rocks); bad = verify(zone, walk)
    print(name, 'walkable %.1f%%' % (walk.mean() * 100), 'bridges', len(P['spans']), 'ridges', len(ridges),
          'rocks', len(rocks), 'blocked anchors', len(bad), bad[:8])
    if bad: raise SystemExit('A required spot is closed; map not written.')
    im, ink = paint(P, ridges, rocks, walk)
    mask = Image.fromarray(np.uint8(walk) * 255)
    out.mkdir(parents=True, exist_ok=True)
    if zone == 2:
        im = im.convert('RGBA'); mask = mask.convert('RGBA')
    im.save(out / (name + '.png'), optimize=True)
    mask.save(out / (name + 'Walk.png'), optimize=True)
    old = ROOT / 'art' / 'frontier' / (name + 'Ink.png')
    if old.exists(): ink = ink.convert(Image.open(old).mode)
    ink.save(out / (name + 'Ink.png'), optimize=True)

if __name__ == '__main__':
    out = Path(sys.argv[1]) if len(sys.argv) > 1 else ROOT / 'art' / 'frontier'
    zones = [int(z) for z in sys.argv[2:]] or [1, 2]
    for z in zones:
        build(z, {1: 5207, 2: 9133}[z], out)
