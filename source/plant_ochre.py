"""Grow trees and cacti on Ochre Divide. Run from the game folder after natural_districts.py.

art/layout.txt gets birch, oak and grass lines, which the existing game.exe reads.
art/ochre_plants.txt gets palms, acacias, red trees and cacti, read by Plants.cs.
"""
import random
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage
from district_anchors import anchors, hubs, sites

ROOT = Path(__file__).resolve().parents[1]; ART = ROOT / 'art'
W, H, LEFT = 4224, 2376, 5000
MARK = '# ochre divide planting (source/plant_ochre.py)'
Image.MAX_IMAGE_PIXELS = None

def cactus_sheet():
    """Type 1: saguaro (rows 0, 1). Type 2: prickly pear (rows 2, 3)."""
    sheet = Image.new('RGBA', (64, 96 * 4)); d = ImageDraw.Draw(sheet)
    ink, shade, mid, lit, tip = '#2b292e', '#373833', '#534f31', '#767439', '#b7a24e'
    def column(x, top, bottom, half):
        d.rounded_rectangle((x - half - 1, top - 1, x + half + 1, bottom), half + 1, fill=ink)
        d.rounded_rectangle((x - half, top, x + half, bottom), half, fill=mid)
        d.rectangle((x - half + 1, top + half, x - 1, bottom - 1), fill=lit)
        d.rectangle((x + half - 2, top + half, x + half - 1, bottom - 1), fill=shade)
        d.line((x - half + 2, top + half, x - half + 2, bottom - 2), fill=tip)
        for y in range(top + 5, bottom - 3, 6): d.point((x + 1, y), fill='#d5a873')
    def arm(x, y, side, reach, rise, base):
        u = x + side * reach
        d.rectangle((min(x, u), base + y - 4, max(x, u), base + y + 4), fill=ink)
        d.rectangle((min(x, u), base + y - 3, max(x, u), base + y + 3), fill=mid if side > 0 else lit)
        column(u, base + y - rise, base + y + 4, 4)
    def stones(base, r):
        for _ in range(5):
            x, y, s = 32 + r.randint(-14, 14), base + r.randint(-1, 3), r.randint(1, 3)
            d.polygon([(x - s, y), (x, y - s), (x + s, y)], fill=r.choice(['#a66b4c', '#d5a873', '#634241']))
    def flower(x, y):
        d.rectangle((x - 1, y - 1, x + 1, y), fill='#e07038'); d.point((x, y - 2), fill='#d5a873')
    for row, (height, arms) in enumerate((((66), ((-1, -28, 14, 22), (1, -40, 13, 18))), ((46), ((1, -20, 12, 16),)))):
        base = row * 96 + 88
        for side, y, reach, rise in arms: arm(32, y, side, reach, rise, base)
        column(32, base - height, base, 6)
        flower(32, base - height)
        for side, y, reach, rise in arms[:1]: flower(32 + side * reach, base + y - rise)
        stones(base, random.Random(row + 3))
    pads = (((32, -11, 9, 12), (20, -19, 8, 10), (43, -22, 9, 11), (28, -30, 8, 10), (47, -37, 6, 8), (17, -33, 6, 7)),
            ((27, -10, 8, 11), (39, -12, 10, 12), (44, -26, 7, 9), (31, -23, 6, 8)))
    for row, cluster in enumerate(pads, 2):
        base = row * 96 + 88; r = random.Random(row * 11)
        for x, y, a, b in cluster:
            y += base
            d.ellipse((x - a - 1, y - b - 1, x + a + 1, y + b + 1), fill=ink)
            d.ellipse((x - a, y - b, x + a, y + b), fill=mid)
            d.ellipse((x - a + 1, y - b + 1, x + a - 4, y + b - 5), fill=lit)
            d.arc((x - a + 2, y - b + 2, x + a - 2, y + b - 2), 170, 260, fill=tip)
            for _ in range(7): d.point((x + r.randint(-a + 2, a - 2), y + r.randint(-b + 2, b - 2)), fill='#d5a873')
        for x, y, a, b in cluster[-3:]: flower(x + r.randint(-2, 2), base + y - b)
        stones(base, r)
    (ART / 'plants').mkdir(exist_ok=True)
    sheet.save(ART / 'plants' / 'cactus.png')

