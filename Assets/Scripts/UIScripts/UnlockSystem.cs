using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
#if UNITY_ANDROID
using GooglePlayGames;
using GooglePlayGames.BasicApi;
#endif
using UnityEngine.SocialPlatforms;

public class UnlockSystem : MonoBehaviour
{
    [SerializeField] Image bookImage;

    public SkillIcon[] skills;
    public ItemIcon[] items;
    public EnemyIcon[] enemies;
    public LocationIcon[] locations;
    public Achievements[] achievements;
    public Tutorial tutorial;
    public Slider[] settings;
    public CurrencyBase currency;
    public Skin[] skins;
    public Product[] products;
    public LanguageManager languageManager;

    private void Start()
    {
        Initialize();
        LoadAllSaves();
        if (languageManager != null)
        {
            languageManager.BuildLanguageMenu();
        }
        CheckGoogleAchievements();
    }

    public void Initialize()
    {
#if UNITY_ANDROID
        PlayGamesPlatform.Activate();
        Social.localUser.Authenticate((bool success) =>
        {
            if (success)
            {
                CheckGoogleAchievements();
            }
        });
#endif
    }

    public void CheckUnlock(Level Company)
    {
        Company.transform.GetChild(4).GetComponent<Button>().onClick.AddListener(AddLocation);

        void AddLocation()
        {
            UnlockLocation(Company.transform.GetChild(2).GetChild(0).GetComponent<Image>());
            Company.transform.GetChild(4).GetComponent<Button>().onClick.RemoveListener(AddLocation);
        }

        for (int i = 0; i < items.Length; i++)
        {
            if(Company.transform.childCount > 5)
            {
                if (Company.transform.GetChild(5).GetChild(1).GetChild(0).GetComponent<Image>().sprite == items[i].unlockImage.transform.GetChild(1).GetChild(0).GetComponent<Image>().sprite)
                {
                    if (items[i].unlock)
                    {
                        Company.transform.GetChild(5).GetChild(1).GetChild(0).GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                        break;
                    }
                    else
                    {
                        Company.transform.GetChild(5).GetChild(1).GetChild(0).GetComponent<Image>().color = new Color32(0, 0, 0, 255);
                        break;
                    }
                }
            }
        }
        for (int i = 0; i < enemies.Length; i++)
        {
            for (int j = 0; j < Company.transform.GetChild(3).transform.childCount; j++)
            {
                if (Company.transform.GetChild(3).GetChild(j).GetChild(0).GetComponent<Image>().sprite == enemies[i].unlockImage.transform.GetChild(0).GetComponent<Image>().sprite)
                {
                    if (enemies[i].unlock)
                    {
                        Company.transform.GetChild(3).GetChild(j).GetChild(0).GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                        break;
                    }
                    else
                    {
                        Company.transform.GetChild(3).GetChild(j).GetChild(0).GetComponent<Image>().color = new Color32(0, 0, 0, 255);
                        break;
                    }
                }
            }

        }
        for (int i = 2; i < locations.Length; i++)
        {
            if(Company.transform.GetChild(2).GetChild(0).GetComponent<Image>().sprite == locations[i].unlockImage.transform.GetChild(0).GetComponent<Image>().sprite)
            {
                if (locations[i].unlock)
                {
                    Company.transform.GetChild(2).GetChild(0).GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    break;
                }
                else
                {
                    Company.transform.GetChild(2).GetChild(0).GetComponent<Image>().color = new Color32(0, 0, 0, 255);
                    break;
                }
            }
        }
    }

