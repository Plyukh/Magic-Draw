const fs = require("fs");
const path = require("path");

const parts = ["loc_a", "loc_b", "loc_c", "loc_d"].map((name) =>
  require(path.join("P:/Unity/Magic Draw/AgentScripts", name + ".json"))
);
const rows = parts.flat();

function row(en, fr, de, es, ja, ko, pl, br, pt, zh, la, tw, tr, uk, vi) {
  return { en, fr, de, es, ja, ko, pl, br, pt, zh, la, tw, tr, uk, vi };
}

rows.push(
  row("Easy", "Facile", "Leicht", "Fácil", "簡単", "쉬움", "Łatwy", "Fácil", "Fácil", "简单", "Fácil", "簡單", "Kolay", "Легко", "Dễ"),
  row("Normal", "Normal", "Normal", "Normal", "普通", "보통", "Normalny", "Normal", "Normal", "普通", "Normal", "普通", "Normal", "Нормально", "Thường"),
  row("Hard", "Difficile", "Schwer", "Difícil", "難しい", "어려움", "Trudny", "Difícil", "Difícil", "困难", "Difícil", "困難", "Zor", "Складно", "Khó"),
  row("Boss", "Boss", "Boss", "Jefe", "ボス", "보스", "Boss", "Chefe", "Chefe", "首领", "Jefe", "首領", "Patron", "Бос", "Trùm"),
  row("Abilities:", "Capacités :", "Fähigkeiten:", "Habilidades:", "能力：", "능력:", "Zdolności:", "Habilidades:", "Habilidades:", "能力：", "Habilidades:", "能力：", "Yetenekler:", "Здібності:", "Năng lực:"),
  row("Enemies:", "Ennemis :", "Gegner:", "Enemigos:", "敵：", "적:", "Wrogowie:", "Inimigos:", "Inimigos:", "敌人：", "Enemigos:", "敵人：", "Düşmanlar:", "Вороги:", "Kẻ địch:"),
  row("Stage", "Étape", "Abschnitt", "Fase", "段階", "단계", "Etap", "Fase", "Fase", "阶段", "Fase", "階段", "Aşama", "Етап", "Giai đoạn")
);

for (const item of rows) {
  if (item.ja) {
    item.ja = item.ja.replace(/呺/g, "呪").replace(/親爹/g, "親父");
  }
}

const keys = ["en", "fr", "de", "es", "ja", "ko", "pl", "br", "pt", "zh", "la", "tw", "tr", "uk", "vi"];
const seen = new Set();
for (const item of rows) {
  if (seen.has(item.en)) {
    console.error("duplicate", item.en);
    process.exit(1);
  }
  seen.add(item.en);
  for (const key of keys) {
    if (!item[key]) {
      console.error("empty", key, item.en);
      process.exit(1);
    }
  }
}

const outDir = "P:/Unity/Magic Draw/Assets/Resources/Localization";
fs.mkdirSync(outDir, { recursive: true });
const outPath = path.join(outDir, "GameStrings.json");
fs.writeFileSync(outPath, JSON.stringify({ rows }), "utf8");
console.log("rows", rows.length, "bytes", fs.statSync(outPath).size);
const dad = rows.find((item) => item.en === "Dad");
const spell = rows.find((item) => item.en.startsWith("Conjures (Damage: 24)"));
console.log("dad ja", dad && dad.ja);
console.log("conjure ja", spell && spell.ja);
