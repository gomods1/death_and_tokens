"""How the game itself words something in one of its languages: every English text of the game that holds the words, with
the game's own translation. Needs notes/loc (tools/export_loc.py, decode_loc.py); nothing of it is shipped.
usage: python tools/term.py ru "eraser" "Grim Reaper" [--max 6]"""
import json, os, re, sys
sys.stdout.reconfigure(encoding="utf-8"); root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
a = sys.argv[1:]; most = 6
if "--max" in a: i = a.index("--max"); most = int(a[i + 1]); del a[i:i + 2]
en = json.load(open(f"{root}/notes/loc/en.raw.json", encoding="utf-8")); L = json.load(open(f"{root}/notes/loc/{a[0]}.raw.json", encoding="utf-8"))
clean = lambda s: re.sub(r"\s+", " ", re.sub("<[^>]*>", "", s)).strip()
known = set(en)
for term in a[1:]:
    print("==", term); n = 0; seen = set(); rx = re.compile(r"(?<!\w)" + re.escape(term) + r"(?!\w)", re.I)
    hits = [i for i in range(len(L) - 1) if L[i] in known and L[i + 1] not in known and rx.search(clean(L[i])) and not L[i].startswith("$")]
    for i in sorted(hits, key=lambda i: len(L[i])):
        k = clean(L[i])
        if k in seen: continue
        seen.add(k); print("  ", k[:170], "\n     ->", clean(L[i + 1])[:200]); n += 1
        if n >= most: break
    # The interface's labels stand apart, in the same order in every language but a few places earlier.
    for i in [i for i in range(len(en) - 340, len(en)) if rx.search(en[i]) and len(en[i]) < 90][:most]:
        print("  label:", repr(en[i]), "-> one of", [x[:60] for x in L[max(0, i - 8):i + 1]]); n += 1
    if not n: print("   nothing found")
