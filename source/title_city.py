#!/usr/bin/env python3
"""Draw the title city at 320x180 from a fixed palette. No noise, no resampling."""
from PIL import Image
import os

W, H = 320, 180
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "art", "title")

PAL = [
    (0, 0, 0, 0),
    (3, 4, 6, 255),
    (7, 8, 11, 255),
    (11, 13, 17, 255),
    (16, 19, 24, 255),
    (22, 26, 32, 255),
    (30, 36, 44, 255),
    (42, 50, 60, 255),
    (58, 68, 80, 255),
    (78, 90, 104, 255),
    (108, 122, 136, 255),
    (156, 168, 180, 255),
    (206, 216, 224, 255),
    (240, 244, 246, 255),
    (14, 16, 20, 255),
    (24, 28, 34, 255),
    (64, 76, 90, 255),
    (56, 32, 18, 255),
    (148, 74, 28, 255),
    (228, 140, 48, 255),
    (255, 214, 128, 255),
    (10, 12, 15, 255),
]


class Canvas:
    def __init__(self):
        self.g = [[0] * W for _ in range(H)]

    def put(self, x, y, c):
        if 0 <= x < W and 0 <= y < H and c:
            self.g[y][x] = c

    def rect(self, x0, y0, x1, y1, c):
        if x0 > x1:
            x0, x1 = x1, x0
        if y0 > y1:
            y0, y1 = y1, y0
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                self.put(x, y, c)

    def hline(self, x0, x1, y, c):
        self.rect(x0, y, x1, y, c)

    def vline(self, x, y0, y1, c):
        self.rect(x, y0, x, y1, c)

    def disc(self, cx, cy, r, c):
        rr = r * r
        for y in range(cy - r, cy + r + 1):
            for x in range(cx - r, cx + r + 1):
                if (x - cx) * (x - cx) + (y - cy) * (y - cy) <= rr:
                    self.put(x, y, c)

    def ellipse(self, cx, cy, rx, ry, c):
        if rx <= 0 or ry <= 0:
            return
        for y in range(cy - ry, cy + ry + 1):
            for x in range(cx - rx, cx + rx + 1):
                if (x - cx) * (x - cx) * ry * ry + (y - cy) * (y - cy) * rx * rx <= rx * rx * ry * ry:
                    self.put(x, y, c)

    def poly(self, pts, c):
        ys = [p[1] for p in pts]
        y0, y1 = max(0, min(ys)), min(H - 1, max(ys))
        n = len(pts)
        for y in range(y0, y1 + 1):
            xs = []
            for i in range(n):
                xA, yA = pts[i]
                xB, yB = pts[(i + 1) % n]
                if yA == yB:
                    continue
                if (yA <= y < yB) or (yB <= y < yA):
                    t = (y - yA) / float(yB - yA)
                    xs.append(int(round(xA + (xB - xA) * t)))
            xs.sort()
            for i in range(0, len(xs) - 1, 2):
                for x in range(xs[i], xs[i + 1] + 1):
                    self.put(x, y, c)

    def image(self, opaque=False):
        im = Image.new("RGBA", (W, H))
        px = im.load()
        for y in range(H):
            for x in range(W):
                c = self.g[y][x]
                if c == 0 and not opaque:
                    px[x, y] = (0, 0, 0, 0)
                else:
                    px[x, y] = PAL[c if c else 1]
        return im


