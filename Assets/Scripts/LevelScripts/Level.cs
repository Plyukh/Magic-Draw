using UnityEngine;
using UnityEngine.UI;

public class Level : MonoBehaviour
{
    private CompanyManager companyManager;

    [SerializeField] private Portal portal;
    [SerializeField] private Location[] locations;
    [SerializeField] private Text difficultyText;
    public Item reward;

    public string difficulty;
    public string type;
    public int stage;

    public bool select;
    bool startingLevel;

    private UnlockSystem unlockSystem;
    private Language shownLanguage;
    private bool difficultyLabelReady;

    private void Start()
    {
        companyManager = FindObjectOfType<CompanyManager>();
        unlockSystem = FindObjectOfType<UnlockSystem>();

        difficultyText = transform.GetChild(1).GetComponent<Text>();
        Update();

        if (difficulty == "Easy")
        {
            difficultyText.color = new Color32(0,150,0,255);
        }
        else if(difficulty == "Normal")
        {
            difficultyText.color = new Color32(205, 80, 0, 255);
        }
        else if (difficulty == "Hard")
        {
            difficultyText.color = new Color32(150, 0, 0, 255);
        }
        else if (difficulty == "Boss")
        {
            difficultyText.color = new Color32(255, 0, 0, 255);
        }
    }

    public void BeginFromSave(CompanyManager manager)
    {
        companyManager = manager;
        BeginLevel();
    }

    public void StartLevel()
    {
        if (startingLevel)
        {
            return;
        }

        startingLevel = true;
        YandexAds.ShowFullscreenThen(delegate
        {
            startingLevel = false;
            BeginLevel();
        });
    }

    void BeginLevel()
    {
        if (companyManager == null)
        {
            companyManager = FindObjectOfType<CompanyManager>();
        }

        RunCheckpoint.SaveMission(companyManager, this);

        companyManager.CloseScrolls();

        FindObjectOfType<Tutorial>().CompleteTutorial(2);

        for (int i = 0; i < locations.Length; i++)
        {
            if (i < locations.Length - 1)
            {
                locations[i].portal = portal;
                locations[i].nextLocation = locations[i + 1];
            }
            else
            {
                locations[i].nextLocation = null;
                locations[i].companyManager = companyManager;
            }
        }

        if (reward != null)
        {
            companyManager.currentReward = reward;
        }

        YandexAds.ArmRun();
        Portal Portal = Instantiate(portal);
        Portal.location = locations[0];

        FindObjectOfType<SoundController>().NextMusic();
    }

    public void StartTown()
    {
        for (int i = 0; i < locations.Length; i++)
        {
            if (i < locations.Length - 1)
            {
                locations[i].portal = portal;
                locations[i].nextLocation = locations[i + 1];
            }
            else
            {
                locations[i].nextLocation = null;
                locations[i].companyManager = companyManager;
            }
        }

        YandexAds.ArmRun();
        Portal Portal = Instantiate(portal);
        Portal.location = locations[0];
    }

    private void Update()
    {
        Language current = unlockSystem.languageManager.currentLanguage;
        if (difficultyLabelReady && current == shownLanguage)
        {
            return;
        }

        difficultyLabelReady = true;
        shownLanguage = current;

        difficultyText.text = "(" + LocalizedDifficulty(current) + ")";
        LocalizationFont.Apply(difficultyText, current);
    }

    string LocalizedDifficulty(Language language)
    {
        if (difficulty == "Easy")
        {
            return Localization.Text(language, "Easy", "Легко");
        }

        if (difficulty == "Normal")
        {
            return Localization.Text(language, "Normal", "Нормально");
        }

        if (difficulty == "Hard")
        {
            return Localization.Text(language, "Hard", "Сложно");
        }

        if (difficulty == "Boss")
        {
            return Localization.Text(language, "Boss", "Босс");
        }

        return difficulty;
    }
}