    public void UnlockSkill(SkillIcon skillIcon)
    {
        skillIcon.unlock = true;
        ES3.Save("Skills", skills);
    }
    public void UnlockItem(Item Item)
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i].unlockImage.transform.GetChild(1).GetChild(0).GetComponent<Image>().sprite == Item.icon.transform.GetChild(1).GetChild(0).GetComponent<Image>().sprite)
            {
                if (items[i].unlock == false)
                {
                    items[i].unlock = true;
                    ES3.Save("Items", items);

                    UnlockAchivement(9);
                    UnlockAchivement(12);

                    StopAllCoroutines();
                    bookImage.color = new Color32(255, 255, 255, 255);
                    StartCoroutine(UlockCoroutine(bookImage));
                    break;
                }
            }
        }
    }
    public void UnlockEnemy(float Health, float Speed, string Type)
    {
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i].health == Health && enemies[i].speed == Speed && enemies[i].engType == Type)
            {
                if(enemies[i].unlock == false)
                {
                    enemies[i].unlock = true;
                    ES3.Save("Enemies", enemies);

                    UnlockAchivement(10);
                    UnlockAchivement(12);

                    StopAllCoroutines();
                    bookImage.color = new Color32(255, 255, 255, 255);
                    StartCoroutine(UlockCoroutine(bookImage));
                    break;
                }
            }
        }
    }

    public void UnlockLocation(Image Location)
    {
        for (int i = 2; i < locations.Length; i++)
        {
            if (locations[i].unlockImage.transform.GetChild(0).GetComponent<Image>().sprite == Location.sprite)
            {
                if (locations[i].unlock == false)
                {
                    locations[i].unlock = true;
                    ES3.Save("Locations", locations);

                    UnlockAchivement(11);
                    UnlockAchivement(12);

                    StopAllCoroutines();
                    bookImage.color = new Color32(255,255,255,255);
                    StartCoroutine(UlockCoroutine(bookImage));
                    break;
                }
            }
        }
    }

    public void UnlockAchivement(int Index)
    {
        if (achievements[Index].complete == false)
        {
            if(achievements[Index].chaptersIcons.Length == 0)
            {
                achievements[Index].AddProgress();
            }
            else
            {
                achievements[Index].UpdateProrgeress();
            }

            achievements[Index].Update();

            ES3.Save("Achievements", achievements);

            CheckGoogleAchievements();
        }
    }

    public void UnlockSkin(int index)
    {
        skins[index].unlock = true;
        ES3.Save("Skins", skins);
    }

    bool IsSceneProduct(Product product)
    {
        for (int i = 0; i < products.Length; i++)
        {
            if (products[i] == product)
            {
                return true;
            }
        }

        return false;
    }

    public void SaveProducts()
    {
        if (products == null)
        {
            return;
        }

        ProductProgress[] data = new ProductProgress[products.Length];
        for (int i = 0; i < products.Length; i++)
        {
            if (products[i] != null)
            {
                data[i] = products[i].ToProgress();
            }
        }

        ES3.Save("ProductData", data);
        if (ES3.KeyExists("Products"))
        {
            ES3.DeleteKey("Products");
        }
    }

    public void CheckGoogleAchievements()
    {
        for (int i = 0; i < achievements.Length; i++)
        {
            if (achievements[i].complete && !string.IsNullOrEmpty(achievements[i].achievementID))
            {
                if (Social.localUser.authenticated)
                {
                    Social.ReportProgress(achievements[i].achievementID, 100.0f, (bool success) => { });
                }
            }
        }
    }

    public void SaveSettings()
    {
        float[] Settings = new float[settings.Length];
        for (int i = 0; i < settings.Length; i++)
        {
            Settings[i] = settings[i].value;
        }
        ES3.Save("Settings", Settings);
    }
    public void SaveCurrency()
    {
        ES3.Save("Currency", currency);
    }
    public void SaveLanguage()
    {
        ES3.Save("Language", languageManager);
    }

    public void DeleteAllSaves()
    {
        for (int i = 0; i < skills.Length; i++)
        {
            if(skills[i].engType == "Dark")
            {
                skills[i].unlock = false;
            }
        }
        for (int i = 2; i < items.Length; i++)
        {
            items[i].unlock = false;
        }
        for (int i = 0; i < enemies.Length; i++)
        {
            enemies[i].unlock = false;
        }
        for (int i = 2; i < locations.Length; i++)
        {
            locations[i].unlock = false;
        }
        for (int i = 0; i < achievements.Length; i++)
        {
            achievements[i].complete = false;
            achievements[i].currentProgress = 0;
        }
        for (int i = 1; i < skins.Length; i++)
        {
            skins[i].unlock = false;
        }
        for (int i = 0; i < products.Length; i++)
        {
            products[i].ResetBonus();
        }
        for (int i = 0; i < tutorial.CompleteTutorials.Length; i++)
        {
            tutorial.CompleteTutorials[i] = false;
        }

        skins[0].SelectSkin();
        currency.DeletePoints();

        ES3.Save("Skills", skills);
        ES3.Save("Items", items);
        ES3.Save("Enemies", enemies);
        ES3.Save("Locations", locations);
        ES3.Save("Achievements", achievements);
        ES3.Save("Skins", skins);
        SaveProducts();
        ES3.Save("Currency", currency);
        ES3.Save("Tutorials", tutorial);
        RunCheckpoint.Clear();
    }

    public void LoadAllSaves()
    {
        if (ES3.KeyExists("Skills"))
        {
            SkillIcon[] savedSkills = ES3.Load<SkillIcon[]>("Skills");
            int count = Mathf.Min(skills.Length, savedSkills.Length);
            for (int i = 0; i < count; i++)
            {
                if (savedSkills[i] == null)
                {
                    continue;
                }

                skills[i].maxPoints = savedSkills[i].maxPoints;
                skills[i].cureentPoints = savedSkills[i].cureentPoints;
                skills[i].drawType = savedSkills[i].drawType;
                skills[i].damage = savedSkills[i].damage;
                skills[i].baseDamage = savedSkills[i].baseDamage;
                skills[i].effectTime = savedSkills[i].effectTime;
                skills[i].baseEffectTime = savedSkills[i].baseEffectTime;
                skills[i].manacost = savedSkills[i].manacost;
                skills[i].addDamage = savedSkills[i].addDamage;
                skills[i].addEffectTime = savedSkills[i].addEffectTime;
                skills[i].open = savedSkills[i].open;
            }
        }
        if (ES3.KeyExists("Items"))
        {
            ItemIcon[] savedItems = ES3.Load<ItemIcon[]>("Items");
            int count = Mathf.Min(items.Length, savedItems.Length);
            for (int i = 0; i < count; i++)
            {
                if (savedItems[i] != null)
                {
                    items[i].unlock = savedItems[i].unlock;
                }
            }
        }
        if (ES3.KeyExists("Enemies"))
        {
            EnemyIcon[] savedEnemies = ES3.Load<EnemyIcon[]>("Enemies");
            int count = Mathf.Min(enemies.Length, savedEnemies.Length);
            for (int i = 0; i < count; i++)
            {
                if (savedEnemies[i] != null)
                {
                    enemies[i].unlock = savedEnemies[i].unlock;
                }
            }
        }
        if (ES3.KeyExists("Locations"))
        {
            LocationIcon[] savedLocations = ES3.Load<LocationIcon[]>("Locations");
            int count = Mathf.Min(locations.Length, savedLocations.Length);
            for (int i = 0; i < count; i++)
            {
                if (savedLocations[i] != null)
                {
                    locations[i].unlock = savedLocations[i].unlock;
                }
            }
        }
        if (ES3.KeyExists("Achievements"))
        {
            Achievements[] savedAchievements = ES3.Load<Achievements[]>("Achievements");
            int count = Mathf.Min(achievements.Length, savedAchievements.Length);
            for (int i = 0; i < count; i++)
            {
                if (savedAchievements[i] == null)
                {
                    continue;
                }

                achievements[i].progress = savedAchievements[i].progress;
                achievements[i].currentProgress = savedAchievements[i].currentProgress;
                achievements[i].complete = savedAchievements[i].complete;
            }

            DiscardEasySaveCopies(savedAchievements);
        }
        if (ES3.KeyExists("Tutorials"))
        {
            for (int i = 0; i < tutorial.CompleteTutorials.Length; i++)
            {
                tutorial.CompleteTutorials[i] = ES3.Load<Tutorial>("Tutorials").CompleteTutorials[i];
            }

        }
        if (ES3.KeyExists("Settings"))
        {
            float[] Settings = new float[settings.Length];

            Settings = ES3.Load<float[]>("Settings");

            for (int i = 0; i < settings.Length; i++)
            {
                settings[i].value = Settings[i];
            }
        }
        if (ES3.KeyExists("Currency"))
        {
            CurrencyBase savedCurrency = ES3.Load<CurrencyBase>("Currency");
            currency.airPoints = savedCurrency.airPoints;
            currency.firePoints = savedCurrency.firePoints;
            currency.waterPoints = savedCurrency.waterPoints;
            currency.earthPoints = savedCurrency.earthPoints;
            currency.darkPoints = savedCurrency.darkPoints;
            DiscardEasySaveCopy(savedCurrency);
            currency.Refresh();
        }
        if (ES3.KeyExists("Skins"))
        {
            for (int i = 0; i < skins.Length; i++)
            {
                skins[i].unlock = ES3.Load<Skin[]>("Skins")[i].unlock;
                if (ES3.Load<Skin[]>("Skins")[i].select)
                {
                    skins[i].SelectSkin();
                    break;
                }
            }
        }
        if (products != null && ES3.KeyExists("ProductData"))
        {
            ProductProgress[] saved = ES3.Load<ProductProgress[]>("ProductData");
            if (saved != null)
            {
                int count = Mathf.Min(products.Length, saved.Length);
                for (int i = 0; i < count; i++)
                {
                    if (products[i] == null)
                    {
                        continue;
                    }

                    products[i].ApplyProgress(saved[i]);
                    products[i].LoadBonus();
                }
            }
        }
        else if (products != null && ES3.KeyExists("Products"))
        {
            ProductUiState[] ui = new ProductUiState[products.Length];
            for (int i = 0; i < products.Length; i++)
            {
                if (products[i] != null)
                {
                    ui[i] = products[i].CaptureUi();
                }
            }

            Product[] saved = ES3.Load<Product[]>("Products");
            List<GameObject> orphans = new List<GameObject>();
            if (saved != null)
            {
                int count = Mathf.Min(products.Length, saved.Length);
                for (int i = 0; i < count; i++)
                {
                    Product loaded = saved[i];
                    if (products[i] == null || loaded == null || IsSceneProduct(loaded))
                    {
                        continue;
                    }

                    products[i].ApplyProgress(loaded.ToProgress());
                    loaded.gameObject.SetActive(false);
                    orphans.Add(loaded.gameObject);
                }
            }

            for (int i = 0; i < products.Length; i++)
            {
                if (products[i] == null)
                {
                    continue;
                }

                products[i].RestoreUi(ui[i]);
                products[i].LoadBonus();
            }

            for (int i = 0; i < orphans.Count; i++)
            {
                if (orphans[i] != null)
                {
                    Destroy(orphans[i]);
                }
            }

            SaveProducts();
        }
        if (ES3.KeyExists("Language"))
        {
            LanguageManager savedLanguage = ES3.Load<LanguageManager>("Language");
            Language language = savedLanguage != null ? savedLanguage.currentLanguage : DeviceLanguage.Detect();
            if (savedLanguage != languageManager)
            {
                DiscardEasySaveCopy(savedLanguage);
            }

            if (languageManager != null)
            {
                languageManager.SelectLanguage(language);
            }
        }
        else if (languageManager != null)
        {
            languageManager.SelectLanguage(DeviceLanguage.Detect());
        }

        DiscardLeftoverSaveObjects();
    }

    void DiscardLeftoverSaveObjects()
    {
        GameObject[] roots = gameObject.scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            GameObject root = roots[i];
            if (root != null && root.name == "Easy Save 3 Loaded GameObject")
            {
                Destroy(root);
            }
        }
    }

    static void DiscardEasySaveCopies(Component[] loaded)
    {
        if (loaded == null)
        {
            return;
        }

        for (int i = 0; i < loaded.Length; i++)
        {
            DiscardEasySaveCopy(loaded[i]);
        }
    }

    static void DiscardEasySaveCopy(Component loaded)
    {
        if (loaded == null)
        {
            return;
        }

        GameObject loadedObject = loaded.gameObject;
        if (loadedObject != null && loadedObject.name == "Easy Save 3 Loaded GameObject")
        {
            Object.Destroy(loadedObject);
        }
    }

    public IEnumerator UlockCoroutine(Image image)
    {
        for (int i = 0; i < 25; i++)
        {
            yield return new WaitForSeconds(0.01f);

            image.color -= new Color32(2, 2, 2, 0);
        }
        for (int i = 0; i < 25; i++)
        {
            yield return new WaitForSeconds(0.01f);

            image.color += new Color32(2, 2, 2, 0);
        }

        StartCoroutine(UlockCoroutine(image));
    }
}
