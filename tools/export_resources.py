"""Export the sprites of resources.assets, one shard of N, at most 600 px. usage: export_resources.py SHARD N [FILE]"""
import UnityPy, os, sys, re, time
k, n = int(sys.argv[1]), int(sys.argv[2]); f = sys.argv[3] if len(sys.argv) > 3 else "resources.assets"
G = r"C:/Program Files (x86)/Steam/steamapps/common/Death and Taxes/Death and Taxes_Data"
d = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "art", f.split(".")[0]); os.makedirs(d, exist_ok=True)
end = time.time() + 50; c = left = 0
objs = [o for o in UnityPy.load(os.path.join(G, f)).objects if o.type.name == "Sprite"]
for i, o in enumerate(objs):
    if i % n != k: continue
    s = o.read(); p = os.path.join(d, re.sub(r'[<>:"/\\|?*]', "_", s.m_Name) + ".png")
    if os.path.exists(p): continue
    if time.time() > end: left += 1; continue
    try: im = s.image; im.thumbnail((600, 600)); im.save(p, compress_level=1); c += 1
    except Exception as ex: print("skip", s.m_Name, ex)
print("shard", k, "of", len(objs), "sprites:", c, "written,", left, "left")