def plant(seed=4117):
    r = random.Random(seed)
    frontier = ART / 'frontier'
    ground = np.array(Image.open(frontier / 'ochre.png').convert('RGB')).astype(int)
    walk = np.array(Image.open(frontier / 'ochreWalk.png').convert('L')) > 0
    ink = np.array(Image.open(frontier / 'ochreInk.png').convert('L'))
    R, G, B = ground[..., 0], ground[..., 1], ground[..., 2]
    water = ndimage.binary_opening((B > R + 14) & (G > R) & walk.__invert__(), iterations=2)
    to_water = ndimage.distance_transform_edt(~water[::4, ::4], sampling=(1.6, 1)) * 4
    trail = np.isin(ink, (62, 150, 200))
    to_trail = ndimage.distance_transform_edt(~trail, sampling=(1.6, 1)) * 2

    keep = Image.new('L', (W, H)); k = ImageDraw.Draw(keep)
    view = Image.new('L', (W, H)); v_ = ImageDraw.Draw(view)
    for kind, x, y, rx, ry in anchors(1):
        k.ellipse((x - rx - 22, y - ry - 16, x + rx + 22, y + ry + 16), fill=255)
        if kind in ('hub', 'camp', 'stall', 'start', 'freight'): v_.ellipse((x - rx, y - ry, x + rx, y + ry), fill=255)
    # cliff ledges, stairs, springs and buildings: keep clear of their real outlines
    names = ['Survey', 'Wall', 'Pump', 'Tanks', 'Intake', 'Stairs', 'Rock', 'Spring', 'Drain', 'Bunk']
    shelves = Image.open(ART / 'expedition' / 'shelves.png').convert('RGBA').split()[3]
    works = Image.open(ART / 'expedition' / 'works.png').convert('RGBA').split()[3]
    for role, x, y in sites(1):
        n = names.index(role)
        if 5 <= n <= 8:
            k.bitmap((x - 144, y - 94), shelves.crop((0, (n - 5) * 176, 288, (n - 4) * 176)).point(lambda a: 255 if a > 40 else 0), fill=255)
        elif role == 'Bunk':
            k.rectangle((x - 105, y - 150, x + 105, y + 45), fill=255)
        else:
            k.bitmap((x - 80, y - 143), works.crop((0, n * 180, 160, (n + 1) * 180)).point(lambda a: 255 if a > 40 else 0), fill=255)
    for i, (x, y) in hubs(1).items():    # convoy lanes
        if i in (1, 15, 22, 26): k.rectangle((x - 230, y + 24, x + 230, y + 106), fill=255)
    keep = ndimage.binary_dilation(np.array(keep) > 0, structure=np.ones((3, 3)), iterations=14)
    view = np.array(view) > 0

    taken = {}
    def clear(u, v, gap):
        cu, cv = u // 64, v // 40
        return all((u - a) ** 2 + ((v - b) * 1.6) ** 2 >= max(gap, g) ** 2
                   for i in (-1, 0, 1) for j in (-1, 0, 1) for a, b, g in taken.get((cu + i, cv + j), []))
    def stand(u, v):
        return (70 < u < W - 70 and 140 < v < H - 30 and walk[v - 8:v + 9, u - 15:u + 16].all()
                and not keep[v, u] and to_trail[v // 2, u // 2] > 36 and to_water[v // 4, u // 4] > 20)
    def kind_of(u, v):
        a, g, b = np.median(ground[v - 12:v + 13:4, u - 12:u + 13:4].reshape(-1, 3), 0)
        if to_water[v // 4, u // 4] < 95: return 'water'
        if a + g + b > 500: return 'salt'
        if g >= a - 4: return 'green'
        if a - g > 34: return 'red'
        if a - b < 34 and a < 140: return 'ash'
        return 'gold'

    # (sheet, row, weight). 'trees' goes to layout.txt; the rest needs Plants.cs.
    MIX = {
        'water': [('trees', 3, 3), ('trees', 0, 2), ('trees', 1, 2), ('trees', 2, 1), ('grove', 0, 6), ('grove', 1, 1)],
        'green': [('trees', 3, 3), ('trees', 0, 3), ('trees', 1, 2), ('trees', 2, 2), ('trees', 4, 1), ('grove', 1, 2)],
        'gold':  [('trees', 4, 2), ('trees', 2, 2), ('trees', 1, 1), ('grove', 1, 4), ('cactus', 0, 2), ('cactus', 2, 2)],
        'red':   [('cactus', 0, 5), ('cactus', 1, 3), ('cactus', 2, 2), ('grove', 2, 2), ('grove', 4, 2), ('trees', 4, 1)],
        'salt':  [('cactus', 0, 3), ('cactus', 1, 3), ('cactus', 2, 2), ('cactus', 3, 3), ('grove', 2, 2), ('trees', 1, 1)],
        'ash':   [('cactus', 0, 2), ('cactus', 1, 2), ('cactus', 3, 2), ('grove', 4, 3), ('trees', 4, 1), ('trees', 0, 1)],
    }
    SIZE = {'water': (3, 8), 'green': (3, 9), 'gold': (1, 5), 'red': (2, 5), 'salt': (1, 4), 'ash': (1, 4)}
    old, new, grass = [], [], []
    centres = []
    for _ in range(16000):
        u, v = r.randrange(80, W - 80), r.randrange(150, H - 40)
        if not stand(u, v) or any((u - a) ** 2 + ((v - b) * 1.5) ** 2 < 172 ** 2 for a, b in centres): continue
        centres.append((u, v))
    for cu, cv in centres:
        zone = kind_of(cu, cv)
        mix = MIX[zone]
        # one or two species lead each grove, so neighbouring groves look different
        lead = r.choices(mix, [m[2] for m in mix], k=2)
        want = r.randint(*SIZE[zone]); made = 0
        for _ in range(want * 8):
            if made >= want: break
            u, v = int(cu + r.gauss(0, 62)), int(cv + r.gauss(0, 34))
            if not (80 < u < W - 80 and 150 < v < H - 40) or not stand(u, v): continue
            sheet, row, _ = r.choice(lead) if r.random() < .72 else r.choices(mix, [m[2] for m in mix])[0]
            big = sheet == 'trees' and row >= 3
            gap = 58 if big else 38 if sheet in ('trees', 'grove') and not (sheet == 'grove' and row == 2) else 27
            if not clear(u, v, gap): continue
            if sheet != 'cactus' and not (sheet == 'grove' and row == 2):
                half, tall = (58, 120) if big else (38, 90)
                if view[max(0, v - tall):v - 12:6, u - half:u + half:6].any(): continue
            taken.setdefault((u // 64, v // 40), []).append((u, v, gap)); made += 1
            (old if sheet == 'trees' else new).append((sheet, u, v, row))
            for _ in range(r.randint(1, 3)):
                grass.append((u + r.randint(-24, 24), v + r.randint(-5, 9), zone))
    for _ in range(260):                 # loose tufts between the groves
        u, v = r.randrange(80, W - 80), r.randrange(150, H - 40)
        if not stand(u, v): continue
        zone = kind_of(u, v)
        for _ in range(r.randint(2, 7)): grass.append((u + int(r.gauss(0, 30)), v + int(r.gauss(0, 14)), zone))
    tufts = []
    for u, v, zone in grass:
        if zone == 'salt' or not (20 < u < W - 20 and 20 < v < H - 20) or not walk[v, u] or to_trail[v // 2, u // 2] < 30: continue
        tufts.append(('sedge', u, v, r.choice((0, 2, 4) if zone in ('water', 'green') else (1, 3, 5))))
    return old, new, tufts

def write():
    cactus_sheet()
    old, new, tufts = plant()
    path = ART / 'layout.txt'
    text = path.read_bytes().split(MARK.encode())[0].rstrip(b'\r\n')
    add = [MARK] + ['%s %d %d %d' % (n, u + LEFT, v, row) for n, u, v, row in old + tufts]
    path.write_bytes(text + b'\r\n' + '\r\n'.join(add).encode() + b'\r\n')
    (ART / 'ochre_plants.txt').write_text(''.join('%s %d %d %d\n' % (n, u + LEFT, v, row) for n, u, v, row in new))
    print('layout trees', len(old), 'grass', len(tufts), 'extra trees and cacti', len(new),
          {k: sum(1 for t in new if (t[0], t[3]) == k) for k in sorted({(t[0], t[3]) for t in new})})

if __name__ == '__main__':
    write()
