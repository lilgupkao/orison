"""Original title-screen pixel art for Stillmere.
Run from the repo root: python3 source/title_art.py
Writes PNG sheets under art/title. No generation at play time."""
from pathlib import Path
from PIL import Image
import math, random

root = Path(__file__).resolve().parents[1] / "art" / "title"
root.mkdir(parents=True, exist_ok=True)

# Palette drawn from the meadow, traveler, ruins and camp sheets.
C = {
    "void": (12, 14, 16, 255),
    "sky0": (18, 22, 28, 255),
    "sky1": (24, 30, 36, 255),
    "sky2": (32, 38, 42, 255),
    "sky3": (42, 48, 46, 255),
    "haze": (58, 62, 54, 255),
    "star": (214, 210, 186, 255),
    "moon": (226, 220, 196, 255),
    "moon2": (186, 184, 164, 255),
    "hill0": (28, 34, 32, 255),
    "hill1": (36, 44, 38, 255),
    "hill2": (46, 54, 44, 255),
    "grass0": (52, 58, 46, 255),
    "grass1": (64, 70, 52, 255),
    "grass2": (78, 82, 58, 255),
    "grass3": (92, 90, 62, 255),
    "path0": (92, 82, 58, 255),
    "path1": (118, 104, 70, 255),
    "path2": (146, 128, 84, 255),
    "water0": (46, 72, 70, 255),
    "water1": (62, 96, 92, 255),
    "water2": (86, 122, 114, 255),
    "water3": (132, 158, 148, 255),
    "foam": (186, 196, 178, 255),
    "reed": (90, 96, 58, 255),
    "reed2": (122, 118, 68, 255),
    "trunk": (72, 58, 42, 255),
    "leaf0": (38, 52, 36, 255),
    "leaf1": (52, 68, 44, 255),
    "leaf2": (70, 82, 50, 255),
    "stone0": (78, 76, 70, 255),
    "stone1": (112, 108, 96, 255),
    "stone2": (148, 142, 124, 255),
    "stone3": (176, 168, 146, 255),
    "moss": (86, 102, 62, 255),
    "tent0": (92, 62, 42, 255),
    "tent1": (128, 86, 54, 255),
    "tent2": (162, 114, 70, 255),
    "tent3": (196, 150, 92, 255),
    "pole": (58, 46, 34, 255),
    "fire0": (168, 62, 28, 255),
    "fire1": (214, 112, 36, 255),
    "fire2": (236, 176, 64, 255),
    "fire3": (248, 226, 140, 255),
    "hood0": (168, 112, 42, 255),
    "hood1": (214, 154, 58, 255),
    "hood2": (236, 196, 92, 255),
    "cloak": (92, 78, 58, 255),
    "skin": (196, 154, 112, 255),
    "ink": (28, 24, 20, 255),
    "cream": (232, 222, 196, 255),
    "cream2": (196, 184, 154, 255),
    "gold": (214, 176, 92, 255),
    "gold2": (168, 132, 64, 255),
    "shadow": (16, 18, 18, 255),
    "logo0": (92, 78, 52, 255),
    "logo1": (168, 140, 78, 255),
    "logo2": (226, 210, 164, 255),
    "logo3": (246, 238, 214, 255),
}

def new(w, h, fill=None):
    im = Image.new("RGBA", (w, h), fill if fill else (0, 0, 0, 0))
    return im

def put(im, x, y, c):
    if 0 <= x < im.width and 0 <= y < im.height:
        im.putpixel((int(x), int(y)), c if len(c) == 4 else c + (255,))

def get(im, x, y):
    if 0 <= x < im.width and 0 <= y < im.height:
        return im.getpixel((int(x), int(y)))
    return (0, 0, 0, 0)

def mix(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3)) + (255,)

def dither(x, y):
    return ((x * 3 + y * 5) ^ (x * 7)) & 3

def save(im, name):
    im.save(root / (name + ".png"))