def tower(c, x, base, w, h, body, broken=0):
    top = base - h
    c.rect(x, top + broken, x + w - 1, base, body)
    c.vline(x, top + broken, base, min(16, body + 2))
    if broken:
        c.rect(x + 1, top, x + max(1, w - 3), top + broken - 1, body)
        c.put(x + w - 2, top + 1, body)
    else:
        c.hline(x + 1, x + w - 2, top, min(16, body + 2))
        c.put(x + w // 2, top - 2, body)
        c.vline(x + w // 2, top - 2, top, body)
    slit = 2 if body <= 5 else 3
    for yy in range(top + broken + 6, base - 4, 7):
        for xx in range(x + 2, x + w - 2, 4):
            c.put(xx, yy, slit)
            c.put(xx, yy + 1, slit)


def draw_sky(c):
    cx, cy = 208, 34
    for y in range(H):
        for x in range(W):
            if x < 78:
                tone = 2 if y < 70 else 1
            elif y < 36:
                tone = 5 if x < 150 else 7
            elif y < 70:
                tone = 4 if x < 140 else 7
            elif y < 112:
                tone = 3 if x < 130 else 5
            else:
                tone = 2
            c.g[y][x] = tone
    for r, tone in ((30, 6), (22, 8), (15, 9), (10, 11), (6, 12), (3, 13)):
        c.disc(cx, cy, r, tone)
    c.rect(34, 26, 70, 29, 3)
    c.rect(86, 48, 120, 50, 3)
    c.rect(128, 18, 156, 20, 4)


def draw_far(c):
    specs = [
        (96, 8, 34, 6), (118, 6, 48, 7), (140, 9, 26, 6),
        (168, 7, 42, 7), (196, 8, 30, 6), (286, 9, 36, 6),
    ]
    for x, w, h, body in specs:
        tower(c, x, 120, w, h, body, broken=2 if h > 38 else 0)


def draw_mid(c):
    specs = [
        (58, 14, 52, 4), (82, 10, 34, 3), (108, 16, 64, 4),
        (136, 11, 42, 3), (162, 13, 54, 4), (186, 9, 30, 3),
        (292, 14, 46, 4),
    ]
    for x, w, h, body in specs:
        tower(c, x, 138, w, h, body, broken=3 if h > 50 else 0)
    c.poly([(104, 78), (108, 68), (112, 80), (110, 138), (102, 138)], 4)
    c.vline(103, 82, 138, 5)


def draw_giant(c):
    c.poly([
        (248, 78), (262, 54), (294, 48), (316, 64), (318, 108),
        (306, 142), (272, 152), (246, 128), (240, 96),
    ], 14)
    c.poly([(254, 62), (286, 46), (314, 58), (306, 78), (262, 80)], 15)
    c.hline(270, 308, 50, 16)
    c.rect(284, 92, 308, 110, 15)
    c.hline(286, 306, 92, 16)
    c.vline(274, 84, 136, 15)
    c.ellipse(222, 70, 18, 16, 14)
    c.ellipse(220, 68, 13, 11, 15)
    c.poly([(206, 72), (214, 60), (232, 58), (240, 70), (236, 84), (214, 86), (204, 78)], 14)
    c.hline(208, 234, 70, 2)
    c.hline(210, 232, 71, 3)
    c.rect(212, 69, 216, 71, 16)
    c.rect(234, 82, 252, 96, 14)
    c.rect(238, 84, 248, 94, 15)
    c.poly([(236, 94), (246, 98), (228, 118), (216, 122), (212, 112), (224, 100)], 15)
    c.rect(208, 118, 224, 132, 15)
    c.hline(210, 222, 119, 16)
    c.poly([(210, 128), (222, 132), (190, 150), (176, 152), (172, 144), (194, 134)], 15)
    c.rect(174, 146, 194, 156, 15)
    c.rect(172, 152, 176, 158, 14)
    c.rect(180, 156, 184, 160, 14)
    c.rect(188, 156, 192, 160, 14)
    c.poly([(262, 122), (310, 116), (318, 146), (290, 160), (256, 146)], 14)
    c.rect(292, 126, 314, 148, 15)
    c.hline(294, 312, 126, 16)
    for x, y in (
        (206, 66), (212, 60), (220, 56), (230, 55), (238, 58),
        (256, 56), (272, 48), (290, 46), (306, 52), (316, 62),
        (244, 90), (234, 100), (224, 110), (198, 138), (176, 148),
    ):
        c.put(x, y, 16)


def draw_bridge(c):
    c.rect(14, 126, 116, 132, 4)
    c.hline(14, 116, 126, 6)
    c.hline(14, 116, 132, 3)
    c.rect(110, 124, 120, 131, 5)
    c.put(121, 127, 4)
    c.put(123, 130, 3)
    for x in (26, 50, 74, 98):
        c.rect(x, 133, x + 3, 154, 3)
        c.hline(x - 4, x + 8, 154, 3)
        c.rect(x - 6, 140, x - 4, 150, 3)
        c.rect(x + 7, 140, x + 9, 150, 3)
        c.hline(x - 6, x + 9, 140, 3)
    c.rect(158, 130, 216, 136, 4)
    c.hline(158, 210, 130, 5)
    c.rect(152, 132, 160, 137, 5)
    c.put(150, 134, 4)
    for x in (170, 190, 208):
        c.rect(x, 137, x + 3, 152, 3)
    c.vline(136, 110, 126, 6)
    c.hline(131, 141, 110, 7)
    c.rect(132, 112, 140, 120, 18)
    c.rect(133, 113, 139, 119, 19)
    c.rect(135, 114, 137, 117, 20)
    c.hline(124, 148, 126, 17)
    c.put(128, 127, 17)
    c.put(144, 127, 17)


def draw_near(c):
    c.poly([(0, 148), (28, 144), (46, 154), (34, 166), (0, 168)], 2)
    c.poly([(64, 156), (92, 150), (112, 158), (100, 168), (68, 166)], 2)
    c.poly([(214, 154), (246, 148), (262, 158), (248, 168), (218, 166)], 2)
    c.poly([(176, 168), (184, 138), (190, 140), (184, 170)], 2)
    c.hline(182, 196, 140, 3)


def draw_fore(c):
    c.poly([
        (0, 160), (36, 154), (70, 164), (110, 158), (156, 168),
        (206, 160), (252, 168), (292, 162), (319, 166), (319, 179), (0, 179),
    ], 1)
    c.poly([(0, 170), (48, 166), (96, 174), (319, 172), (319, 179), (0, 179)], 1)
    c.poly([(0, 92), (14, 110), (10, 146), (22, 164), (0, 179)], 1)
    c.poly([(319, 86), (304, 108), (310, 142), (296, 164), (319, 179)], 1)
    for x, drop in ((6, 48), (13, 66), (19, 36), (302, 54), (309, 72), (315, 40)):
        for y in range(drop):
            c.put(x + (1 if (y // 9) % 2 == 0 else 0), y, 21)
    c.poly([(0, 142), (36, 136), (40, 142), (8, 150), (0, 150)], 2)
    c.vline(24, 138, 158, 2)


def compose(images):
    out = Image.new("RGBA", (W, H), PAL[1])
    for im in images:
        out.alpha_composite(im)
    return out.convert("RGB")


def main():
    os.makedirs(OUT, exist_ok=True)
    drawers = [
        ("sky.png", draw_sky, True),
        ("far.png", draw_far, False),
        ("mid.png", draw_mid, False),
        ("giant.png", draw_giant, False),
        ("bridge.png", draw_bridge, False),
        ("near.png", draw_near, False),
        ("fore.png", draw_fore, False),
    ]
    images = []
    for name, draw, opaque in drawers:
        canvas = Canvas()
        draw(canvas)
        im = canvas.image(opaque)
        im.save(os.path.join(OUT, name))
        images.append(im)
    preview = compose(images)
    preview.resize((1600, 900), Image.NEAREST).save("/tmp/title-city-1600.png")
    colours = set()
    for im in images:
        colours.update(im.getdata())
    print("colours", len([c for c in colours if c[3] > 0]))


if __name__ == "__main__":
    main()
