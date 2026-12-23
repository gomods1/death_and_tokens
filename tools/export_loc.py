"""The game's texts per language to notes/loc/<lang>.json (offline reference, never shipped)."""
import UnityPy, os, json
from concurrent.futures import ThreadPoolExecutor
G = r"C:/Program Files (x86)/Steam/steamapps/common/Death and Taxes/Death and Taxes_Data"
out = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "notes", "loc"); os.makedirs(out, exist_ok=True)
rm = {}
for o in UnityPy.load(os.path.join(G, "globalgamemanagers")).objects:
    if o.type.name == "ResourceManager":
        for k, v in o.read_typetree()["m_Container"]:
            if k.startswith("loc_"): rm[v["m_PathID"]] = (k, v["m_FileID"])
print(rm)
for o in UnityPy.load(os.path.join(G, "resources.assets")).objects:
    if o.path_id in rm and o.type.name in ("MonoBehaviour", "TextAsset"):
        name = rm[o.path_id][0]
        try: t = o.read_typetree()
        except Exception as ex: open(os.path.join(out, name + ".bin"), "wb").write(o.get_raw_data()); print(name, o.type.name, "raw", ex); continue
        json.dump(t, open(os.path.join(out, name + ".json"), "w", encoding="utf-8"), ensure_ascii=False, indent=0); print(name, o.type.name, list(t)[:8])
