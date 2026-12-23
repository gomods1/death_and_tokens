"""List the scenes in the build and, per level file, its objects with sprites and texts (offline, UnityPy).
usage: .venv/Scripts/python tools/scene_index.py [level numbers...]"""
import sys, os
import UnityPy
G = r"C:/Program Files (x86)/Steam/steamapps/common/Death and Taxes/Death and Taxes_Data"
env = UnityPy.load(os.path.join(G, "globalgamemanagers"))
for o in env.objects:
    if o.type.name == "BuildSettings":
        for i, s in enumerate(o.read_typetree().get("scenes", [])): print("level%d = %s" % (i, s))
for n in sys.argv[1:]:
    e = UnityPy.load(os.path.join(G, "level" + n)); names = []
    for o in e.objects:
        if o.type.name == "GameObject": names.append(o.read_typetree()["m_Name"])
    print("--- level%s: %d objects" % (n, len(names))); print(", ".join(names[:140]))
