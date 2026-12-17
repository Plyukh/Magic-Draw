using UnityEngine;
using UnityEngine.UI;

public static class LocalizationFont
{
    static Font pixelFont;
    static Font cjkFont;

    public static void Apply(Text text, Language language)
    {
        if (text == null)
        {
            return;
        }

        Remember(text.font);
        Font font = UsesCjk(language) ? CjkFont() : pixelFont;
        if (font == null || text.font == font)
        {
            return;
        }

        string shown = text.text;
        if (!string.IsNullOrEmpty(shown))
        {
            font.RequestCharactersInTexture(shown, Mathf.Max(text.fontSize, 16), text.fontStyle);
        }

        text.font = font;
        text.text = shown;
    }

    static bool UsesCjk(Language language)
    {
        return language == Language.Japanese
            || language == Language.Korean
            || language == Language.ChineseSimplified
            || language == Language.ChineseTraditional;
    }

    static Font CjkFont()
    {
        if (cjkFont == null)
        {
            cjkFont = Resources.Load<Font>("Fonts/MagicDrawPixelFallback");
        }

        return cjkFont != null ? cjkFont : pixelFont;
    }

    public static void Remember(Font font)
    {
        if (pixelFont == null && IsAlagard(font))
        {
            pixelFont = font;
        }
    }

    public static bool IsAlagard(Font font)
    {
        return font != null && font.name.IndexOf("Alagard", System.StringComparison.OrdinalIgnoreCase) >= 0;
    }
}
