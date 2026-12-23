# Start Death and Taxes directly, windowed, behind the user's windows, and print its PID (kept in tools/.game_pid for kill.ps1).
# steam_appid.txt (1166290) in the game folder lets the exe start without relaunching through Steam (dev only).
$g = if ($env:GAME_PATH) { $env:GAME_PATH } else { "C:\Program Files (x86)\Steam\steamapps\common\Death and Taxes" }
Add-Type -Namespace W -Name U -MemberDefinition @'
[DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
[DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
[DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int cx, int cy, uint flags);
'@
$before = [W.U]::GetForegroundWindow()
$p = Start-Process -FilePath "$g\Death and Taxes.exe" -WorkingDirectory $g -ArgumentList "-screen-fullscreen 0 -screen-width 1280 -screen-height 720" -PassThru
$p.Id | Set-Content (Join-Path $PSScriptRoot ".game_pid")
$p.Id
# Give the keyboard back the moment the game's window takes it. Nothing is sent to any window.
for ($i = 0; $i -lt 60; $i++) {
    Start-Sleep -Milliseconds 50; $p.Refresh(); $h = $p.MainWindowHandle
    if ($h -ne 0 -and [W.U]::GetForegroundWindow() -eq $h) {
        [void][W.U]::SetForegroundWindow($before)
        [void][W.U]::SetWindowPos($h, [IntPtr]1, -4000, 0, 0, 0, 0x11)
        if ([W.U]::GetForegroundWindow() -ne $h) { break }
    }
}
if ($p.MainWindowHandle -ne 0 -and [W.U]::GetForegroundWindow() -eq $p.MainWindowHandle) { "the game kept the keyboard focus" }
