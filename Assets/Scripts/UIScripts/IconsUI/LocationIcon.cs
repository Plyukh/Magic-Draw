using UnityEngine;
using UnityEngine.UI;

public class LocationIcon : Icon
{
    public string[] enemies;
    public string[] engEnemies;
    public string[] ruEnemies;

    private void Awake()
    {
        unlockSystem = FindObjectOfType<UnlockSystem>();
        if (transform.childCount > 0)
        {
            icon = transform.GetChild(0).GetComponent<Image>();
        }
    }

    new public void OpenInfo()
    {
        enemies = Localization.Texts(unlockSystem.languageManager.currentLanguage, engEnemies, ruEnemies);
        base.OpenInfo();
    }
}
