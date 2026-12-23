# Death and Tokens

A screen reader mod for [Death and Taxes](https://store.steampowered.com/app/1166290/) (Steam, 64-bit), the game by Placeholder Gameworks in
which you are the Grim Reaper with an office job. It reads the whole game through your screen reader (NVDA, JAWS and others, through Prism;
Windows speech when no screen reader runs), makes every screen playable from the keyboard, and describes what is drawn: the comics, the places,
the people and the portraits on their profiles.

## Credit where it is due
**[Death and Access by ObjectInSpace](https://github.com/ObjectInSpace/Death-and-access) came first.** That mod showed that Death and Taxes can
be played by blind people, with speech, a keyboard and even controller support, long before this one existed. Thank you!

The mod in this repository, Death and Tokens, shares its goal, but it is a separate mod written from scratch: it contains none of the older mod's code
(which is under the GPLv3), so please report problems with this one here and not there. Use one or the other, not both: they need different mod
loaders and would both speak.

## Install

### With the installer (recommended)
Download `DeathAndTaxesAccessibilityInstaller.exe` from the [latest release](https://github.com/gomods1/death_and_tokens/releases/latest) and run
it. It finds the game through Steam (or lets you browse to the folder), downloads the newest version of the mod and puts it in the game folder
together with BepInEx, the loader it needs. Run it again later to update or uninstall. It works with your screen reader; `--cli` gives a terminal
version.

### By hand
Download `DeathAndTokens-v<version>.zip` from the same page and unzip it into the game folder, the one that holds `Death and Taxes.exe` (in Steam:
Manage, Browse local files), so that `winhttp.dll` sits next to the exe. BepInEx 5.4.23.5 x64 is already inside.

If you installed version 0.1.0 of this mod by hand, delete its folder `BepInEx\plugins\DeathAccess`: the mod was called Death and Access then, and
has its own name since 0.2.0. Your settings stay. The installer does this for you.

If you have ObjectInSpace's mod, move MelonLoader (`version.dll` and the `MelonLoader` folder) out of the game folder first.

### Starting
Start the game from Steam. You hear "Death and Tokens", its version and "loaded", then, after the logo, the main menu. Press F1 on any screen for its
keys. If you hear nothing, look in `BepInEx\LogOutput.log` in the game folder for lines with "Death and Tokens". If that file does not exist,
BepInEx did not start: check that `winhttp.dll` is next to `Death and Taxes.exe`.

To remove the mod, run the installer and choose Uninstall, or delete `BepInEx\plugins\DeathAndTokens`. Your saves do not depend on it.

## Keys
Every screen uses the same keys:

| Key | Does |
|---|---|
| Tab, Shift+Tab | Next or previous section |
| Up, Down, Home, End | Items in the section |
| Left, Right | Change a value; on the desk, move a thing between the left drawer, the desk and the right drawer |
| Enter | Use the item, continue a conversation, give the chosen answer |
| Backspace, Escape | Back. Escape also opens the game's pause menu |
| A letter | Next item that starts with it |
| Ctrl+Up, Ctrl+Down | Read more about the focused thing, line by line |
| Ctrl+Left, Ctrl+Right | Switch between the lists: focused item, events, story, status (day, money, marks), help |
| F1 | Help for the screen you are on |
| F2 | Repeat the last thing said |

## What it reads
- The letter of the day, every profile with its text and a description of the photo, your marks, the fax, the phone's news, every thing on the desk and in
  the drawers. Some letters give orders by place ("the bottom row"): the desk says where each row starts, and a profile's details give its exact place.
- What a choice does to ecology, peace, health and prosperity, exactly as far as the game shows it to you.
- Conversations with Fate, the cat, the guests at the bar, Mortimer and your conscience, with all answers.
- The elevator, the shop (prices, and what you cannot afford), the mirror with every head, hat and suit described, the money you get and pay.
- The intro comics and the epilogues panel by panel, the gallery, the credits, options and streamer settings.

Characters have English voices. By default their lines are read only when the game is in another language or its voices are muted; "Read voiced
lines" in the settings changes that.

## Languages
All languages of the game: English, Brazilian Portuguese, Russian, Turkish, Simplified and Traditional Chinese, Spanish and Japanese. The mod follows
the game's language. If something sounds wrong in yours, an [issue](https://github.com/gomods1/death_and_tokens/issues) with a better wording
is very welcome.

## Settings
"Accessibility settings" in the main menu and the pause menu: voiced lines, descriptions of scenes, usage hints, braille, the mod's language and the length
estimate for speech. Changes apply at once.

## State of this version
This is an early version. The story was played from the first day to an ending in order, by a script that pressed real keys and knew only what the mod
says, in Spanish; every other language was heard only briefly. The other endings, the bar, the finale and the credits were reached with test commands. Nobody has yet played it through by ear, so expect
rough edges. Not tested: votes from a real Twitch channel, unlocked gallery pictures, and editions other than Steam's.

If something is silent, wrong or hard to reach, please open an [issue](https://github.com/gomods1/death_and_tokens/issues) and say which screen you were
on. `BepInEx\plugins\DeathAndTokens\DeathAndTokens-speech.log` holds everything the mod said; attach it if you can.

## Building
You need the game, the .NET SDK, Python (for the checks), BepInEx 5.4.23.5 x64 unpacked in `vendor\bepinex` and
[Prism](https://github.com/ethindp/prism) 0.18.4 in `vendor\prism` (`prism.dll` from the Windows x64 release, with its `NOTICE` and `LICENSES`). Set
`GAME_PATH` if the game is not in Steam's default folder. `dotnet build DeathAndTokens/DeathAndTokens.csproj -c Release` builds the mod and copies it into the
game; `package.ps1` makes the release zip (see `installer/README.md`). No code, text or art of the game is in this repository.

## Thanks
- ObjectInSpace, for the first Death and Access.
- Placeholder Gameworks, for Death and Taxes.
- [Prism](https://github.com/ethindp/prism) (speech), [BepInEx](https://github.com/BepInEx/BepInEx) and HarmonyX (loading and patching).
