"""Real key messages posted to the test game's own window only (no focus taken, nothing sent anywhere else).
usage: post.py KEY [KEY ...] [wait:MS]   keys: esc enter up down left right tab home end back f1 a..z 0..9"""
import sys, time, ctypes, ctypes.wintypes as W, os
u = ctypes.windll.user32; pid = int(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), ".game_pid")).read()); found = []
@ctypes.WINFUNCTYPE(W.BOOL, W.HWND, W.LPARAM)
def each(h, _):
    p = W.DWORD(); u.GetWindowThreadProcessId(h, ctypes.byref(p))
    if p.value == pid and u.IsWindowVisible(h): found.append(h)
    return True
u.EnumWindows(each, 0)
if not found: sys.exit("no window of the test game")
VK = dict(esc=0x1B, enter=0x0D, up=0x26, down=0x28, left=0x25, right=0x27, tab=9, home=0x24, end=0x23, back=8, f1=0x70, f10=0x79)
u.PostMessageW.argtypes = [W.HWND, W.UINT, W.WPARAM, W.LPARAM]
for k in sys.argv[1:]:
    if k.startswith("wait:"): time.sleep(int(k[5:]) / 1000); continue
    vk = VK.get(k) or ord(k.upper()); sc = u.MapVirtualKeyW(vk, 0); ext = 1 << 24 if k in ("up", "down", "left", "right", "home", "end") else 0
    u.PostMessageW(found[0], 0x100, vk, 1 | sc << 16 | ext); time.sleep(0.06)
    u.PostMessageW(found[0], 0x101, vk, 1 | sc << 16 | ext | 3 << 30); time.sleep(0.12)
