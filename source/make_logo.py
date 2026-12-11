"""Draw the application logo: logo.png (512px) and AimSwitcher.ico.
usage: python make_logo.py <out_dir>
"""
import os, sys
from PIL import Image, ImageChops, ImageDraw, ImageFilter

OUT = sys.argv[1]
N = 2048  # draw big, then downscale for smooth edges
C = N / 2


def gradient(top, bottom):
    col = Image.new("RGBA", (1, N))
    for y in range(N):
        t = y / (N - 1)
        col.putpixel((0, y), tuple(round(a + (b - a) * t) for a, b in zip(top, bottom)) + (255,))
    return col.resize((N, N))


def mask():
    m = Image.new("L", (N, N), 0)
    return m, ImageDraw.Draw(m)


def paste(img, m, fill, glow=0, glow_color=None, glow_alpha=0.6):
    if glow:
        g = m.filter(ImageFilter.GaussianBlur(glow)).point(lambda v: int(v * glow_alpha))
        img.paste(Image.new("RGBA", (N, N), glow_color + (255,)), (0, 0), g)
    img.paste(fill, (0, 0), m)


def draw(small):
    """small=True: fewer and thicker details so 16-32px icons stay readable."""
    img = Image.new("RGBA", (N, N), (0, 0, 0, 0))

    tile, d = mask()
    d.rounded_rectangle((40, 40, N - 40, N - 40), radius=440, fill=255)
    img.paste(gradient((44, 51, 63), (13, 15, 19)), (0, 0), tile)

    rim, d = mask()
    d.rounded_rectangle((40, 40, N - 40, N - 40), radius=440, outline=255, width=44 if small else 24)
    paste(img, rim, gradient((255, 200, 105), (170, 104, 28)))

    # aiming circle in four arcs
    ring, d = mask()
    r, w = (720, 170) if small else (700, 96)
    for start in (0, 90, 180, 270):
        d.arc((C - r, C - r, C + r, C + r), start + 17, start + 73, fill=255, width=w)
    paste(img, ring, gradient((255, 196, 92), (222, 135, 36)), glow=34, glow_color=(232, 150, 50), glow_alpha=0.55)

    # tick marks pointing at the centre
    ticks, d = mask()
    if not small:
        for box in ((C - 34, 200, C + 34, 480), (C - 34, N - 480, C + 34, N - 200),
                    (200, C - 34, 480, C + 34), (N - 480, C - 34, N - 200, C + 34)):
            d.rounded_rectangle(box, radius=34, fill=255)
        paste(img, ticks, Image.new("RGBA", (N, N), (240, 243, 248, 255)))

    # red A-shaped reticle
    a, d = mask()
    apex, half, height, thick = (C, C - 300), 420, 600, 230 if small else 170
    left = (C - half, apex[1] + height)
    right = (C + half, apex[1] + height)
    slope = (half ** 2 + height ** 2) ** 0.5
    dy = thick * slope / half          # vertical thickness of a leg
    dx = thick * slope / height        # horizontal thickness at the foot
    d.polygon([apex, right, (right[0] - dx, right[1]), (C, apex[1] + dy),
               (left[0] + dx, left[1]), left], fill=255)
    outline = a.filter(ImageFilter.GaussianBlur(14)).point(lambda v: 255 if v > 12 else 0)
    img.paste(Image.new("RGBA", (N, N), (8, 9, 12, 255)), (0, 0), outline)
    paste(img, a, gradient((255, 84, 70), (205, 14, 22)), glow=42, glow_color=(255, 40, 40), glow_alpha=0.65)

    # centre dot under the apex
    dot, d = mask()
    rd = 125 if small else 82
    cy = apex[1] + height - (40 if small else 60)
    d.ellipse((C - rd, cy - rd, C + rd, cy + rd), fill=255)
    paste(img, dot, Image.new("RGBA", (N, N), (255, 255, 255, 255)), glow=30, glow_color=(255, 255, 255), glow_alpha=0.5)

    # keep glows inside the tile
    img.putalpha(ImageChops.multiply(img.getchannel("A"), tile))
    return img


big, little = draw(False), draw(True)
os.makedirs(OUT, exist_ok=True)
big.resize((512, 512), Image.LANCZOS).save(os.path.join(OUT, "logo.png"))
sizes = [256, 128, 64, 48, 32, 24, 16]
frames = [(little if s <= 32 else big).resize((s, s), Image.LANCZOS) for s in sizes]
frames[0].save(os.path.join(OUT, "AimSwitcher.ico"), sizes=[(s, s) for s in sizes], append_images=frames[1:])
print("ok")
