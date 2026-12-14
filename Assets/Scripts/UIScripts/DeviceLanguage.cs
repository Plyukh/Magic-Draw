using System;
using UnityEngine;

public static class DeviceLanguage
{
    public static Language Detect()
    {
        string tag = ReadAndroid();
        if (string.IsNullOrEmpty(tag))
        {
            tag = ReadCulture();
        }

        if (string.IsNullOrEmpty(tag))
        {
            tag = Application.systemLanguage.ToString();
        }

        return Map(tag);
    }

    static string ReadCulture()
    {
        try
        {
            string name = System.Globalization.CultureInfo.CurrentUICulture.Name;
            if (!string.IsNullOrEmpty(name) && name != "iv" && name != "Invariant Language (Invariant Country)")
            {
                return name;
            }
        }
        catch (Exception)
        {
        }

        return null;
    }

    static string ReadAndroid()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (AndroidJavaClass localeClass = new AndroidJavaClass("java.util.Locale"))
            using (AndroidJavaObject locale = localeClass.CallStatic<AndroidJavaObject>("getDefault"))
            {
                if (locale == null)
                {
                    return null;
                }

                try
                {
                    string tag = locale.Call<string>("toLanguageTag");
                    if (!string.IsNullOrEmpty(tag))
                    {
                        return tag.Replace('_', '-');
                    }
                }
                catch (Exception)
                {
                }

                string language = locale.Call<string>("getLanguage");
                if (string.IsNullOrEmpty(language))
                {
                    return null;
                }

                string country = locale.Call<string>("getCountry");
                string script = "";
                try
                {
                    script = locale.Call<string>("getScript");
                }
                catch (Exception)
                {
                }

                if (!string.IsNullOrEmpty(script) && !string.IsNullOrEmpty(country))
                {
                    return language + "-" + script + "-" + country;
                }

                if (!string.IsNullOrEmpty(script))
                {
                    return language + "-" + script;
                }

                if (!string.IsNullOrEmpty(country))
                {
                    return language + "-" + country;
                }

                return language;
            }
        }
        catch (Exception)
        {
            return null;
        }
#else
        return null;
#endif
    }

    public static Language Map(string tag)
    {
        if (string.IsNullOrEmpty(tag))
        {
            return Language.English;
        }

        string lower = tag.Trim().Replace('_', '-').ToLowerInvariant();
        switch (lower)
        {
            case "english": return Language.English;
            case "russian": return Language.Russian;
            case "french": return Language.French;
            case "german": return Language.German;
            case "spanish": return Language.SpanishSpain;
            case "japanese": return Language.Japanese;
            case "korean": return Language.Korean;
            case "polish": return Language.Polish;
            case "portuguese": return Language.PortuguesePortugal;
            case "chinesesimplified": return Language.ChineseSimplified;
            case "chinesetraditional": return Language.ChineseTraditional;
            case "chinese": return Language.ChineseSimplified;
            case "turkish": return Language.Turkish;
            case "ukrainian": return Language.Ukrainian;
            case "vietnamese": return Language.Vietnamese;
        }

        string[] parts = lower.Split('-');
        string language = parts[0];
        string script = "";
        string region = "";
        for (int i = 1; i < parts.Length; i++)
        {
            string part = parts[i];
            if (part.Length == 4)
            {
                script = part;
            }
            else if ((part.Length == 2 || part.Length == 3) && region.Length == 0)
            {
                region = part;
            }
        }

        switch (language)
        {
            case "en":
                return Language.English;
            case "ru":
                return Language.Russian;
            case "fr":
                return Language.French;
            case "de":
                return Language.German;
            case "ja":
                return Language.Japanese;
            case "ko":
                return Language.Korean;
            case "pl":
                return Language.Polish;
            case "tr":
                return Language.Turkish;
            case "uk":
                return Language.Ukrainian;
            case "vi":
                return Language.Vietnamese;
            case "es":
                if (region == "419" || IsLatinAmerica(region))
                {
                    return Language.SpanishLatinAmerica;
                }

                return Language.SpanishSpain;
            case "pt":
                if (region == "br")
                {
                    return Language.PortugueseBrazil;
                }

                return Language.PortuguesePortugal;
            case "zh":
                if (script == "hant" || region == "tw" || region == "hk" || region == "mo")
                {
                    return Language.ChineseTraditional;
                }

                return Language.ChineseSimplified;
        }

        return Language.English;
    }

    static bool IsLatinAmerica(string region)
    {
        switch (region)
        {
            case "mx":
            case "ar":
            case "co":
            case "cl":
            case "pe":
            case "ve":
            case "uy":
            case "ec":
            case "gt":
            case "cu":
            case "bo":
            case "do":
            case "hn":
            case "py":
            case "sv":
            case "ni":
            case "cr":
            case "pa":
            case "pr":
            case "us":
                return true;
        }

        return false;
    }
}