def stamp(im, rows, pal, x, y, flip=False):
    for j, row in enumerate(rows):
        seq = row[::-1] if flip else row
        for i, bit in enumerate(seq):
            if bit != "." and bit in pal:
                put(im, x + i, y + j, pal[bit])

# --- 5x7 pixel font, original block capitals ---
GLYPHS = {
    " ": ["....."] * 7,
    "A": [".###.", "#...#", "#...#", "#####", "#...#", "#...#", "#...#"],
    "B": ["####.", "#...#", "#...#", "####.", "#...#", "#...#", "####."],
    "C": [".###.", "#...#", "#....", "#....", "#....", "#...#", ".###."],
    "D": ["####.", "#...#", "#...#", "#...#", "#...#", "#...#", "####."],
    "E": ["#####", "#....", "#....", "####.", "#....", "#....", "#####"],
    "F": ["#####", "#....", "#....", "####.", "#....", "#....", "#...."],
    "G": [".###.", "#...#", "#....", "#.###", "#...#", "#...#", ".###."],
    "H": ["#...#", "#...#", "#...#", "#####", "#...#", "#...#", "#...#"],
    "I": [".###.", "..#..", "..#..", "..#..", "..#..", "..#..", ".###."],
    "J": ["..###", "...#.", "...#.", "...#.", "...#.", "#..#.", ".##.."],
    "K": ["#...#", "#..#.", "#.#..", "##...", "#.#..", "#..#.", "#...#"],
    "L": ["#....", "#....", "#....", "#....", "#....", "#....", "#####"],
    "M": ["#...#", "##.##", "#.#.#", "#.#.#", "#...#", "#...#", "#...#"],
    "N": ["#...#", "##..#", "#.#.#", "#..##", "#...#", "#...#", "#...#"],
    "O": [".###.", "#...#", "#...#", "#...#", "#...#", "#...#", ".###."],
    "P": ["####.", "#...#", "#...#", "####.", "#....", "#....", "#...."],
    "Q": [".###.", "#...#", "#...#", "#...#", "#.#.#", "#..#.", ".##.#"],
    "R": ["####.", "#...#", "#...#", "####.", "#.#..", "#..#.", "#...#"],
    "S": [".####", "#....", "#....", ".###.", "....#", "....#", "####."],
    "T": ["#####", "..#..", "..#..", "..#..", "..#..", "..#..", "..#.."],
    "U": ["#...#", "#...#", "#...#", "#...#", "#...#", "#...#", ".###."],
    "V": ["#...#", "#...#", "#...#", "#...#", "#...#", ".#.#.", "..#.."],
    "W": ["#...#", "#...#", "#...#", "#.#.#", "#.#.#", "##.##", "#...#"],
    "X": ["#...#", "#...#", ".#.#.", "..#..", ".#.#.", "#...#", "#...#"],
    "Y": ["#...#", "#...#", ".#.#.", "..#..", "..#..", "..#..", "..#.."],
    "Z": ["#####", "....#", "...#.", "..#..", ".#...", "#....", "#####"],
    "0": [".###.", "#...#", "#..##", "#.#.#", "##..#", "#...#", ".###."],
    "1": ["..#..", ".##..", "..#..", "..#..", "..#..", "..#..", ".###."],
    "2": [".###.", "#...#", "....#", "..##.", ".#...", "#....", "#####"],
    "3": [".###.", "#...#", "....#", "..##.", "....#", "#...#", ".###."],
    "4": ["...#.", "..##.", ".#.#.", "#..#.", "#####", "...#.", "...#."],
    "5": ["#####", "#....", "####.", "....#", "....#", "#...#", ".###."],
    "6": [".###.", "#....", "#....", "####.", "#...#", "#...#", ".###."],
    "7": ["#####", "....#", "...#.", "..#..", ".#...", ".#...", ".#..."],
    "8": [".###.", "#...#", "#...#", ".###.", "#...#", "#...#", ".###."],
    "9": [".###.", "#...#", "#...#", ".####", "....#", "....#", ".###."],
    ".": [".....", ".....", ".....", ".....", ".....", "..#..", "..#.."],
    ",": [".....", ".....", ".....", ".....", "..#..", "..#..", ".#..."],
    ":": [".....", "..#..", "..#..", ".....", "..#..", "..#..", "....."],
    "/": ["....#", "...#.", "...#.", "..#..", ".#...", ".#...", "#...."],
    "-": [".....", ".....", ".....", ".###.", ".....", ".....", "....."],
    "%": ["#...#", "#..#.", "...#.", "..#..", ".#...", ".#..#", "#...#"],
    "+": [".....", "..#..", "..#..", "#####", "..#..", "..#..", "....."],
    "?": [".###.", "#...#", "....#", "..##.", "..#..", ".....", "..#.."],
    "!": ["..#..", "..#..", "..#..", "..#..", "..#..", ".....", "..#.."],
    "'": ["..#..", "..#..", ".#...", ".....", ".....", ".....", "....."],
    ">": ["#....", ".#...", "..#..", "...#.", "..#..", ".#...", "#...."],
    "<": ["....#", "...#.", "..#..", ".#...", "..#..", "...#.", "....#"],
}

