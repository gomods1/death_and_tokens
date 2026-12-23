"""Themed sheets of the scene artwork (art/sharedassets0) to describe from."""
import os, re
from concurrent.futures import ProcessPoolExecutor
from PIL import Image, ImageDraw
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), ".."); A = os.path.join(R, "art", "sharedassets0"); O = os.path.join(R, "shots", "sheets")
T = {"endings": (r"^[1-4][A-D][A-Z]", 5, 380), "talk": (r"^Dialogue|^FateOffice[12b]|^Fatekitty|^FateKitty|^Mortimer", 6, 310), "bar": (r"^Char_.*(Light)$|^Bar", 5, 380),
     "rooms": (r"^Elevator[A-Z]|^Shopb|^ShopChest|^MirrorB|^Mirrorb|^FateOfficeb|^Background$|^BackgroundTableTop", 4, 470), "globe": (r"^Snowglobe", 7, 270),
     "hats": (r"^(PeakyHat|Sombrero|Tophat)_General", 5, 380), "desk": (r"^(Spook_[A-Za-z]+(?<!Blink)|Piggy|EasterEgg|LetterOpen|LetterClosed|SpiritMeter|MarkerofDeath|Phone3|Diploma|FaxMachine|Streamer|BackgroundTablePaw|Name|profile|LampLight)", 7, 270)}
def sheet(j):
    n, fs, cols, W = j; H = W; S = Image.new("RGB", (cols * W, ((len(fs) + cols - 1) // cols) * H), (110, 110, 110)); d = ImageDraw.Draw(S)
    for k, f in enumerate(fs):
        i = Image.open(os.path.join(A, f + ".png")).convert("RGBA"); z = min((W - 6) / i.width, (H - 18) / i.height); i = i.resize((max(1, int(i.width * z)), max(1, int(i.height * z)))); x, y = (k % cols) * W, (k // cols) * H
        S.paste(i, (x + 3, y + 15), i); d.text((x + 3, y + 2), f, fill=(255, 255, 0))
    S.save(os.path.join(O, "t_" + n + ".jpg"), quality=87); return "%s %d %s" % (n, len(fs), S.size)
if __name__ == "__main__":
    names = sorted(f[:-4] for f in os.listdir(A)); jobs = [(n, [f for f in names if re.search(r, f)], c, w) for n, (r, c, w) in T.items()]
    with ProcessPoolExecutor(4) as ex: print("\n".join(ex.map(sheet, jobs)))
