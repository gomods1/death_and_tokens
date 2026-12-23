"""Decode notes/loc/*.bin (Articy localization: aligned key/value strings) to notes/loc/<lang>.json."""
import os, struct, json, glob
d = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "notes", "loc")
for f in sorted(glob.glob(os.path.join(d, "*.bin"))):
    b = open(f, "rb").read(); p = 0; s = []
    while p + 4 <= len(b):
        n = struct.unpack_from("<I", b, p)[0]
        if 0 < n < 20000 and p + 4 + n <= len(b):
            try: t = b[p + 4:p + 4 + n].decode("utf-8")
            except UnicodeDecodeError: p += 4; continue
            if "\x00" not in t: s.append(t); p += 4 + ((n + 3) & ~3); continue
        s.append("") if n == 0 else None; p += 4
    keys = [i for i, t in enumerate(s) if t.startswith("Ntt_") or t.startswith("DFr_") or t.startswith("General.")]
    lang = f.split("_")[-1][:-4]; json.dump(s, open(os.path.join(d, lang + ".raw.json"), "w", encoding="utf-8"), ensure_ascii=False)
    print(lang, len(s), "strings", len(keys), "keys; sample", [x[:40] for x in s[:7]])