FONT_ORDER = " " + "".join(chr(c) for c in range(ord("A"), ord("Z") + 1)) + "0123456789.,:/%-+?!'><"

def make_font():
    cols, rows = 16, 4
    cw, cell_h = 6, 8
    im = new(cols * cw, rows * cell_h)
    pal = {"#": C["cream"]}
    for i, glyph_ch in enumerate(FONT_ORDER):
        glyph = GLYPHS.get(glyph_ch, GLYPHS["?"])
        stamp(im, glyph, pal, (i % cols) * cw, (i // cols) * cell_h)
    save(im, "font")

# Wider display letters for the logo, 9x13.
LOGO = {
    "S": [
        "..######.",
        ".##....##",
        ".##......",
        ".##......",
        "..#####..",
        "......##.",
        "......##.",
        ".##....##",
        "..######.",
    ],
    "T": [
        "#########",
        "#########",
        "....#....",
        "....#....",
        "....#....",
        "....#....",
        "....#....",
        "....#....",
        "....#....",
    ],
    "I": [
        ".#######.",
        "...###...",
        "...###...",
        "...###...",
        "...###...",
        "...###...",
        "...###...",
        "...###...",
        ".#######.",
    ],
    "L": [
        ".##......",
        ".##......",
        ".##......",
        ".##......",
        ".##......",
        ".##......",
        ".##......",
        ".##......",
        ".########",
    ],
    "M": [
        "##.....##",
        "###...###",
        "####.####",
        "##.###.##",
        "##..#..##",
        "##.....##",
        "##.....##",
        "##.....##",
        "##.....##",
    ],
    "E": [
        ".########",
        ".##......",
        ".##......",
        ".##......",
        ".######..",
        ".##......",
        ".##......",
        ".##......",
        ".########",
    ],
    "R": [
        ".#######.",
        ".##....##",
        ".##....##",
        ".##....##",
        ".#######.",
        ".##.##...",
        ".##..##..",
        ".##...##.",
        ".##....##",
    ],
}

def make_logo():
    word = "STILLMERE"
    gap = 2
    lw, lh = 9, 9
    w = len(word) * lw + (len(word) - 1) * gap + 8
    h = 22
    im = new(w, h)
    x = 4
    for ch in word:
        rows = LOGO[ch]
        for j, row in enumerate(rows):
            for i, bit in enumerate(row):
                if bit != "#":
                    continue
                # Outline, fill, and a top highlight so the letters read as carved stone.
                for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1), (-1, -1), (1, 1), (-1, 1), (1, -1)):
                    put(im, x + i + dx, 4 + j + dy, C["logo0"])
        for j, row in enumerate(rows):
            for i, bit in enumerate(row):
                if bit != "#":
                    continue
                put(im, x + i, 4 + j, C["logo2"] if j < 3 else C["logo1"])
                if j == 0:
                    put(im, x + i, 4 + j, C["logo3"])
        x += lw + gap
    # Small original diamond under the word, not a copied crest.
    cx, cy = w // 2, 18
    for dx, dy in ((0, 0), (-1, 0), (1, 0), (0, -1), (0, 1), (-2, 0), (2, 0)):
        put(im, cx + dx, cy + dy, C["gold"])
    put(im, cx, cy, C["logo3"])
    save(im, "logo")

