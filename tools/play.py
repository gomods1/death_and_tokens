"""Automatic player for the dev build: real key messages to the test game's window, decisions from the mod's speech and screen log.
Plays days in order and reports keys answered with silence, internal names, untranslated keys and log warnings.
usage: play.py [--days N] [--seconds S] [--speed X] [--seed N] [--shop] [--mirror]     (test saves only: tools/saves.sh test)"""
import sys, os, re, time, random, ctypes, ctypes.wintypes as W
sys.stdout.reconfigure(encoding="utf-8")
def opt(n, d): return type(d)(sys.argv[sys.argv.index(n) + 1]) if n in sys.argv else d
DAYS, LIMIT, SPEED = opt("--days", 2), opt("--seconds", 55.0), opt("--speed", 5.0); random.seed(opt("--seed", 1))
R = r"C:/Program Files (x86)/Steam/steamapps/common/Death and Taxes/BepInEx"; D = R + "/plugins/DeathAndTokens"; T = os.path.dirname(os.path.abspath(__file__))
if not os.path.isdir(os.path.join(T, "../../deathandaccess-saves/user_live")): sys.exit("not in test mode: run tools/saves.sh test first")
u = ctypes.windll.user32; pid = int(open(T + "/.game_pid").read()); hw = []
@ctypes.WINFUNCTYPE(W.BOOL, W.HWND, W.LPARAM)
def each(h, _):
    p = W.DWORD(); u.GetWindowThreadProcessId(h, ctypes.byref(p)); hw.append(h) if p.value == pid and u.IsWindowVisible(h) else None; return True
u.EnumWindows(each, 0); hw or sys.exit("no game window"); u.PostMessageW.argtypes = [W.HWND, W.UINT, W.WPARAM, W.LPARAM]
def park():
    # A minimized window gets no keys. Show it again without activating it, outside the screen, below every other window.
    if u.IsIconic(hw[0]): u.ShowWindow(hw[0], 4); time.sleep(0.4); print("(the window was minimized; restored)", flush=True)
    u.SetWindowPos.argtypes = [W.HWND, W.HWND, ctypes.c_int, ctypes.c_int, ctypes.c_int, ctypes.c_int, W.UINT]; u.SetWindowPos(hw[0], 1, -4000, 0, 0, 0, 0x0001 | 0x0010)
park()
VK = dict(esc=27, enter=13, up=0x26, down=0x28, left=0x25, right=0x27, tab=9, home=0x24, end=0x23, back=8)
sp = open(D + "/DeathAndTokens-speech.log", encoding="utf-8", errors="replace"); trail = []
scr, heard, issues, said, start, days = "?", [], [], 0, time.time(), 0
def pump():
    global scr, said
    n = 0
    for l in sp.readlines():
        m = re.match(r"\S+ f\d+ (screen|warn|error): (.*)", l.rstrip("\n"))
        if m:
            if m.group(1) == "screen": scr = m.group(2); trail.append(scr)
            else: issues.append("LOG " + m.group(2)[:200])
            continue
        m = re.match(r"\S+ f\d+ (say|event|story|voiced|live): (.*)", l.rstrip("\n"))
        if not m: continue
        t = m.group(2); heard.append((m.group(1), t)); n += 1; said += 1
        if re.search(r"\(Clone\)|\bButton[A-Z]|[a-z]+_[a-z]+_?|General\.|Ntt_|DFr_|\{\d\}|<[a-z/]|\[[A-Z_]+\]|\*", t): issues.append("ODD TEXT " + t[:160])
        if re.search(r"\. \.|, ,|\.\.\.\.|: *$|^\W*$", t): issues.append("PUNCTUATION " + t[:160])
    return n
VKPROBE = 0x71  # F2 repeats the last line: harmless, and always answered when keys arrive
again_log = []; dead = [0]; alive = [time.time()]
def lost():
    # Keys arrive again now; they did not before if nothing had been answered since the last sign of life.
    was = time.time() - alive[0] > 1.0; alive[0] = time.time(); return was
