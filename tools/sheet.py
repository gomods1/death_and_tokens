"""Contact sheet with file names. usage: sheet.py OUT.jpg COLS CELLWIDTH FILE..."""
import sys
from PIL import Image, ImageDraw
out, cols, w = sys.argv[1], int(sys.argv[2]), int(sys.argv[3]); fs = sys.argv[4:]
ims = [Image.open(f).convert("RGBA") for f in fs]; h = max(int(w * i.height / i.width) for i in ims); h = min(h, int(w * 1.2))
rows = (len(ims) + cols - 1) // cols; S = Image.new("RGB", (cols * w, rows * (h + 18)), (70, 70, 70)); d = ImageDraw.Draw(S)
for k, i in enumerate(ims):
    i.thumbnail((w - 4, h)); x, y = (k % cols) * w, (k // cols) * (h + 18); S.paste(i, (x + 2, y + 18), i); d.text((x + 4, y + 3), fs[k].replace("\\", "/").split("/")[-1], fill=(255, 255, 0))
S.save(out, quality=88); print(S.size)
