"""Tell the test game's own window that it is active, by message only: Windows' real focus stays where it is."""
import ctypes, ctypes.wintypes as W, os
u = ctypes.windll.user32; pid = int(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), ".game_pid")).read()); hw = []
@ctypes.WINFUNCTYPE(W.BOOL, W.HWND, W.LPARAM)
def each(h, _):
    p = W.DWORD(); u.GetWindowThreadProcessId(h, ctypes.byref(p)); hw.append(h) if p.value == pid and u.IsWindowVisible(h) else None; return True
u.EnumWindows(each, 0); u.PostMessageW.argtypes = [W.HWND, W.UINT, W.WPARAM, W.LPARAM]; before = u.GetForegroundWindow()
u.PostMessageW(hw[0], 0x001C, 1, 0); u.PostMessageW(hw[0], 0x0006, 1, 0); u.PostMessageW(hw[0], 0x0007, 0, 0)
print("front window unchanged:", u.GetForegroundWindow() == before)
