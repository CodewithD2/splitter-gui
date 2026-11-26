"""Draws the Splitter app icon: a document sliced into three stacked pieces
on a rounded indigo-to-cyan tile. Writes assets/splitter.ico (16-256 px) and
assets/icon-512.png for the README.

Run:  uv run --with pillow tools/make_icon.py
"""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter

S = 1024  # draw large, downsample for crisp small sizes
ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / "assets"


def lerp(a, b, t):
    return tuple(round(a[i] + (b[i] - a[i]) * t) for i in range(len(a)))


def gradient(size, top, bottom):
    """Diagonal gradient from top-left to bottom-right."""
    w, h = size
    img = Image.new("RGBA", size)
    px = img.load()
    for y in range(h):
        for x in range(w):
            t = (x + y) / (w + h - 2)
            px[x, y] = lerp(top, bottom, t)
    return img


def rounded_mask(size, radius):
    m = Image.new("L", size, 0)
    ImageDraw.Draw(m).rounded_rectangle((0, 0, size[0] - 1, size[1] - 1), radius, fill=255)
    return m


def draw_icon():
    img = Image.new("RGBA", (S, S), (0, 0, 0, 0))

    # Background tile
    pad = 40
    tile = (S - 2 * pad, S - 2 * pad)
    bg = gradient((tile[0] // 4, tile[1] // 4), (79, 70, 229, 255), (6, 182, 212, 255)).resize(tile, Image.BICUBIC)
    img.paste(bg, (pad, pad), rounded_mask(tile, 210))

    # Document geometry
    dw, dh = 470, 600
    dx, dy = (S - dw) // 2, (S - dh) // 2 + 10
    fold = 130
    slices = 3
    gap = 34
    shift = [-46, 0, 46]  # horizontal offsets make the "split" readable
    slice_h = (dh - gap * (slices - 1)) / slices

    shadow = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    doc = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    sd, dd = ImageDraw.Draw(shadow), ImageDraw.Draw(doc)

    for i in range(slices):
        top = dy + i * (slice_h + gap)
        bot = top + slice_h
        x0, x1 = dx + shift[i], dx + dw + shift[i]
        if i == 0:
            # top slice carries the folded corner
            poly = [(x0, top + 0), (x1 - fold, top), (x1, top + fold), (x1, bot), (x0, bot)]
            radius_poly = poly
        else:
            radius_poly = [(x0, top), (x1, top), (x1, bot), (x0, bot)]
        sd.polygon([(x + 10, y + 22) for x, y in radius_poly], fill=(15, 23, 42, 110))
        dd.polygon(radius_poly, fill=(255, 255, 255, 255))
        if i == 0:
            dd.polygon([(x1 - fold, top), (x1 - fold, top + fold), (x1, top + fold)], fill=(199, 210, 254, 255))
        # content lines on each slice
        lx0 = x0 + 62
        for j, frac in enumerate((0.62, 0.8) if i else (0.5,)):
            ly = top + (slice_h * (0.38 + 0.3 * j) if i else slice_h * 0.55)
            dd.rounded_rectangle((lx0, ly - 14, lx0 + (dw - 124) * frac, ly + 14), 14,
                                 fill=(129, 140, 248, 255) if i != 1 else (34, 211, 238, 255))

    shadow = shadow.filter(ImageFilter.GaussianBlur(18))
    img.alpha_composite(shadow)
    img.alpha_composite(doc)
    return img


def main():
    OUT.mkdir(exist_ok=True)
    big = draw_icon()
    big.resize((512, 512), Image.LANCZOS).save(OUT / "icon-512.png")
    sizes = [256, 128, 64, 48, 32, 24, 16]
    frames = [big.resize((s, s), Image.LANCZOS) for s in sizes]
    frames[0].save(OUT / "splitter.ico", format="ICO", sizes=[(s, s) for s in sizes],
                   append_images=frames[1:])
    print("wrote", OUT / "splitter.ico", "and", OUT / "icon-512.png")


if __name__ == "__main__":
    main()
