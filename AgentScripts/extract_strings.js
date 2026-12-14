const fs = require("fs");
const path = require("path");

const ROOT = "P:\\Unity\\Magic Draw\\Assets";
const OUT = "P:\\Unity\\Magic Draw\\AgentScripts\\strings.json";

const PAIR_KEYS = [
  ["engText", "ruText"],
  ["engName", "ruName"],
  ["engDescription", "ruDescription"],
  ["engType", "ruType"],
  ["engTextName", "ruTextName"],
  ["englishChapterText", "russianChapterText"],
];
const ARRAY_PAIRS = [
  ["engEnemies", "ruEnemies"],
  ["engAbilities", "ruAbilities"],
  ["enReplicas", "rusReplicas"],
];

function decodeEscapes(s) {
  s = s.replace(/\\u([0-9a-fA-F]{4})/g, (_, h) => String.fromCharCode(parseInt(h, 16)));
  s = s.replace(/\\n/g, "\n").replace(/\\t/g, "\t").replace(/\\"/g, '"').replace(/\\\//g, "/");
  s = s.replace(/\\\\/g, "\\");
  return s;
}

function quoteClosed(buf) {
  if (buf.length < 2 || (buf[0] !== '"' && buf[0] !== "'")) return false;
  const q = buf[0];
  let esc = false;
  for (let i = 1; i < buf.length; i++) {
    const ch = buf[i];
    if (esc) { esc = false; continue; }
    if (ch === "\\" && q === '"') { esc = true; continue; }
    if (ch === q) return true;
  }
  return false;
}

function finishQuoted(buf) {
  const q = buf[0];
  let end = -1;
  let esc = false;
  for (let i = 1; i < buf.length; i++) {
    const ch = buf[i];
    if (esc) { esc = false; continue; }
    if (ch === "\\" && q === '"') { esc = true; continue; }
    if (ch === q) { end = i; break; }
  }
  let inner = end >= 0 ? buf.slice(1, end) : buf.slice(1);
  inner = inner.replace(/\s*\n\s*/g, " ").replace(/ +/g, " ").trim();
  if (q === '"') inner = decodeEscapes(inner);
  return inner;
}

function parseValue(lines, i) {
  const line = lines[i];
  const m = /^  ([A-Za-z0-9_]+):(.*)$/.exec(line);
  if (!m) return [null, null, i + 1];
  const key = m[1];
  let rest = m[2].startsWith(" ") ? m[2].slice(1) : m[2];
  if (rest === "") {
    let j = i + 1;
    if (j < lines.length && lines[j].startsWith("  -")) {
      const items = [];
      while (j < lines.length && lines[j].startsWith("  -")) {
        let itemRest = lines[j].slice(3);
        if (itemRest.startsWith(" ")) itemRest = itemRest.slice(1);
        let buf = itemRest;
        j++;
        if (buf.startsWith('"') || buf.startsWith("'")) {
          while (!quoteClosed(buf) && j < lines.length && !lines[j].startsWith("  -") && !/^  [A-Za-z0-9_]+:/.test(lines[j])) {
            buf += "\n" + lines[j].trim();
            j++;
          }
          items.push(finishQuoted(buf));
        } else {
          const parts = [buf];
          while (j < lines.length && lines[j].startsWith("    ") && !lines[j].startsWith("  -")) {
            parts.push(lines[j].trim());
            j++;
          }
          items.push(parts.join(" ").replace(/ +/g, " ").trim());
        }
      }
      return [key, items, j];
    }
    return [key, "", i + 1];
  }
  if (rest === "[]") return [key, [], i + 1];
  if (rest.startsWith('"') || rest.startsWith("'")) {
    let buf = rest;
    let j = i + 1;
    while (!quoteClosed(buf) && j < lines.length) {
      const nxt = lines[j];
      if (/^  [A-Za-z0-9_]+:/.test(nxt) || nxt.startsWith("---")) break;
      buf += "\n" + nxt.trim();
      j++;
    }
    return [key, finishQuoted(buf), j];
  }
  const parts = [rest];
  let j = i + 1;
  while (j < lines.length && lines[j].startsWith("    ")) {
    parts.push(lines[j].trim());
    j++;
  }
  return [key, parts.join(" ").replace(/ +/g, " ").trim(), j];
}

function* iterDocs(filePath) {
  const lines = fs.readFileSync(filePath, "utf8").split(/\r?\n/);
  let current = {};
  let i = 0;
  while (i < lines.length) {
    if (lines[i].startsWith("---")) {
      if (Object.keys(current).length) yield current;
      current = {};
      i++;
      continue;
    }
    const [key, val, next] = parseValue(lines, i);
    if (key != null) current[key] = val;
    i = next;
  }
  if (Object.keys(current).length) yield current;
}

function walk(dir, files) {
  for (const name of fs.readdirSync(dir)) {
    if (name === "_Recovery" || name === "magic-draw") continue;
    const full = path.join(dir, name);
    const st = fs.statSync(full);
    if (st.isDirectory()) walk(full, files);
    else if (name.endsWith(".prefab") || name.endsWith(".unity")) files.push(full);
  }
}

function main() {
  const files = [];
  walk(ROOT, files);
  const pairs = new Map();
  const sources = new Map();
  for (const file of files) {
    const rel = path.relative(ROOT, file);
    for (const doc of iterDocs(file)) {
      for (const [ek, rk] of PAIR_KEYS) {
        if (typeof doc[ek] !== "string") continue;
        const en = doc[ek].trim();
        const ru = typeof doc[rk] === "string" ? doc[rk].trim() : "";
        if (!en) continue;
        if (!pairs.has(en)) pairs.set(en, new Set());
        if (ru) pairs.get(en).add(ru);
        if (!sources.has(en)) sources.set(en, new Set());
        sources.get(en).add(rel);
      }
      for (const [ek, rk] of ARRAY_PAIRS) {
        const ev = doc[ek];
        if (!Array.isArray(ev)) continue;
        const rv = Array.isArray(doc[rk]) ? doc[rk] : [];
        ev.forEach((enRaw, idx) => {
          if (typeof enRaw !== "string") return;
          const en = enRaw.trim();
          const ru = typeof rv[idx] === "string" ? rv[idx].trim() : "";
          if (!en) return;
          if (!pairs.has(en)) pairs.set(en, new Set());
          if (ru) pairs.get(en).add(ru);
          if (!sources.has(en)) sources.set(en, new Set());
          sources.get(en).add(rel);
        });
      }
    }
  }
  const entries = [];
  const conflicts = [];
  const keys = [...pairs.keys()].sort((a, b) => a.toLowerCase().localeCompare(b.toLowerCase()) || a.localeCompare(b));
  for (const en of keys) {
    const rus = [...pairs.get(en)].sort();
    if (rus.length > 1) conflicts.push({ en, ru: rus });
    entries.push({ en, ru: rus[0] || "", files: [...sources.get(en)].sort().slice(0, 6) });
  }
  fs.writeFileSync(OUT, JSON.stringify({ count: entries.length, files: files.length, conflicts, entries }, null, 2), "utf8");
  const chars = entries.reduce((n, e) => n + e.en.length, 0);
  console.log("files", files.length, "strings", entries.length, "conflicts", conflicts.length, "en chars", chars);
}

function cmapChars(filePath) {
  const data = fs.readFileSync(filePath);
  const numTables = data.readUInt16BE(4);
  let cmapOff = -1;
  for (let i = 0; i < numTables; i++) {
    const off = 12 + i * 16;
    const tag = data.toString("ascii", off, off + 4);
    if (tag === "cmap") cmapOff = data.readUInt32BE(off + 8);
  }
  const chars = new Set();
  if (cmapOff < 0) return chars;
  const num = data.readUInt16BE(cmapOff + 2);
  for (let i = 0; i < num; i++) {
    const rec = cmapOff + 4 + i * 8;
    const plat = data.readUInt16BE(rec);
    const enc = data.readUInt16BE(rec + 2);
    const off = cmapOff + data.readUInt32BE(rec + 4);
    const fmt = data.readUInt16BE(off);
    if (fmt === 4 && plat === 3) {
      const segCount = data.readUInt16BE(off + 6) / 2;
      const end = off + 14;
      const startsOff = end + 2 * segCount + 2;
      const deltaOff = startsOff + 2 * segCount;
      const rangeOff = deltaOff + 2 * segCount;
      for (let s = 0; s < segCount; s++) {
        const e = data.readUInt16BE(end + s * 2);
        const st = data.readUInt16BE(startsOff + s * 2);
        const d = data.readInt16BE(deltaOff + s * 2);
        const ro = data.readUInt16BE(rangeOff + s * 2);
        if (st === 0xffff) continue;
        for (let c = st; c <= e; c++) {
          if (ro === 0) chars.add((c + d) & 0xffff);
          else chars.add(c);
        }
      }
    } else if (fmt === 12) {
      const n = data.readUInt32BE(off + 12);
      let p = off + 16;
      for (let g = 0; g < n; g++) {
        const start = data.readUInt32BE(p);
        const endc = data.readUInt32BE(p + 4);
        p += 12;
        for (let c = start; c <= endc; c++) chars.add(c);
      }
    }
  }
  return chars;
}

main();
const samples = {
  fr: "éàèùçôêëîïûâÉ",
  de: "äöüßÄÖÜ",
  es: "ñáéíóú¿¡",
  pt: "ãõçáé",
  pl: "ąćęłńóśźżĄ",
  tr: "ğşıİçöüĞ",
  vi: "đăâêôơưáàảãạĐ",
  uk: "іїєґІЇЄҐ",
  ru: "абвгдеёжзийклмнопрстуфхцчшщъыьэюяАБВГДЕЁ",
  cjk: "中文日本語한국어",
};
for (const font of [
  "P:\\Unity\\Magic Draw\\Assets\\Fonts\\Alagard RU.ttf",
  "P:\\Unity\\Magic Draw\\Assets\\Fonts\\alagard.ttf",
]) {
  const chars = cmapChars(font);
  console.log(path.basename(font), "codepoints", chars.size);
  for (const [name, text] of Object.entries(samples)) {
    const missing = [...text].filter((ch) => !chars.has(ch.codePointAt(0)));
    console.log(" ", name, missing.length ? missing.join("") : "-");
  }
}
