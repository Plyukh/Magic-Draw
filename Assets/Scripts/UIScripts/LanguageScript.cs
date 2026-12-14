using UnityEngine;
using UnityEngine.UI;

public enum Language
{
    Russian = 0,
    English = 1,
    French = 2,
    German = 3,
    SpanishSpain = 4,
    Japanese = 5,
    Korean = 6,
    Polish = 7,
    PortugueseBrazil = 8,
    PortuguesePortugal = 9,
    ChineseSimplified = 10,
    SpanishLatinAmerica = 11,
    ChineseTraditional = 12,
    Turkish = 13,
    Ukrainian = 14,
    Vietnamese = 15
}

public class LanguageScript : MonoBehaviour
{
    private Text languageText;

    private Language language;
    private Language appliedLanguage;
    private bool languageApplied;

    [SerializeField] private string ruText;
    [SerializeField] private string engText;

    private UnlockSystem unlockSystem;

    private void Awake()
    {
        languageText = GetComponent<Text>();
        unlockSystem = FindObjectOfType<UnlockSystem>();
    }

    private void Update()
    {
        if (unlockSystem == null || unlockSystem.languageManager == null)
        {
            return;
        }

        Language current = unlockSystem.languageManager.currentLanguage;
        if (languageApplied && current == appliedLanguage)
        {
            return;
        }

        languageApplied = true;
        appliedLanguage = current;
        SelectLanguage(current);
    }

    public void SelectLanguage(Language Language)
    {
        language = Language;

        languageText.text = Localization.Text(language, engText, ruText);
        LocalizationFont.Apply(languageText, language);
    }
}
