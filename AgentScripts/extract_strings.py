# -*- coding: utf-8 -*-
import os, re, json, struct

ROOT = r"P:\Unity\Magic Draw\Assets"
OUT = r"P:\Unity\Magic Draw\AgentScripts\strings.json"

PAIR_KEYS = [
    ("engText", "ruText"),
    ("engName", "ruName"),
    ("engDescription", "ruDescription"),
    ("engType", "ruType"),
    ("engTextName", "ruTextName"),
    ("englishChapterText", "russianChapterText"),
]
ARRAY_PAIRS = [
    ("engEnemies", "ruEnemies"),
    ("engAbilities", "ruAbilities"),
    ("enReplicas", "rusReplicas"),
]

def decode_escapes(s):
    def repl(m):
        return chr(int(m.group(1), 16))
    s = re.sub(r"\\u([0-9a-fA-F]{4})", repl, s)
    s = s.replace(r"\n", "\n").replace(r"\t", "\t").replace(r"\"", '"').replace(r"\/", "/")
    s = s.replace(r"\\", "\\")
    return s

def quote_closed(buf):
    if len(buf) < 2 or buf[0] not in "\"'":
        return False
    q = buf[0]
    esc = False
    for ch in buf[1:]:
        if esc:
            esc = False
            continue
        if ch == "\\" and q == '"':
            esc = True
            continue
        if ch == q:
            return True
    return False

def finish_quoted(buf):
    q = buf[0]
    end = None
    esc = False
    for i, ch in enumerate(buf[1:], 1):
        if esc:
            esc = False
            continue
        if ch == "\\" and q == '"':
            esc = True
            continue
        if ch == q:
            end = i
            break
    inner = buf[1:end] if end is not None else buf[1:]
    inner = re.sub(r"\s*\n\s*", " ", inner)
    inner = re.sub(r" +", " ", inner).strip()
    if q == '"':
        inner = decode_escapes(inner)
    return inner

def parse_value(lines, i):
    line = lines[i]
    m = re.match(r"^  ([A-Za-z0-9_]+):(.*)$", line)
    if not m:
        return None, None, i + 1
    key, rest = m.group(1), m.group(2)
    if rest.startswith(" "):
        rest = rest[1:]
    if rest == "" :
        j = i + 1
        if j < len(lines) and lines[j].startswith("  -"):
            items = []
            while j < len(lines) and lines[j].startswith("  -"):
                item_rest = lines[j][3:]
                if item_rest.startswith(" "):
                    item_rest = item_rest[1:]
                buf = item_rest
                j += 1
                if buf.startswith('"') or buf.startswith("'"):
                    while not quote_closed(buf) and j < len(lines) and not lines[j].startswith("  -") and not re.match(r"^  [A-Za-z0-9_]+:", lines[j]):
                        buf += "\n" + lines[j].strip()
                        j += 1
                    items.append(finish_quoted(buf))
                else:
                    parts = [buf]
                    while j < len(lines) and lines[j].startswith("    ") and not lines[j].startswith("  -"):
                        parts.append(lines[j].strip())
                        j += 1
                    items.append(re.sub(r" +", " ", " ".join(parts)).strip())
            return key, items, j
        return key, "", i + 1
    if rest == "[]":
        return key, [], i + 1
    if rest.startswith('"') or rest.startswith("'"):
        buf = rest
        j = i + 1
        while not quote_closed(buf) and j < len(lines):
            nxt = lines[j]
            if re.match(r"^  [A-Za-z0-9_]+:", nxt) or nxt.startswith("---"):
                break
            buf += "\n" + nxt.strip()
            j += 1
        return key, finish_quoted(buf), j
    parts = [rest]
    j = i + 1
    while j < len(lines) and lines[j].startswith("    "):
        parts.append(lines[j].strip())
        j += 1
    text = re.sub(r" +", " ", " ".join(parts)).strip()
    return key, text, j

def iter_docs(path):
    with open(path, "r", encoding="utf-8") as f:
        lines = f.read().splitlines()
    current = {}
    i = 0
    while i < len(lines):
        if lines[i].startswith("---"):
            if current:
                yield current
            current = {}
            i += 1
            continue
        key, val, i = parse_value(lines, i)
        if key is not None:
            current[key] = val
    if current:
        yield current

