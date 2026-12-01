import os

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..")
ART = os.path.join(ROOT, "Assets", "Art")
BRANDING = os.path.join(ROOT, "Assets", "Branding")
STORE = os.path.join(ROOT, "Submission", "Store")
FONT = os.path.join(ROOT, "Assets", "Fonts", "PixelFont.ttf")

INK = (14, 11, 22, 255)
GOLD = (255, 209, 77, 255)
CREAM = (245, 237, 217, 255)


def sprite(path):
    return Image.open(os.path.join(ART, path + ".png")).convert("RGBA")


def tile_floor(canvas, top=0):
    floors = [sprite(f"Environment/floor_{i}") for i in range(4)]
    w, h = canvas.size
    for y in range(top, h, 16):
        for x in range(0, w, 16):
            canvas.alpha_composite(floors[(x // 16 * 7 + y // 16 * 3) % 4], (x, y))


def tile_wall(canvas, rows=1):
    walls = [sprite("Environment/wall_0"), sprite("Environment/wall_1")]
    for r in range(rows):
        for x in range(0, canvas.size[0], 16):
            canvas.alpha_composite(walls[(x // 16 + r) % 2], (x, r * 16))


def glow(canvas, center, radius, color, strength=0.55):
    layer = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(layer)
    cx, cy = center
    for r in range(radius, 0, -1):
        a = int(255 * strength * (1 - r / radius) ** 1.6)
        d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=color + (a,))
    canvas.alpha_composite(layer)


def shade(canvas, alpha):
    canvas.alpha_composite(Image.new("RGBA", canvas.size, (8, 5, 14, alpha)))


def place(canvas, image, center, scale=1):
    if scale != 1:
        image = image.resize((image.width * scale, image.height * scale), Image.NEAREST)
    canvas.alpha_composite(image, (center[0] - image.width // 2, center[1] - image.height // 2))


def frame(canvas, color=INK, width=2):
    d = ImageDraw.Draw(canvas)
    w, h = canvas.size
    for i in range(width):
        d.rectangle((i, i, w - 1 - i, h - 1 - i), outline=color)


def upscale(image, factor):
    return image.resize((image.width * factor, image.height * factor), Image.NEAREST)


def pixel_text(canvas, text, center, size, color, outline=INK):
    font = ImageFont.truetype(FONT, size)
    d = ImageDraw.Draw(canvas)
    d.fontmode = "1"
    left, top, right, bottom = d.textbbox((0, 0), text, font=font)
    x = center[0] - (right - left) // 2 - left
    y = center[1] - (bottom - top) // 2 - top
    step = max(1, size // 10)
    for dx in (-step, 0, step):
        for dy in (-step, 0, step, 2 * step):
            d.text((x + dx, y + dy), text, font=font, fill=outline)
    d.text((x, y), text, font=font, fill=color)


def icon_scene(size=64):
    c = Image.new("RGBA", (size, size), INK)
    tile_floor(c, 16)
    tile_wall(c, 1)
    glow(c, (size // 2, size // 2 + 4), 30, (255, 160, 70), 0.5)
    place(c, sprite("Environment/torch_0"), (10, 9))
    place(c, sprite("Environment/torch_0"), (size - 10, 9))
    place(c, sprite("Environment/shadow"), (size // 2, size // 2 + 17), 2)
    place(c, sprite("Characters/knight_idle_0"), (size // 2, size // 2 + 4), 3)
    place(c, sprite("Environment/coin_0"), (size - 13, size - 11))
    frame(c)
    return c


def adaptive_layers():
    background = Image.new("RGBA", (108, 108), INK)
    tile_floor(background, 0)
    tile_wall(background, 2)
    glow(background, (54, 58), 44, (255, 160, 70), 0.45)
    foreground = Image.new("RGBA", (108, 108), (0, 0, 0, 0))
    place(foreground, sprite("Environment/shadow"), (54, 74), 2)
    place(foreground, sprite("Characters/knight_idle_0"), (54, 58), 3)
    return upscale(background, 4), upscale(foreground, 4)


def feature_scene():
    w, h = 256, 125
    c = Image.new("RGBA", (w, h), INK)
    tile_floor(c, 32)
    tile_wall(c, 2)
    for x in (20, 236):
        glow(c, (x, 22), 28, (255, 150, 60), 0.5)
        place(c, sprite("Environment/torch_0"), (x, 22))
    shade(c, 70)
    glow(c, (78, 92), 40, (255, 170, 80), 0.35)
    place(c, sprite("Environment/pillar"), (24, 84))
    place(c, sprite("Environment/pillar"), (232, 84))
    place(c, sprite("Environment/shadow"), (78, 104), 2)
    place(c, sprite("Characters/knight_walk_1"), (78, 94), 2)
    place(c, sprite("Effects/bolt_0"), (110, 92), 2)
    place(c, sprite("Effects/bolt_1"), (134, 90), 2)
    place(c, sprite("Enemies/patroller_0"), (170, 92), 2)
    place(c, sprite("Enemies/shooter_0"), (206, 74), 2)
    place(c, sprite("Effects/enemy_bolt_0"), (184, 78), 1)
    place(c, sprite("Enemies/slime_0"), (196, 108), 2)
    place(c, sprite("Enemies/bat_0"), (150, 60), 2)
    for x, y in ((104, 112), (118, 108), (132, 114)):
        place(c, sprite("Environment/coin_0"), (x, y))
    return upscale(c, 4)


def save_png(image, path, alpha):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    (image if alpha else image.convert("RGB")).save(path, optimize=True)
    print("written", os.path.relpath(path, ROOT), image.size, "RGBA" if alpha else "RGB")


def main():
    icon = upscale(icon_scene(), 8)
    save_png(icon, os.path.join(STORE, "icon_512.png"), True)
    save_png(icon, os.path.join(BRANDING, "app_icon_512.png"), True)

    background, foreground = adaptive_layers()
    save_png(background, os.path.join(BRANDING, "adaptive_background.png"), True)
    save_png(foreground, os.path.join(BRANDING, "adaptive_foreground.png"), True)

    feature = feature_scene()
    pixel_text(feature, "DUNGEON KNIGHT", (512, 92), 90, GOLD)
    pixel_text(feature, "CLEAR THE DUNGEON", (512, 168), 36, CREAM)
    save_png(feature, os.path.join(STORE, "feature_graphic_1024x500.png"), False)


if __name__ == "__main__":
    main()
