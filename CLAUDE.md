# Death and Tokens: instructions for agents

Screen reader mod for **Death and Taxes** (Placeholder Gameworks). Goal: the whole game playable by ear and keyboard, every
screen read and every scene described. Read `STATUS.md` first in every session, then `ROADMAP.md`.

Playbook: the game-mod-* skills (game-mod-core first). Genre: none fits (management and story), so base skills only.
Tier: [managed], navigation tier C (mouse only; the game's few keys are listed below).
Scaffold (Core, Nav, Speech, Help) came from `../60par`; a fix to those shared files is worth porting there.

## The earlier mod
This mod is **Death and Tokens** (0.1.0 was still called Death and Access, like the earlier one; renamed in 0.2.0, plugin id kept).
https://github.com/ObjectInSpace/Death-and-access (GPLv3, MelonLoader) came first and is credited in the README. This mod is written from
scratch: never copy code from it. Design choices that differ on purpose: no scene searches or reflection lookups every frame, no simulated mouse
pointer, one key grammar instead of a hotkey per object, pictures described.

## Game and environment (verified 2026-12-23)
- Install: `C:\Program Files (x86)\Steam\steamapps\common\Death and Taxes`, Steam app 1166290. x64.
- Unity 2019.4.41f1, Mono. Assembly-CSharp.dll: 846,336 bytes, SHA-256 82900098CFDC2C9032226C977051B665055A3056E82340240228ADED36A75F5E.
- Decompiled source (never shipped): `game/Assembly-CSharp/`.
- Languages: en, br, ru, tr, zhs, zht, es, jp (`ESupportedLanguageCode`). Text comes from Articy (`ArticyDatabase.Localization`).
- Saves: `%USERPROFILE%\AppData\LocalLow\Placeholder Gameworks\Death and Taxes\Saves` (Steam Cloud).
  The user's own, untouched: `../deathandaccess-saves/00_user_original_2026-12-23`.
- Keyboard is read only in `InputManager.Update` and `CreditsController.Update`. Game keys: Escape and F10 menu; arrows and
  WASD scroll comics and the elevator; 1 to 6 choose a floor in the elevator.

## Build
`dotnet build DeathAndTokens/DeathAndTokens.csproj -c Release` deploys to `BepInEx/plugins/DeathAndTokens`; add `-p:NoDeploy=true` to
compile only. Private members of the game are readable (publicized reference).

## Facts read in the code
- Managers and most objects are singletons (`X.instance`), all recreated by `GameManager.RestartGame`: never cache them.
- Clickable things implement `Interactable` (`Interact`, `Hover`, `GetHoverText`): call those, never click by position.
- `DeskItem.GetHoverText` moves on to the next of three texts at every call: read it once per focus, not every frame.
- `Paperwork` in FOCUS status shows what each choice does to ecology, peace, health and prosperity, as plus and minus
  pictures only, or question marks when not known yet (`HoverMark`). Never say more than the picture shows.
- Shop and mirror speech bubbles advance on a timer (`SpeechBubbleManager`).
- `Save()` does nothing in the menu; the game autosaves through `MarkSavegameDirty`.

## User's rules
- Dialogue is read from the text the game shows on screen. Never transcribe its audio (2026-12-23).
- Whether voiced lines are read is a setting in the mod's menu, "Read voiced lines": automatic, always, never (2026-12-23).
- Descriptions are neutral and only say what the picture shows; bar guests are named by their looks, because the game shows no names.

## Pitfalls
- The game's Spanish calls Fate "Destino" and the reaper "Parca": look up each language's own terms (notes/loc) before translating.
- After "A New Chance" the game starts straight in the alternative comic, without the main menu.
- Enter hurries speech bubbles along; Mortimer's coins therefore ignore keys for the first second.
- Panels show texts of the wrong language for one frame after they open (ArticyLocaCaretaker): wait 0.1 s before reading them.
- The game creates its boxes, options and gallery visible and hides them a moment later (on every return to the menu). A screen counts only when it
  is really open: ConfirmScreen waits 0.1 s, OptionsScreen and GalleryView look at lists the game fills first.
- The "Fate on the phone" speaker is also the narrator: no voice clip, or a clip named p-..., means narration (`Speakers.Narration`).
- Text fields select their whole text when opened, and Escape restores the old one: test typing with real keys (tools/post.py), not only injected ones.
- With no options file the game starts in the language of Windows.
- Two letters give orders by place ("the left side of the bundle", day 14; "the bottom row", day 17). Profiles lie in rows of four in the order of
  `OrderIndex`: the desk says where a row starts and the details say row and place. The game itself never checks the place.
- The marking question is translated only the first time it opens; ConfirmScreen takes the game's own translation from the text's ArticyLocaCaretaker.
  The questions for Fate's and your own profile exist in English only.
- Game texts carry list stars, *stress* stars, colour tags inside words and, in Japanese, "_x000D_": change Speech.cs only together with
  tools/check_clean.py, and run it.
- Test windows: Unity ignores keys while minimized or after losing the focus; play.py restores and wakes the window. A second Enter in a talk only
  hurries the 0.7 s fade, it cannot choose an unheard answer.
- `ending` and `day N` of the test channel leave states a real game never has (no world values, days started twice): check a finding in a real run.
