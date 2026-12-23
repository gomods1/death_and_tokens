# Status

## Current state (2026-12-23, session 1)
- BepInEx 5.4.23.5 and a RELEASE build (no test tools) are in the game folder. The live save and options are the user's own again.
- Heard in the game through the mod's keys: main menu, options (language, volumes), streamer page, gallery (all locked), mod settings, both
  intro comics with the look chooser, Fate, desk with every item and drawer, letter, profiles, marking, eraser, effects under the sin bulb,
  phone, fax, elevator, shop with a purchase, mirror, bar (bartender only), ending comic (one ending), Mortimer's offer both ways, all credits.
- Second round, same day, heard in the game: typing in the streamer fields, pause menu and back to the main menu (these with REAL key
  messages, tools/post.py), all bar guests, drinks, the cat's days, ghosts, piggy bank and piglets, egg, paw prints, vote counter with votes made
  up by a test command, being fired, and every ending outcome (story variables set by command; ecology low and prosperity high included).
- Third round, same day: **days 1 to 28 in order to an ending** with REAL key messages and only the mod's speech (tools/play.py, 8 times speed; Spanish),
  no silent key, warning or error; the last day and a new cycle's first day also at normal speed. All 22 talks of the conscience, the red
  paper, Fate's and your own profile (questions answered No), the finale's empty chair and sitting in it, credits in Spanish.
- **Still not done**: marking your own profile or Fate's for real; a letter of day 14 heard since its stray star was fixed; the vote with a real Twitch
  channel (never tried: it joins somebody's chat); a whole playthrough in another language than Spanish; unlocked gallery entries; resolution and screen mode.
- Described: 624 portraits, both intros, 15 endings, heads, clothes, 15 hats, shop and desk objects, snow globe, characters, rooms, drinks, title.
- Strings: all 8 languages complete (tools/check_lang.py). br, ru, tr, zhs, zht and jp were translated from tools/TRANSLATING.md with the game's own
  terms and each heard once in the game (desk, profile, marking question, elevator, shop, mirror, help: tools/languages.py). No native speaker has read them.
- Repository: github.com/gomods1/death_and_tokens; 0.1.0 released 2026-12-23, 0.2.0 the same day under the mod's own name, Death and Tokens. The installer is one more entry in the shared installer codebase (`src/bin/deathandtaxes.rs`).

## Next steps
1. Play sessions by ear; fix what players report (wording above all, and the six new languages).
2. The states listed above as not done.

## Tools
- `sh tools/start.sh`: dev build, deploy, restart behind the user's windows, about 7 s. It plays on the LIVE save: `sh tools/saves.sh test`
  before and `sh tools/saves.sh back` after, game closed (library: ../deathandaccess-saves, 00 is the user's original).
- `python tools/dev.py "key down" "focus fax" "screen desk" "scene Shop" "day 6" "skiptalk" "speed 4" "call DebugAddAllItems" "shot x"`
  (commands: DeathAndTokens/Core/Dev.cs). Pictures to describe from: `tools/*_sheets.py`; check with `tools/check_portraits.py`.
- `python tools/play.py --days N --seconds S --speed X --shop --mirror --seed K`: plays by itself with real key messages, deciding from the speech
  log only, and lists silent keys, odd text and places it cannot leave. It cannot notice what is missing: read play.log afterwards.
- `python tools/conscience.py`: every talk at the mirror. `python tools/check_clean.py`: the text clean-up over all 330,000 game texts.
