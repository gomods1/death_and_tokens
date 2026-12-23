"""Numbered sheets of the 64x64 profile portraits (48 each, enlarged) and of the larger pictures, to describe them from."""
import os
from concurrent.futures import ProcessPoolExecutor
from PIL import Image, ImageDraw
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), ".."); A = os.path.join(R, "art", "resources"); O = os.path.join(R, "shots", "sheets")
def sheet(job):
    name, files, cols, W, H = job; S = Image.new("RGB", (cols * W, ((len(files) + cols - 1) // cols) * H), (90, 90, 90)); d = ImageDraw.Draw(S)
    for k, f in enumerate(files):
        i = Image.open(os.path.join(A, f + ".png")).convert("RGBA"); z = min((W - 6) / i.width, (H - 18) / i.height)
        i = i.resize((int(i.width * z), int(i.height * z)), Image.NEAREST if i.width == 64 else Image.LANCZOS); x, y = (k % cols) * W, (k // cols) * H
        S.paste(i, (x + 3, y + 15), i); d.text((x + 3, y + 2), f[:32], fill=(255, 255, 0))
    S.save(os.path.join(O, name + ".jpg"), quality=86); return name
if __name__ == "__main__":
    os.makedirs(O, exist_ok=True); names = sorted(f[:-4] for f in os.listdir(A)); size = {}
    for n in names:
        with Image.open(os.path.join(A, n + ".png")) as i: size[n] = i.size
    port = [n for n in names if size[n] == (64, 64)]; rest = [n for n in names if size[n] != (64, 64)]
    for f in os.listdir(O): os.remove(os.path.join(O, f))
    jobs = [("p%02d" % (i // 48 + 1), port[i:i + 48], 8, 196, 208) for i in range(0, len(port), 48)] + [("r%02d" % (i // 28 + 1), rest[i:i + 28], 7, 270, 300) for i in range(0, len(rest), 28)]
    with ProcessPoolExecutor(4) as ex: done = list(ex.map(sheet, jobs))
    print(len(port), "portraits,", len(rest), "others:", " ".join(done)); print("; ".join(rest))
