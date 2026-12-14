using UnityEngine;
using UnityEngine.UI;

public class EnemyIcon : Icon
{
    public int health;
    public int speed;
    public int experience;
    public string[] abilities;
    public string[] engAbilities;
    public string[] ruAbilities;

    private void Awake()
    {
        unlockSystem = FindObjectOfType<UnlockSystem>();
        if (transform.childCount == 0)
        {
            return;
        }

        Transform frame = transform.GetChild(0);
        if (frame.childCount == 0)
        {
            return;
        }

        icon = frame.GetChild(0).GetComponent<Image>();
    }

    new public void OpenInfo()
    {
        abilities = Localization.Texts(unlockSystem.languageManager.currentLanguage, engAbilities, ruAbilities);
        base.OpenInfo();
    }
}