def refocus():
    for m, w in ((0x001C, 1), (0x0006, 1), (0x0007, 0)): u.PostMessageW(hw[0], m, w, 0)
    time.sleep(0.05)
def key(k, wait=0.7, quiet=False, again=False):
    vk = VK.get(k) or ord(k.upper()); sc = u.MapVirtualKeyW(vk, 0); ext = 1 << 24 if k in ("up", "down", "left", "right", "home", "end") else 0; before, s0 = len(heard), scr
    u.PostMessageW(hw[0], 0x100, vk, 1 | sc << 16 | ext); time.sleep(0.05); u.PostMessageW(hw[0], 0x101, vk, 1 | sc << 16 | ext | 3 << 30)
    end = time.time() + wait
    while time.time() < end:
        time.sleep(0.03); pump()
        if len(heard) > before or scr != s0: time.sleep(0.07); pump(); alive[0] = time.time(); return heard[-1][1] if len(heard) > before else ""
    if u.IsIconic(hw[0]): park(); refocus(); return key(k, wait, quiet)
    if not again:
        # Unity stops listening once its window has lost the focus (the user passing through it): wake it and ask once more.
        refocus(); n = len(heard)
        u.PostMessageW(hw[0], 0x100, VKPROBE, 1); time.sleep(0.05); u.PostMessageW(hw[0], 0x101, VKPROBE, 1 | 3 << 30); time.sleep(0.25); pump()
        if len(heard) > n and dead[0] < 200: dead[0] += 1; again_log.append(f"{time.strftime('%H:%M:%S')} key {k} on {scr}, heard before: {(heard[n-1][1] if n else '')[:70]}, quiet for {time.time()-alive[0]:.1f} s"); heard[:] = heard[:n]; return key(k, wait, quiet, True) if lost() else ""
    if not quiet: issues.append("SILENT key %s on %s after: %s" % (k, s0, heard[-1][1][:90] if heard else ""))
    return ""
def until(f, s=6.0):
    end = time.time() + s
    while time.time() < end:
        pump()
        if f(): return True
        time.sleep(0.05)
    return False
def dev(*c):
    with open(D + "/dev-cmd.tmp", "w", encoding="utf-8") as f: f.write("\n".join(("play%f" % time.time(),) + c) + "\n")
    os.replace(D + "/dev-cmd.tmp", D + "/dev-cmd.txt")
def work():
    t = key("home"); letter = key("enter", 1.2); letter = letter if "Carta cerrada" not in letter and "Letter closed" not in letter else key("enter", 1.2); m = re.search(r"(\d+)\D{0,40}(?:morir|mueran|die)", letter); quota = int(m.group(1)) if m else 1; print("  letter:", letter[:230], "| quota", quota)
    for i in range(14):
        t = key("down")
        if re.match(r"Fax", t): break
        name = t; key("enter", 1.5); until(lambda: scr == "profile", 2); die = i < quota
        if die: key("down")
        else: time.sleep(0.27)
        key("enter", 1.0); until(lambda: scr.startswith("confirm"), 1.0)
        if scr.startswith("confirm"): time.sleep(0.27); key("enter", 1.2); until(lambda: scr == "profile", 2)
        time.sleep(0.27); key("back", 1.2); until(lambda: scr == "desk", 2); time.sleep(0.27)
    t = key("end"); key("enter", 1.2); until(lambda: scr.startswith("confirm"), 1.5); time.sleep(0.27); key("enter", 0.5, True); until(lambda: scr == "elevator", 9) or issues.append("fax did not lead to the elevator; screen " + scr)
def talk():
    n = 0
    while scr == "talk" and n < 60 and time.time() - start < LIMIT:
        until(lambda: False, 0.12)
        for _ in range(random.choice([0, 0, 1, 2])):
            if scr == "talk": key("down", 0.15, True)
        if scr == "talk": key("enter", 0.5, True); n += 1
    return n
def bubbles():
    while scr == "bubbles" and time.time() - start < LIMIT: key("enter", 0.6, True); time.sleep(0.12)
