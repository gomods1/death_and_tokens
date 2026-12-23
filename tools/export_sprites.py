"""Export sprites as PNG for writing descriptions (offline, never shipped). usage: export_sprites.py FILE [FILE...]
Files are names in the data folder (sharedassets2.assets ...). Output: art/<file>/<sprite>.png, longest side at most 1000."""
import UnityPy, os, sys, re
G = r"C:/Program Files (x86)/Steam/steamapps/common/Death and Taxes/Death and Taxes_Data"
out = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "art")
for f in sys.argv[1:]:
    d = os.path.join(out, f.split(".")[0]); os.makedirs(d, exist_ok=True); n = bad = 0
    for o in UnityPy.load(os.path.join(G, f)).objects:
        if o.type.name != "Sprite": continue
        try:
            s = o.read(); name = re.sub(r'[<>:"/\\|?*]', "_", s.m_Name); p = os.path.join(d, name + ".png")
            if os.path.exists(p): continue
            im = s.image; im.thumbnail((1000, 1000)); im.save(p); n += 1
        except Exception as ex: bad += 1; print("skip", o.path_id, ex)
    print(f, n, "sprites,", bad, "failed", flush=True)
