"""Runs the clean-up of Speech.cs (same patterns, kept in step by hand) over every text of the game in all languages and
reports what a listener would hear wrong: leftover codes, spoiled emoticons, a space before a mark, lost letters."""
import json, os, re, sys
sys.stdout.reconfigure(encoding="utf-8"); root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
src = open(os.path.join(root, "DeathAndTokens/Speech/Speech.cs"), encoding="utf-8-sig").read()
for need in ('" +([,;:.])(?=\\\\s|$)"', '"<br\\\\s*/?>"', '"_x000D_"'): assert need in src, "Speech.cs no longer has " + need
def strings(o):
    if isinstance(o, str): yield o
    else:
        for v in (o.values() if isinstance(o, dict) else o if isinstance(o, list) else ()): yield from strings(v)
def clean(s):
    s = re.sub(r"<br\s*/?>", " ", s, flags=re.I).replace("_x000D_", " "); s = re.sub(r"<[^>]*>|\[/?(color|b|i|u|size)[^\]]*\]", "", s, flags=re.I)
    s = re.sub(r"^[ \t]*\*(?:[ \t]+|(?![^*\n]*\*))", "", s.replace("\\n", "\n"), flags=re.M); s = re.sub(r"\{\d+\}", "", re.sub(r"[\n\r]", " ", s))
    s = re.sub(r"\*+(?=[^\s*])([^*\n]+?)(?<=[^\s*])\*+", r"\1", s); s = re.sub(r"(?<=\w)\*(?![\w*])|(?<![\w*])\*(?=\w)", "", s)
    return re.sub(r" +([,;:.])(?=\s|$)", r"\1", re.sub("[ \t\u00a0]+", " ", s).strip())
bad = 0
for l in "en br ru tr zhs zht es jp".split():
    S = set(strings(json.load(open(f"{root}/notes/loc/{l}.raw.json", encoding="utf-8")))); f = []
    for s in S:
        c = clean(s)
        if re.search(r"_x000D_|</?(color|size|b|i)\b|\{\d", c): f.append(("code left", s, c))
        if re.search(r" [,;:.](\s|$)", c): f.append(("space before mark", s, c))
        if re.search(r"(?<=\w)\*(?![\w*])", c): f.append(("stray star", s, c))
        if len(re.findall(r" [;:][)(vDP]", s)) != len(re.findall(r" [;:][)(vDP]", c)) and "<" not in s: f.append(("emoticon", s, c))
    bad += len(f); print(f"{l}: {len(S)} texts, {len(f)} problems"); [print("  ", k, repr(a[:90]), "->", repr(b[:90])) for k, a, b in f[:3]]
print("Any human:", clean("<b><color=#1>Any h</color></b><b><color=#1>uman</color></b> with"), "|", clean("tradición <i></i>, ¿no?")); sys.exit(bad > 0)