pump(); heard.clear(); issues.clear(); refocus(); dev("speed %g" % SPEED); seen = set()
last = (time.time(), days, len(trail)); rounds, mark = 0, None
while days < DAYS and time.time() - start < LIMIT:
    pump(); s = scr
    if (days, len(trail)) != last[1:]: last = (time.time(), days, len(trail))
    if time.time() - last[0] > 30: issues.append("STUCK on %s; last heard: %s" % (scr, " / ".join(x[1][:120] for x in heard[-4:]))); break
    if s == "main_menu": time.sleep(0.4); key("home"); key("enter", 2, True); until(lambda: scr not in ("main_menu", "none"), 12); dev("speed %g" % SPEED)
    elif s == "desk":
        rounds = rounds + 1 if (days, len(seen)) == mark else 1; mark = (days, len(seen))
        if rounds > 3: issues.append("STUCK at the desk: " + " / ".join(x[1][:120] for x in heard[-6:])); break
        time.sleep(0.3); work()
    elif s == "talk": print("  talk with", talk(), "answers")
    elif s == "bubbles": bubbles()
    elif s == "shop":
        time.sleep(0.3); print("  shop:", key("home")); 
        for _ in range(3): print("       ", key("down"))
        key("home"); key("enter", 1.0); 
        if scr.startswith("confirm"): time.sleep(0.27); key("enter", 1.5, True); until(lambda: scr in ("bubbles", "shop"), 2); bubbles()
        if scr == "shop": time.sleep(0.3); key("end"); key("tab"); key("enter", 0.5, True); until(lambda: scr == "elevator", 5)
    elif s == "post_game": time.sleep(1.2); key("down"); key("up"); key("enter", 1.5, True); until(lambda: scr != "post_game", 8)
    elif s == "mirror": time.sleep(0.3); key("down"); key("right"); key("tab"); key("enter", 0.5, True); until(lambda: scr == "elevator", 5)
    elif s == "elevator":
        time.sleep(0.35); t = key("home"); d = re.findall(r"(?:Day|Día) (\d+)", " ".join(x[1] for x in heard if x[0] == "event")); d = d[-1] if d else "?"
        if "ahora cerrado" not in t and "closed now" not in t: key("enter", 0.6, True); until(lambda: scr != "elevator", 12); continue
        t = key("down")
        if "ahora cerrado" not in t and "closed now" not in t: key("enter", 0.6, True); until(lambda: scr != "elevator", 12); continue
        for flag, steps in (("--shop", 1), ("--mirror", 3)):
            if flag in sys.argv and (flag, d) not in seen:
                seen.add((flag, d)); 
                for _ in range(steps): t = key("down")
                if "cerrado" in t or "closed" in t: key("home"); key("down"); continue
                key("enter", 0.6, True); until(lambda: scr != "elevator", 14); break
        else:
            key("end"); key("enter", 1.2); until(lambda: scr.startswith("confirm"), 1.5); time.sleep(0.27); key("enter", 0.5, True)
            if until(lambda: heard and any(re.search(r"(?:Day|Día) %d\b" % (int(d) + 1), x[1]) for x in heard[-4:]), 6): days += 1; print("day", d, "done after %.0f s, issues %d" % (time.time() - start, len(issues)), flush=True)
            else: issues.append("the day did not end after day " + d + "; screen " + scr); break
    elif s.startswith("confirm"): time.sleep(0.27); key("enter", 1.0, True)
    elif s == "comic": time.sleep(0.3); key("up", 0.5, True); key("tab"); key("tab"); key("enter", 1.0, True)
    else: time.sleep(0.2)
dev("speed 1"); print("\n".join("  again: " + x for x in again_log)); print("keys asked again:", dead[0], "| days", days, "| lines heard", said, "| %.0f s" % (time.time() - start), "| last screen", scr); print("ISSUES", len(issues)); print("\n".join(dict.fromkeys(issues)))
with open(D + "/play.log", "a", encoding="utf-8") as f: f.write("\n".join("%s: %s" % x for x in heard) + "\n")