def make_marks():
    # Two 9x9 frames: idle diamond and selected reed-diamond.
    im = new(18, 9)
    idle = [
        "....#....",
        "...#.#...",
        "..#...#..",
        ".#.....#.",
        "#.......#",
        ".#.....#.",
        "..#...#..",
        "...#.#...",
        "....#....",
    ]
    live = [
        "....#....",
        "...#.#...",
        "..#.#.#..",
        ".#..#..#.",
        "#...#...#",
        ".#..#..#.",
        "..#.#.#..",
        "...#.#...",
        "....#....",
    ]
    stamp(im, idle, {"#": C["gold2"]}, 0, 0)
    stamp(im, live, {"#": C["gold"]}, 9, 0)
    put(im, 13, 4, C["logo3"])
    save(im, "marks")

def make_motes():
    im = new(32, 8)
    # pollen, spark, leaf, firefly
    put(im, 1, 3, C["cream2"]); put(im, 2, 3, C["cream"]); put(im, 1, 4, C["gold2"])
    put(im, 10, 3, C["gold"]); put(im, 11, 3, C["logo3"]); put(im, 10, 2, C["gold2"]); put(im, 10, 4, C["gold2"])
    put(im, 18, 3, C["leaf2"]); put(im, 19, 2, C["reed2"]); put(im, 19, 3, C["leaf1"]); put(im, 20, 3, C["leaf2"])
    put(im, 26, 3, C["fire2"]); put(im, 27, 3, C["fire3"]); put(im, 26, 2, C["fire1"])
    save(im, "motes")

def make_fire():
    im = new(48, 14)
    frames = [
        [
            "......33......",
            ".....3223.....",
            "....322223....",
            "...32111223...",
            "...21100112...",
            "..2110000112..",
            "..1100ff0011..",
            ".110ffffff011.",
            ".10fffeeef01..",
            "..0ffeeeef0...",
            "...0eeee0.....",
            "....0000......",
        ],
        [
            ".......3......",
            ".....3223.....",
            "....322123....",
            "...3211123....",
            "..321100112...",
            "..211000011...",
            ".21100ff0011..",
            ".110ffffe011..",
            "..10ffeee01...",
            "..0ffeeee0....",
            "...0eeee0.....",
            "....000.......",
        ],
        [
            ".....33.......",
            "....3223......",
            "...322223.....",
            "...2111223....",
            "..21100112....",
            "..110000112...",
            ".1100ff0011...",
            ".10ffffe011...",
            "..0ffeee01....",
            "..0feeee0.....",
            "...0eee0......",
            "....00........",
        ],
        [
            "......3.......",
            ".....323......",
            "....32223.....",
            "...3211223....",
            "..32110012....",
            "..211000011...",
            ".2110ff0011...",
            ".110fffe011...",
            "..10feee01....",
            "..0feeee0.....",
            "...0eee0......",
            "....000.......",
        ],
    ]
    pal = {"0": C["fire0"], "1": C["fire1"], "2": C["fire2"], "3": C["fire3"], "f": C["fire1"], "e": C["fire2"]}
    for f, rows in enumerate(frames):
        stamp(im, rows, pal, f * 12, 1)
    save(im, "fire")

def hill(im, ybase, amp, freq, phase, color, fill_to):
    for x in range(im.width):
        y = int(ybase + math.sin(x * freq + phase) * amp + math.sin(x * freq * 2.3 + phase) * amp * 0.35)
        for yy in range(y, fill_to):
            put(im, x, yy, color)

