"""Plays every talk of the conscience at the mirror (the game must stand at the mirror, dev build), answering with a random
choice, and prints what is heard. python tools/conscience.py [first] [last] [seed]"""
import os, random, re, subprocess, sys, time
sys.stdout.reconfigure(encoding="utf-8"); here = os.path.dirname(os.path.abspath(__file__))
a = [int(x) for x in sys.argv[1:]] + [0, 21, 1][len(sys.argv) - 1:]; random.seed(a[2]); end = time.time() + 100
def dev(*c):
    r = subprocess.run([sys.executable, os.path.join(here, "dev.py"), "--timeout", "15", *c], capture_output=True, text=True, encoding="utf-8", errors="replace").stdout
    for l in r.splitlines():
        m = re.match(r"\S+ f\d+ (story|event|warn|error|dev): (.*)", l)
        if m and "unity scene" not in l: print(("" if m[1] in ("story", "dev") else m[1].upper() + " ") + m[2][:190], flush=True)
    return r
dev("speed 12"); left = []
for n in range(a[0], a[1] + 1):
    r = dev(f"conscience {n}", "wait 350", "state"); steps = 0
    while "mod screen mirror" not in r and steps < 14 and time.time() < end:
        r = dev(*(["key down"] * random.randint(0, 2)), "key enter", "wait 330", "key enter", "wait 330", "state"); steps += 1
    if "mod screen mirror" not in r: left.append(n)
    if time.time() > end: print("time is up at talk", n); break
dev("speed 1"); print("talks that did not end:", left or "none")
