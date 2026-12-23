# Translating the mod's texts

The mod speaks to blind players through their screen reader, so every line is heard, not seen. `DeathAndTokens/Lang/en.txt` is the source and
`es.txt` shows how freely a finished translation may word things. One file per language: br (Brazilian Portuguese), ru, tr, zhs, zht, jp, es.

## Form
- One line per key: `key = text`. Every key of en.txt, in the same order, none added, none left out, no comments. UTF-8 without BOM.
- Keep `{0}`, `{1}`... exactly (their order may change), and `\n` where the source has it. `key_1` is the singular of `key`.
- Never put a `=` problem into a key; the text itself may hold any sign.

## Voice
- Short, plain, neutral. State what the picture shows and nothing more: no guesses, no added feelings, no drama, no hints about the story.
- Speak to the player the way the game does in that language (formal or informal): look at Fate's letters with the lookup tool.
- Avoid saying whether the player, a guest or a customer is a man or a woman where the source leaves it open. Fate is "he" in the game; use the
  game's own pronouns. The cat follows the game too.
- Inserted names and numbers must not need agreement. Prefer "Coins: {0}" to a form that only fits some numbers (Russian above all).
- `pt_...` are parts of a portrait, joined with commas in any order ("dark hair, short, curly, glasses, bow tie, smiling"): phrases in lower
  case that stand alone, without a full stop. The same goes for `kind_`, `hat_`, `globe_`, `marked_`, `at_` and other lines without a full stop.
- Lines starting with `hint_`, `help_` and `set_..._help` explain keys: use the key names a screen reader user of that language knows
  (Tab, Enter, Backspace, Escape, Home, End, F1, Ctrl, arrows; in Spanish "Retroceso"). Never mouse words such as "click".

## The game's words come first
Look terms up before choosing them: `python tools/term.py ru "eraser" "Grim Reaper" "profile" --max 6` prints texts of the game with the game's own
translation. Look at least at: Fate, Grim (Reaper), Mortimer, Lady Pawdington (the cat), conscience, the shop, eraser, Marker of Death, profile, fax, chaos,
ecology, peace, health, prosperity, live, die, day, money or coins, mirror, elevator, office, options, gallery, credits, epilogue, streamer mode.
- Words quoted from a picture stay as they are painted, in English ("Beeps and Boops", "OOPS", "MARKET"); say around them what they are.
- Proper names of music, books or people stay, or take the usual form of the language.

## Check
`python tools/check_lang.py` must show 0 missing and 0 placeholder mismatches for the language, and no longer line still in English. Then read
the whole file once aloud in your head: would a native speaker say it like this?
