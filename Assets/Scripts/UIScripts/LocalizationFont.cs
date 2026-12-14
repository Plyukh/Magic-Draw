using UnityEngine;
using UnityEngine.UI;

public static class LocalizationFont
{
    static Font pixelFont;

    public static void Apply(Text text, Language language)
    {
        if (text == null)
        {
            return;
        }

        Remember(text.font);
        if (pixelFont != null && text.font != pixelFont)
        {
            text.font = pixelFont;
        }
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