def main():
    pairs = {}  # en -> set of ru
    sources = {}
    count_files = 0
    for dirpath, dirnames, filenames in os.walk(ROOT):
        dirnames[:] = [d for d in dirnames if d not in ("_Recovery",) and not d.startswith(".")]
        if "magic-draw" in dirpath.replace("/", "\\").split("\\"):
            continue
        for name in filenames:
            if not name.endswith((".prefab", ".unity")):
                continue
            path = os.path.join(dirpath, name)
            count_files += 1
            rel = os.path.relpath(path, ROOT)
            for doc in iter_docs(path):
                for ek, rk in PAIR_KEYS:
                    if ek in doc and isinstance(doc[ek], str):
                        en = doc[ek].strip()
                        ru = doc.get(rk, "")
                        if isinstance(ru, str):
                            ru = ru.strip()
                        else:
                            ru = ""
                        if not en:
                            continue
                        pairs.setdefault(en, set()).add(ru)
                        sources.setdefault(en, set()).add(rel)
                for ek, rk in ARRAY_PAIRS:
                    ev = doc.get(ek)
                    rv = doc.get(rk)
                    if not isinstance(ev, list):
                        continue
                    if not isinstance(rv, list):
                        rv = [""] * len(ev)
                    for idx, en in enumerate(ev):
                        if not isinstance(en, str):
                            continue
                        en = en.strip()
                        ru = rv[idx].strip() if idx < len(rv) and isinstance(rv[idx], str) else ""
                        if not en:
                            continue
                        pairs.setdefault(en, set()).add(ru)
                        sources.setdefault(en, set()).add(rel)
    entries = []
    conflicts = []
    for en in sorted(pairs, key=lambda s: (s.lower(), s)):
        rus = sorted(x for x in pairs[en] if x)
        if len(rus) > 1:
            conflicts.append({"en": en, "ru": rus})
        entries.append({
            "en": en,
            "ru": rus[0] if rus else "",
            "files": sorted(sources[en])[:8],
        })
    out = {"count": len(entries), "files": count_files, "conflicts": conflicts, "entries": entries}
    with open(OUT, "w", encoding="utf-8") as f:
        json.dump(out, f, ensure_ascii=False, indent=2)
    print("files", count_files, "strings", len(entries), "conflicts", len(conflicts))
    chars = sum(len(e["en"]) for e in entries)
    print("en chars", chars)

def cmap_chars(path):
    data = open(path, "rb").read()
    num_tables = struct.unpack(">H", data[4:6])[0]
    cmap_off = None
    for i in range(num_tables):
        off = 12 + i * 16
        tag = data[off:off+4]
        toff = struct.unpack(">I", data[off+8:off+12])[0]
        if tag == b"cmap":
            cmap_off = toff
            break
    if cmap_off is None:
        return set()
    num = struct.unpack(">H", data[cmap_off+2:cmap_off+4])[0]
    subtables = []
    for i in range(num):
        rec = cmap_off + 4 + i * 8
        plat, enc, off = struct.unpack(">HHI", data[rec:rec+8])
        subtables.append((plat, enc, cmap_off + off))
    chars = set()
    for plat, enc, off in subtables:
        fmt = struct.unpack(">H", data[off:off+2])[0]
        if fmt == 4 and plat == 3:
            seg_count = struct.unpack(">H", data[off+6:off+8])[0] // 2
            end = off + 14
            ends = struct.unpack(">%dH" % seg_count, data[end:end+2*seg_count])
            start = end + 2*seg_count + 2
            starts = struct.unpack(">%dH" % seg_count, data[start:start+2*seg_count])
            delta_off = start + 2*seg_count
            deltas = struct.unpack(">%dh" % seg_count, data[delta_off:delta_off+2*seg_count])
            range_off = delta_off + 2*seg_count
            range_offsets = struct.unpack(">%dH" % seg_count, data[range_off:range_off+2*seg_count])
            for s, e, d, ro in zip(starts, ends, deltas, range_offsets):
                if s == 0xFFFF:
                    continue
                for c in range(s, e+1):
                    if ro == 0:
                        chars.add((c + d) & 0xFFFF)
                    else:
                        # skip glyph id lookup; presence of range means likely mapped
                        chars.add(c)
        elif fmt == 12:
            n = struct.unpack(">I", data[off+12:off+16])[0]
            p = off + 16
            for _ in range(n):
                start, end, _g = struct.unpack(">III", data[p:p+12])
                p += 12
                for c in range(start, end+1):
                    chars.add(c)
    return chars

if __name__ == "__main__":
    main()
    samples = {
        "fr": "éàèùçôêëîïûâÉ",
        "de": "äöüßÄÖÜ",
        "es": "ñáéíóú¿¡",
        "pt": "ãõçáé",
        "pl": "ąćęłńóśźżĄ",
        "tr": "ğşıİçöüĞ",
        "vi": "đăâêôơưáàảãạĐ",
        "uk": "іїєґІЇЄҐ",
        "ru": "абвгдеёжзийклмнопрстуфхцчшщъыьэюяАБВГДЕЁ",
        "cjk": "中文日本語한국어",
    }
    for font in [r"P:\Unity\Magic Draw\Assets\Fonts\Alagard RU.ttf", r"P:\Unity\Magic Draw\Assets\Fonts\alagard.ttf"]:
        chars = cmap_chars(font)
        print(os.path.basename(font), "glyphs", len(chars))
        for name, text in samples.items():
            missing = [ch for ch in text if ord(ch) not in chars]
            print(" ", name, "missing", "".join(missing) if missing else "-")
