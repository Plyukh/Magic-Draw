using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameStringTable
{
    public GameStringRow[] rows;
}

[Serializable]
public class GameStringRow
{
    public string en;
    public string fr;
    public string de;
    public string es;
    public string ja;
    public string ko;
    public string pl;
    public string br;
    public string pt;
    public string zh;
    public string la;
    public string tw;
    public string tr;
    public string uk;
    public string vi;
}

public static class Localization
{
    static Dictionary<string, Dictionary<Language, string>> table;
    static bool loaded;

    public static string Text(Language language, string english, string russian = null)
    {
        if (language == Language.English)
        {
            return english ?? "";
        }

        if (language == Language.Russian)
        {
            return string.IsNullOrEmpty(russian) ? (english ?? "") : russian;
        }

        if (string.IsNullOrEmpty(english))
        {
            return "";
        }

        EnsureLoaded();
        Dictionary<Language, string> row;
        string value;
        if (table != null && table.TryGetValue(english, out row) && row.TryGetValue(language, out value) && !string.IsNullOrEmpty(value))
        {
            return value;
        }

        return english;
    }

    public static string[] Texts(Language language, string[] english, string[] russian)
    {
        if (english == null)
        {
            return Array.Empty<string>();
        }

        string[] result = new string[english.Length];
        for (int i = 0; i < english.Length; i++)
        {
            string ru = russian != null && i < russian.Length ? russian[i] : null;
            result[i] = Text(language, english[i], ru);
        }

        return result;
    }

    public static bool IsSameText(string english, string russian, string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return false;
        }

        if (value == english || (!string.IsNullOrEmpty(russian) && value == russian))
        {
            return true;
        }

        EnsureLoaded();
        Dictionary<Language, string> row;
        if (table == null || !table.TryGetValue(english, out row))
        {
            return false;
        }

        foreach (KeyValuePair<Language, string> pair in row)
        {
            if (pair.Value == value)
            {
                return true;
            }
        }

        return false;
    }

    public static string ButtonLabel(Language language)
    {
        switch (language)
        {
            case Language.English: return "Eng";
            case Language.Russian: return "Rus";
            case Language.French: return "Fra";
            case Language.German: return "Deu";
            case Language.SpanishSpain: return "ES";
            case Language.SpanishLatinAmerica: return "AL";
            case Language.PortuguesePortugal: return "PT";
            case Language.PortugueseBrazil: return "BR";
            case Language.Polish: return "Pol";
            case Language.Turkish: return "Tur";
            case Language.Ukrainian: return "Ukr";
            case Language.Vietnamese: return "Vi";
            case Language.Japanese: return "Jpn";
            case Language.Korean: return "Kor";
            case Language.ChineseSimplified: return "Zh";
            case Language.ChineseTraditional: return "Tw";
            default: return language.ToString();
        }
    }

    public static string NativeName(Language language)
    {
        switch (language)
        {
            case Language.English: return "English";
            case Language.Russian: return "Русский";
            case Language.French: return "Français";
            case Language.German: return "Deutsch";
            case Language.SpanishSpain: return "Español (ES)";
            case Language.SpanishLatinAmerica: return "Español (AL)";
            case Language.Japanese: return "日本語";
            case Language.Korean: return "한국어";
            case Language.Polish: return "Polski";
            case Language.PortugueseBrazil: return "Português (BR)";
            case Language.PortuguesePortugal: return "Português (PT)";
            case Language.ChineseSimplified: return "简体中文";
            case Language.ChineseTraditional: return "繁體中文";
            case Language.Turkish: return "Türkçe";
            case Language.Ukrainian: return "Українська";
            case Language.Vietnamese: return "Tiếng Việt";
            default: return language.ToString();
        }
    }

    public static Language[] MenuOrder()
    {
        return new[]
        {
            Language.English,
            Language.Russian,
            Language.French,
            Language.German,
            Language.SpanishSpain,
            Language.SpanishLatinAmerica,
            Language.PortuguesePortugal,
            Language.PortugueseBrazil,
            Language.Polish,
            Language.Turkish,
            Language.Ukrainian,
            Language.Vietnamese,
            Language.Japanese,
            Language.Korean,
            Language.ChineseSimplified,
            Language.ChineseTraditional
        };
    }

    static void EnsureLoaded()
    {
        if (loaded)
        {
            return;
        }

        loaded = true;
        table = new Dictionary<string, Dictionary<Language, string>>();
        TextAsset asset = Resources.Load<TextAsset>("Localization/GameStrings");
        if (asset == null || string.IsNullOrEmpty(asset.text))
        {
            Debug.LogError("Localization table Localization/GameStrings was not found.");
            return;
        }

        GameStringTable file = JsonUtility.FromJson<GameStringTable>(asset.text);
        if (file == null || file.rows == null)
        {
            Debug.LogError("Localization table could not be read.");
            return;
        }

        for (int i = 0; i < file.rows.Length; i++)
        {
            GameStringRow row = file.rows[i];
            if (row == null || string.IsNullOrEmpty(row.en))
            {
                continue;
            }

            Dictionary<Language, string> map = new Dictionary<Language, string>();
            Add(map, Language.French, row.fr);
            Add(map, Language.German, row.de);
            Add(map, Language.SpanishSpain, row.es);
            Add(map, Language.Japanese, row.ja);
            Add(map, Language.Korean, row.ko);
            Add(map, Language.Polish, row.pl);
            Add(map, Language.PortugueseBrazil, row.br);
            Add(map, Language.PortuguesePortugal, row.pt);
            Add(map, Language.ChineseSimplified, row.zh);
            Add(map, Language.SpanishLatinAmerica, row.la);
            Add(map, Language.ChineseTraditional, row.tw);
            Add(map, Language.Turkish, row.tr);
            Add(map, Language.Ukrainian, row.uk);
            Add(map, Language.Vietnamese, row.vi);
            table[row.en] = map;
        }
    }

    static void Add(Dictionary<Language, string> map, Language language, string value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            map[language] = value;
        }
    }
}
