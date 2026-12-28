"""Generate the REDLINE Control application icon."""
from PIL import Image, ImageDraw, ImageFont, ImageFilter

import os

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "assets", "redline.ico")
PNG = os.path.join(ROOT, "assets", "redline-256.png")
SIZE = 1024


def lerp(a, b, t):
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))


img = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
px = img.load()
for y in range(SIZE):
    for x in range(SIZE):
        t = (x + y) / (2 * SIZE)
        c = lerp((25, 29, 40), (8, 10, 15), t)
        # warm red glow in lower right
        dx = (x - SIZE * 0.83) / (SIZE * 0.55)
        dy = (y - SIZE * 0.86) / (SIZE * 0.55)
        g = max(0.0, 1.0 - (dx * dx + dy * dy))
        c = lerp(c, (236, 42, 67), g * 0.52)
        px[x, y] = (c[0], c[1], c[2], 255)

mask = Image.new("L", (SIZE, SIZE), 0)
ImageDraw.Draw(mask).rounded_rectangle((20, 20, SIZE - 20, SIZE - 20), radius=235, fill=255)
img.putalpha(mask)

draw = ImageDraw.Draw(img)
# red diagonal "redline" gesture, clipped inside the rounded square
stripe = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
sd = ImageDraw.Draw(stripe)
sd.polygon([(SIZE * 0.64, 0), (SIZE * 0.85, 0), (SIZE * 1.08, SIZE * 0.62), (SIZE * 0.97, SIZE)], fill=(255, 62, 82, 150))
sd.polygon([(SIZE * 0.56, 0), (SIZE * 0.63, 0), (SIZE * 0.92, SIZE), (SIZE * 0.85, SIZE)], fill=(255, 150, 110, 110))
stripe.putalpha(Image.composite(stripe.getchannel("A"), Image.new("L", (SIZE, SIZE), 0), mask))
img = Image.alpha_composite(img, stripe)

draw = ImageDraw.Draw(img)
font_path = r"C:\Windows\Fonts\bahnschrift.ttf"
font = ImageFont.truetype(font_path, 690)
try:
    font.set_variation_by_name("Bold")
except Exception:
    pass
text = "R"
bbox = draw.textbbox((0, 0), text, font=font)
tw, th = bbox[2] - bbox[0], bbox[3] - bbox[1]
tx = SIZE * 0.43 - tw / 2 - bbox[0]
ty = SIZE * 0.52 - th / 2 - bbox[1]
# soft drop shadow
shadow = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
ImageDraw.Draw(shadow).text((tx + 18, ty + 22), text, font=font, fill=(0, 0, 0, 150))
shadow = shadow.filter(ImageFilter.GaussianBlur(18))
img = Image.alpha_composite(img, shadow)
draw = ImageDraw.Draw(img)
draw.text((tx, ty), text, font=font, fill=(250, 250, 253, 255))
# thin red underline accent
draw.rounded_rectangle((SIZE * 0.235, SIZE * 0.80, SIZE * 0.56, SIZE * 0.84), radius=20, fill=(255, 75, 90, 255))

os.makedirs(os.path.dirname(OUT), exist_ok=True)
img.resize((256, 256), Image.Resampling.LANCZOS).save(PNG)
img.resize((256, 256), Image.Resampling.LANCZOS).save(
    OUT, format="ICO", sizes=[(256, 256), (128, 128), (64, 64), (48, 48), (32, 32), (16, 16)]
)
print("Icon written:", OUT)
