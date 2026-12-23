"""Mod string keys used in the source versus the language files. usage: used_keys.py [--missing|--unused]"""
import re, os, sys, glob
root = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "DeathAndTokens")
src = "\n".join(open(f, encoding="utf-8-sig").read() for f in glob.glob(root + "/**/*.cs", recursive=True) if os.sep + "obj" + os.sep not in f)
keys = set(re.findall(r'"([a-z][a-z0-9]*_[a-z0-9_]+|captain|nothing|loading|slot|goal|landing|medal)"', src))
def load(f):
    d = {}
    if os.path.exists(f):
        for l in open(f, encoding="utf-8"):
            if "=" in l and not l.startswith("#"): k, v = l.split("=", 1); d[k.strip()] = v.strip()
    return d
en = load(os.path.join(root, "Lang", "en.txt")) or load(os.path.join(root, "Lang", "en.base"))
dyn = ("img_", "room_", "dir_", "kind_", "look_", "panel_", "tab_", "glo_", "landing_", "medal_")
if "--unused" in sys.argv: print("\n".join(k for k in en if k not in keys and not k.startswith(dyn) and not k.endswith("_1")))
else: print("\n".join("%s%s" % (k, "" if k in en else "   <-- missing") for k in sorted(keys) if k not in en and not re.match(r"(item|resource|status|attr|need|obj|room|look|reach|system)_", k) or k in ("item_damaged", "item_away", "item_reserved", "item_not_owned")))
