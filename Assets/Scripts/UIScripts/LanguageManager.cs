using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LanguageManager : MonoBehaviour
{
    public Language currentLanguage;

    [SerializeField] private UnlockSystem unlockSystem;

    bool menuBuilt;
    AudioSource clickSound;
    Text settingsHeader;
    readonly List<Image> menuButtons = new List<Image>();
    readonly List<Language> menuLanguages = new List<Language>();
    static Sprite whiteSprite;

    public void SelectEnglishLanguage()
    {
        SelectLanguage(Language.English);
        ApplySettingsTitle();
    }

    public void SelectRussianLanguage()
    {
        SelectLanguage(Language.Russian);
        ApplySettingsTitle();
    }

    public void SelectLanguage(Language language)
    {
        currentLanguage = language;

        if (unlockSystem != null)
        {
            unlockSystem.SaveLanguage();
        }

        RefreshMenuHighlight();
    }

    public void SelectLanguageFromMenu(Language language)
    {
        SelectLanguage(language);
        ApplySettingsTitle();
        if (clickSound != null)
        {
            clickSound.Play();
        }
    }

    public void BuildLanguageMenu()
    {
        if (menuBuilt)
        {
            RefreshMenuHighlight();
            return;
        }

        menuBuilt = true;
        CacheButtonHooks();

        Text sample = GetComponentInChildren<Text>(true);
        if (sample != null)
        {
            LocalizationFont.Remember(sample.font);
        }

        Sprite frame = ButtonFrame();
        HideOriginalLanguageButtons();

        Language[] order = Localization.MenuOrder();
        const int columns = 4;
        const float gap = 8f;
        const float top = 172f;
        const float bottom = -236f;
        const float side = 18f;
        float pageWidth = 422f - side * 2f;
        float pageHeight = top - bottom;
        float buttonSize = Mathf.Min(
            (pageWidth - (columns - 1) * gap) / columns,
            (pageHeight - (columns - 1) * gap) / columns);
        float stride = buttonSize + gap;
        float gridWidth = columns * buttonSize + (columns - 1) * gap;
        float originX = -gridWidth * 0.5f + buttonSize * 0.5f;
        float originY = top - buttonSize * 0.5f;
        for (int i = 0; i < order.Length; i++)
        {
            int column = i % columns;
            int row = i / columns;
            Vector2 position = new Vector2(originX + column * stride, originY - row * stride);
            CreateButton(transform, order[i], frame, position, buttonSize);
        }

        RefreshMenuHighlight();
    }

    void HideOriginalLanguageButtons()
    {
        Transform russian = transform.Find("Russian Button");
        Transform english = transform.Find("English Button");
        if (russian != null)
        {
            russian.gameObject.SetActive(false);
        }

        if (english != null)
        {
            english.gameObject.SetActive(false);
        }
    }

    Sprite ButtonFrame()
    {
        Transform english = transform.Find("English Button");
        if (english == null)
        {
            return WhiteSprite();
        }

        Image image = english.GetComponent<Image>();
        return image != null && image.sprite != null ? image.sprite : WhiteSprite();
    }

    void CacheButtonHooks()
    {
        Transform english = transform.Find("English Button");
        if (english == null)
        {
            return;
        }

        Button button = english.GetComponent<Button>();
        if (button == null)
        {
            return;
        }

        int count = button.onClick.GetPersistentEventCount();
        for (int i = 0; i < count; i++)
        {
            string method = button.onClick.GetPersistentMethodName(i);
            if (method == "Play")
            {
                clickSound = button.onClick.GetPersistentTarget(i) as AudioSource;
            }
            else if (method == "set_text")
            {
                settingsHeader = button.onClick.GetPersistentTarget(i) as Text;
            }
        }
    }

    void CreateButton(Transform parent, Language language, Sprite sprite, Vector2 position, float size)
    {
        GameObject buttonObject = new GameObject(language.ToString(), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(size, size);
        rect.anchoredPosition = position;

        Image image = buttonObject.GetComponent<Image>();
        image.sprite = sprite;
        image.color = Color.white;
        image.preserveAspect = true;

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        Language captured = language;
        button.onClick.AddListener(() => SelectLanguageFromMenu(captured));

        GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        labelObject.transform.SetParent(buttonObject.transform, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        float inset = Mathf.Clamp(size * 0.16f, 8f, 16f);
        labelRect.offsetMin = new Vector2(inset, inset);
        labelRect.offsetMax = new Vector2(-inset, -inset);

        Text label = labelObject.GetComponent<Text>();
        label.font = pixelFont(parent);
        label.text = Localization.ButtonLabel(language);
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.black;
        label.fontSize = 32;
        label.resizeTextForBestFit = true;
        label.resizeTextMinSize = 16;
        label.resizeTextMaxSize = 32;
        label.alignByGeometry = true;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Truncate;
        label.raycastTarget = false;
        LocalizationFont.Apply(label, language);

        menuButtons.Add(image);
        menuLanguages.Add(language);
    }

    static Font pixelFont(Transform parent)
    {
        LanguageManager manager = parent.GetComponentInParent<LanguageManager>(true);
        if (manager == null)
        {
            return null;
        }

        Text[] labels = manager.GetComponentsInChildren<Text>(true);
        for (int i = 0; i < labels.Length; i++)
        {
            if (LocalizationFont.IsAlagard(labels[i].font))
            {
                return labels[i].font;
            }
        }

        return null;
    }

    void RefreshMenuHighlight()
    {
        for (int i = 0; i < menuButtons.Count; i++)
        {
            if (menuButtons[i] == null)
            {
                continue;
            }

            bool selected = menuLanguages[i] == currentLanguage;
            menuButtons[i].color = selected
                ? new Color(1f, 0.82f, 0.35f, 1f)
                : Color.white;
            Text label = menuButtons[i].GetComponentInChildren<Text>();
            if (label != null)
            {
                label.color = Color.black;
            }
        }
    }

    void ApplySettingsTitle()
    {
        if (settingsHeader == null)
        {
            CacheButtonHooks();
        }

        if (settingsHeader == null)
        {
            return;
        }

        settingsHeader.text = Localization.Text(currentLanguage, "Settings", "Настройки");
        LocalizationFont.Apply(settingsHeader, currentLanguage);
    }

    static Sprite WhiteSprite()
    {
        if (whiteSprite != null)
        {
            return whiteSprite;
        }

        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        whiteSprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        return whiteSprite;
    }
}
