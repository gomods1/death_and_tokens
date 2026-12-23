"""Voice clips in the build by folder prefix, with lengths (offline). Tells how much of the dialogue is voiced."""
import UnityPy, os, collections
G = r"C:/Program Files (x86)/Steam/steamapps/common/Death and Taxes/Death and Taxes_Data"
e = UnityPy.load(os.path.join(G, "globalgamemanagers")); paths = {}
for o in e.objects:
    if o.type.name == "ResourceManager":
        for k, v in o.read_typetree()["m_Container"]: paths[k] = v["m_PathID"]
c = collections.Counter("/".join(p.split("/")[:2]) for p in paths if p.startswith("audio/"))
print("resources:", len(paths)); print(c.most_common(30)); print(collections.Counter(p.split("/")[0] for p in paths).most_common(25))
r = UnityPy.load(os.path.join(G, "resources.assets")); L = {}
for o in r.objects:
    if o.type.name == "AudioClip": d = o.read_typetree(); L[d["m_Name"]] = d["m_Length"]
v = [x for x in L.values()]; print("clips", len(v), "median length %.1f s" % sorted(v)[len(v)//2], "longest %.1f" % max(v))
print([(n, round(L[n], 1)) for n in sorted(L)[:12]])
