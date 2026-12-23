"""Hears the mod in every language of the game: the desk with its letter, profiles, marking question and drawers, then elevator, shop and
mirror. The test game must stand at the desk with unmarked profiles (dev build). Flags English left over, missing strings and odd marks.
usage: python tools/languages.py [br ru tr zhs zht jp es en]"""
import os, re, subprocess, sys
sys.stdout.reconfigure(encoding="utf-8"); here = os.path.dirname(os.path.abspath(__file__)); langs = sys.argv[1:] or "br ru tr zhs zht jp es en".split()
def dev(*c, t="25"):
    r = subprocess.run([sys.executable, os.path.join(here, "dev.py"), "--timeout", t, *c], capture_output=True, text=True, encoding="utf-8", errors="replace").stdout
    return [m.groups() for m in (re.match(r"\S+ f\d+ (\w+): (.*)", l) for l in r.splitlines()) if m]
W = "wait 130"; script = os.path.join(here, "..", "notes", "languages.log"); out = open(script, "w", encoding="utf-8"); bad = 0
for l in langs:
    h = dev(f"lang {l}", "wait 700", "focus letter", W, "key enter", "wait 350", "key down", W, "key ctrl+up", W, "key ctrl+up", W, "key ctrl+up", W, "key enter", "wait 700", "key down", W, "key enter", "wait 650",
            "key esc", "wait 500", "key Backspace", "wait 650", "key end", W, "key ctrl+right", W, "key ctrl+right", W, "key ctrl+right", W, "key tab", W, "key down", W, "key down", W, "key ctrl+up", W, "key f1", "wait 250", "key down", W, "key esc", "wait 250")
    h += dev("scene Elevator", "wait 1500", "key down", W, "key down", W, "scene Shop", "wait 2600", "key enter", "wait 500", "key enter", "wait 500", "key enter", "wait 500", "key down", W, "key ctrl+up", W, "key ctrl+up", W,
             "scene DressingRoom", "wait 1700", "key down", W, "key right", "wait 250", "key ctrl+up", W, "key down", W, "key right", "wait 250", "key ctrl+up", W, "scene Desktop", "wait 1700")
    said = [(k, t) for k, t in h if k in ("say", "event", "story", "warn", "error")]; out.write(f"##### {l}\n" + "\n".join(f"{k}: {t}" for k, t in said) + "\n")
    odd = [t for k, t in said if k in ("warn", "error") or re.search(r"[。！？]\.|\{\d|<\w|\b(the|and|with|of|your|from)\b" if l != "en" else r"\{\d|<\w", t)]
    bad += len(odd); print(f"{l}: {len(said)} lines, {len(odd)} to look at"); [print("   ", t[:200]) for t in odd[:5]]
print("read notes/languages.log"); sys.exit(bad > 0)