def tree(im, x, y, h, dark=True):
    trunk = C["trunk"]
    leaf = C["leaf0"] if dark else C["leaf1"]
    leaf2 = C["leaf1"] if dark else C["leaf2"]
    leaf3 = C["leaf2"]
    for i in range(max(4, h // 3)):
        put(im, x, y - i, trunk)
        put(im, x + 1, y - i, trunk)
    canopy = y - h // 3
    blobs = ((0, 0, h // 3), (-h // 5, 2, h // 4), (h // 5, 3, h // 4), (0, -h // 6, h // 5))
    for bx, by, r in blobs:
        for j in range(-r, r + 1):
            for i in range(-r, r + 1):
                if i * i + j * j * 1.3 > r * r:
                    continue
                n = dither(x + i, canopy + j)
                c = leaf3 if n == 0 else (leaf2 if n == 1 else leaf)
                put(im, x + bx + i, canopy + by + j, c)

def column(im, x, y, h):
    for j in range(h):
        put(im, x, y - j, C["stone0"])
        put(im, x + 1, y - j, C["stone2"] if j % 5 else C["stone1"])
        put(im, x + 2, y - j, C["stone1"])
        put(im, x + 3, y - j, C["stone0"])
    for i in range(-1, 5):
        put(im, x + i, y - h, C["stone3"])
        put(im, x + i, y - h - 1, C["stone2"])
        put(im, x + i, y + 1, C["stone1"])
    put(im, x + 1, y - h + 4, C["moss"])
    put(im, x + 2, y - 3, C["moss"])

def tent(im, x, y):
    rows = [
        "........33........",
        ".......3223.......",
        "......322223......",
        ".....32211223.....",
        "....3221111223....",
        "...322111111223...",
        "..32211100111223..",
        ".3221110kk0111223.",
        "32211100kk00111223",
        "22111000kk00011122",
        "pp...............p",
    ]
    pal = {
        "3": C["tent3"], "2": C["tent2"], "1": C["tent1"], "0": C["tent0"],
        "k": C["ink"], "p": C["pole"],
    }
    stamp(im, rows, pal, x, y)

def traveler(im, x, y):
    rows = [
        "....2222....",
        "...211112...",
        "...210012...",
        "...2ssss2...",
        "..21111112..",
        "..1cccccc1..",
        "...cccccc...",
        "...cc..cc...",
        "...cc..cc...",
        "...nn..nn...",
    ]
    pal = {
        "2": C["hood2"], "1": C["hood1"], "0": C["hood0"],
        "s": C["skin"], "c": C["cloak"], "n": C["ink"],
    }
    stamp(im, rows, pal, x, y)

def make_scene():
    w, h = 320, 180
    im = new(w, h, C["sky0"])
    rng = random.Random(1923)
    for y in range(h):
        t = y / 90.0
        if y < 78:
            col = mix(C["sky0"], C["sky3"], min(1, t))
        else:
            col = mix(C["grass0"], C["grass2"], min(1, (y - 78) / 102.0))
        for x in range(w):
            n = dither(x, y)
            c = col
            if y < 78 and n == 0:
                c = mix(col, C["sky1"], 0.35)
            if y >= 78 and n == 1:
                c = mix(col, C["grass1"], 0.4)
            put(im, x, y, c)

    # Stars and a small moon.
    for i in range(46):
        x, y = rng.randrange(w), rng.randrange(58)
        put(im, x, y, C["star"] if i % 5 else C["cream2"])
    mx, my, mr = 268, 24, 9
    for y in range(my - mr, my + mr + 1):
        for x in range(mx - mr, mx + mr + 1):
            d = math.hypot(x - mx, y - my)
            if d <= mr:
                put(im, x, y, C["moon"] if d < mr - 2 else C["moon2"])
    put(im, mx - 3, my - 2, C["moon2"])
    put(im, mx + 2, my + 3, C["moon2"])

    hill(im, 62, 6, 0.035, 0.4, C["hill0"], 92)
    hill(im, 70, 5, 0.05, 1.7, C["hill1"], 100)
    hill(im, 78, 4, 0.04, 2.6, C["hill2"], 112)

    for tx, ty, th in ((14, 96, 26), (32, 100, 22), (50, 94, 28), (68, 102, 18),
                       (292, 98, 24), (308, 102, 20), (236, 104, 16), (8, 108, 16)):
        tree(im, tx, ty, th, dark=True)

    # Stream cutting the meadow.
    for y in range(108, 180):
        cx = 168 + int(math.sin(y * 0.08) * 10 + math.sin(y * 0.03) * 6)
        width = 10 + (y - 108) // 12
        for x in range(cx - width, cx + width):
            edge = abs(x - cx) > width - 2
            c = C["water0"] if edge else (C["water2"] if (x + y) % 5 == 0 else C["water1"])
            if not edge and (x * 3 + y) % 11 == 0:
                c = C["water3"]
            put(im, x, y, c)
        put(im, cx - width, y, C["foam"] if y % 4 == 0 else C["water3"])

    # Path toward the water.
    for y in range(118, 180):
        px = 92 + (y - 118) // 3
        for x in range(px - 5, px + 6):
            put(im, x, y, C["path1"] if (x + y) % 3 else C["path0"])
        put(im, px, y, C["path2"])

    # Reeds along the bank.
    for i, rx in enumerate(range(148, 196, 4)):
        rh = 6 + (i * 3) % 5
        for j in range(rh):
            put(im, rx, 150 - j + (i % 3), C["reed2"] if j > rh - 3 else C["reed"])

    # Foreground grass tufts.
    for x in range(0, 320, 3):
        if 150 < x < 190:
            continue
        gy = 168 + (x * 7) % 8
        put(im, x, gy, C["grass3"])
        put(im, x + 1, gy - 2, C["grass2"])

    tent(im, 22, 136)
    traveler(im, 50, 146)
    # Campfire glow on the ground beside the traveler.
    for y in range(150, 164):
        for x in range(40, 58):
            d = math.hypot(x - 48, (y - 156) * 1.4)
            if d < 8:
                src = get(im, x, y)
                put(im, x, y, mix(src, C["fire1"], max(0, 0.45 - d * 0.05)))
    column(im, 248, 158, 30)
    column(im, 260, 160, 24)
    column(im, 274, 156, 34)
    # Broken lintel.
    for x in range(248, 280):
        put(im, x, 124, C["stone2"])
        put(im, x, 125, C["stone1"])
        put(im, x, 126, C["stone0"])
    put(im, 266, 123, C["moss"])
    put(im, 252, 127, C["moss"])

    # Soft vignette so the menu stays readable.
    for y in range(h):
        for x in range(w):
            dx = (x - 160) / 160.0
            dy = (y - 90) / 90.0
            v = dx * dx * 0.55 + dy * dy * 0.7
            if v > 0.35:
                src = get(im, x, y)
                put(im, x, y, mix(src, C["void"], min(0.72, (v - 0.35) * 0.9)))
    # Darken the centre band behind the menu list.
    for y in range(78, 168):
        for x in range(96, 224):
            src = get(im, x, y)
            put(im, x, y, mix(src, C["void"], 0.28))
    save(im, "scene")

def make_panel():
    im = new(128, 96, (0, 0, 0, 0))
    for y in range(96):
        for x in range(128):
            edge = x < 2 or y < 2 or x >= 126 or y >= 94
            inner = x < 4 or y < 4 or x >= 124 or y >= 92
            if edge:
                put(im, x, y, C["gold2"])
            elif inner:
                put(im, x, y, C["stone0"])
            else:
                put(im, x, y, (18, 20, 20, 230))
    # Corner ticks.
    for x, y in ((2, 2), (125, 2), (2, 93), (125, 93)):
        put(im, x, y, C["gold"])
    save(im, "panel")

if __name__ == "__main__":
    make_font()
    make_logo()
    make_marks()
    make_motes()
    make_fire()
    make_scene()
    make_panel()
    print("Wrote title art to", root)
