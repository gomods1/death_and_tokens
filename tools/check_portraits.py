"""Check Data/portraits.txt: every word has a string, every name is a picture, nothing twice; list what is still missing."""
import os, unicodedata as U
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..")
rd = lambda p: open(os.path.join(R, p), encoding="utf-8-sig").read()
keys = {x.split("=")[0].strip() for x in rd("DeathAndTokens/Lang/en.txt").split("\n") if "=" in x}; names, bad = [], set()
for x in rd("DeathAndTokens/Data/portraits.txt").split("\n"):
    if x and x[0] != "#": p = x.split(" "); names.append(U.normalize("NFC", p[0])); bad |= {w for w in p[1:] if "pt_" + w not in keys}
from PIL import Image
art = set()
for f in os.listdir(os.path.join(R, "art/resources")):
    with Image.open(os.path.join(R, "art/resources", f)) as i:
        if i.size == (64, 64): art.add(U.normalize("NFC", f[:-4]))
print(len(names), "described of", len(art), "; twice", sorted({n for n in names if names.count(n) > 1}), "; words without a string", sorted(bad), "; not a picture", sorted(set(names) - art))
