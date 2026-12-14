using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CompanyManager : MonoBehaviour
{
    [SerializeField] private PlayerAnimations player;
    [SerializeField] private Skin skin;
    [SerializeField] private ScrollAnimations[] scrolls;

    [SerializeField] private Item[] items;

    [SerializeField] private Level[] companies;

    public RewardAnimations rewardAnimations;

    public GameObject stageImage;
    public int currentStage;
    public Item currentReward;

    [SerializeField] private Tutorial tutorial;

    readonly List<int> offerCompany = new List<int>();
    readonly List<int> offerReward = new List<int>();
    bool resumeOffers;
    int[] resumeCompanyIndex;
    int[] resumeRewardIndex;

    public Level[] Companies
    {
        get
        {
            return companies;
        }
    }
    public Item[] Items
    {
        get
        {
            return items;
        }
    }
    public int CurrentStage
    {
        get
        {
            return currentStage;
        }
    }
    public List<int> OfferCompany
    {
        get
        {
            return offerCompany;
        }
    }
    public List<int> OfferReward
    {
        get
        {
            return offerReward;
        }
    }

    private void Start()
    {
        ResetPompanies();
        StartCoroutine(ResumeSavedRun());
    }

    IEnumerator ResumeSavedRun()
    {
        yield return null;
        RunCheckpoint.TryResume(this);
    }

    public int IndexOfCompany(Level company)
    {
        string companyName = company.name.Replace("(Clone)", "").Trim();
        for (int i = 0; i < companies.Length; i++)
        {
            if (companies[i].name == companyName && companies[i].stage == company.stage)
            {
                return i;
            }
        }

        return System.Array.IndexOf(companies, company);
    }

    public int IndexOfItem(Item item)
    {
        return System.Array.IndexOf(items, item);
    }

    public void ResumeSelection(int stage, int[] companyIndex, int[] rewardIndex)
    {
        currentStage = stage - 1;
        resumeOffers = true;
        resumeCompanyIndex = companyIndex;
        resumeRewardIndex = rewardIndex;
        OpenScrolls();
    }

    public void ResumeMission(int stage, int companyIndex, int rewardIndex)
    {
        currentStage = stage;
        Level company = Instantiate(companies[companyIndex]);
        company.gameObject.SetActive(false);
        company.reward = rewardIndex >= 0 ? items[rewardIndex] : null;
        company.BeginFromSave(this);
        Destroy(company.gameObject);
    }

    public void OpenScrolls()
    {
        if((currentStage + 1) % 5 != 0)
        {
            for (int i = 0; i < scrolls.Length; i++)
            {
                scrolls[i].gameObject.SetActive(true);
            }
        }
        else
        {
            scrolls[0].gameObject.SetActive(true);
        }
    }
    public void CloseScrolls()
    {
        for (int i = 0; i < scrolls.Length; i++)
        {
            scrolls[i].CloseScrollAnimation();
        }

        stageImage.SetActive(false);
    }

    public void ShowCompanies()
    {
        if(!scrolls[scrolls.Length - 1].transform.GetChild(0).gameObject.activeInHierarchy)
        {
            currentStage += 1;
            ShowStageBanner();

            if (resumeOffers)
            {
                resumeOffers = false;
                PlaceSavedOffers();
                return;
            }

            offerCompany.Clear();
            offerReward.Clear();

            int StageCompaniesLength = 0;
            for (int i = 0; i < companies.Length; i++)
            {
                if(companies[i].stage == currentStage)
                {
                    StageCompaniesLength += 1;
                }
            }
            Level[] StageCompanies = new Level[StageCompaniesLength];
            for (int i = 0; i < companies.Length; i++)
            {
                if (companies[i].stage == currentStage)
                {
                    for (int j = 0; j < StageCompaniesLength; j++)
                    {
                        if(StageCompanies[j] == null)
                        {
                            StageCompanies[j] = companies[i];
                            break;
                        }
                    }
                }
            }
            if (StageCompaniesLength == 1)
            {
                SpawnRandomCompany(0, 0, StageCompanies);
            }
            else if (StageCompaniesLength == 2)
            {
                if(player.GetComponent<Animator>().runtimeAnimatorController == skin.animator)
                {
                    SpawnRandomCompany(1, 0, StageCompanies);
                }
                else
                {
                    SpawnRandomCompany(0, 0, StageCompanies);
                }
            }
            else
            {
                for (int i = 0; i < scrolls.Length; i++)
                {
                    int random = RandomCompany(StageCompanies.Length);
                    SpawnRandomCompany(random, i, StageCompanies);
                }
            }

            RunCheckpoint.SaveSelection(this);
        }
    }

    void ShowStageBanner()
    {
        if(currentStage == 2)
        {
            tutorial.ShowTutorial(2);
        }

        stageImage.SetActive(true);
        Language stageLanguage = FindObjectOfType<UnlockSystem>().languageManager.currentLanguage;
        Text stageLabel = stageImage.transform.GetChild(0).GetComponent<Text>();
        stageLabel.text = Localization.Text(stageLanguage, "Stage", "Этап") + ": " + currentStage;
        LocalizationFont.Apply(stageLabel, stageLanguage);
    }

    void PlaceSavedOffers()
    {
        if (resumeCompanyIndex == null)
        {
            return;
        }

        int count = Mathf.Min(resumeCompanyIndex.Length, scrolls.Length);
        for (int i = 0; i < count; i++)
        {
            int companyIndex = resumeCompanyIndex[i];
            if (companyIndex < 0 || companyIndex >= companies.Length)
            {
                continue;
            }

            Level company = Instantiate(companies[companyIndex], scrolls[i].transform);
            int rewardIndex = resumeRewardIndex != null && i < resumeRewardIndex.Length ? resumeRewardIndex[i] : -1;
            if (rewardIndex >= 0 && rewardIndex < items.Length)
            {
                company.reward = items[rewardIndex];
                Instantiate(company.reward.icon, company.transform);
            }

            FindObjectOfType<UnlockSystem>().CheckUnlock(company);
            offerCompany.Add(companyIndex);
            offerReward.Add(rewardIndex);
        }
    }

    Item RandomItem(Level Company)
    {
        int random = 0;
        Item randomItem = null;

        if (Company.difficulty == "Easy")
        {
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i].itemType == ItemType.HealthPotion)
                {
                    if(currentStage != 1)
                    {
                        randomItem = items[i];
                        break;
                    }
                }
            }
        }
        else if (Company.difficulty == "Normal")
        {
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i].itemType == ItemType.ManaPotion)
                {
                    randomItem = items[i];
                    break;
                }
            }
        }
        else if(Company.difficulty == "Hard" || Company.difficulty == "Boss")
        {
            int itemNumber = 0;
            for (int i = 0; i < items.Length; i++)
            {
                if (Company.stage >= items[i].minStage && Company.stage <= items[i].maxStage && !items[i].select)
                {
                    itemNumber += 1;
                }
            }
            Item[] selectItems = new Item[itemNumber];
            for (int i = 0; i < items.Length; i++)
            {
                if (Company.stage >= items[i].minStage && Company.stage <= items[i].maxStage && !items[i].select)
                {
                    for (int j = 0; j < selectItems.Length; j++)
                    {
                        if (selectItems[j] == null)
                        {
                            selectItems[j] = items[i];
                            break;
                        }
                    }
                }
            }
            random = Random.Range(0, selectItems.Length);
            randomItem = selectItems[random];
        }
        return randomItem;
    } 
    int RandomCompany(int Length)
    {
        int randomCompany = Random.Range(0, Length);

        return randomCompany;
    }
    void SpawnRandomCompany(int random, int i, Level[] Companies)
    {
        if (Companies[random].select == false)
        {
            Level company = Instantiate(Companies[random], scrolls[i].transform);
            Companies[random].select = true;
            if (currentStage != 25)
            {
                company.reward = RandomItem(Companies[random]);
            }
            if (company.reward != null)
            {
                Instantiate(company.reward.icon, company.transform);
                company.reward.select = true;
            }
            offerCompany.Add(System.Array.IndexOf(companies, Companies[random]));
            offerReward.Add(company.reward == null ? -1 : System.Array.IndexOf(items, company.reward));

            FindObjectOfType<UnlockSystem>().CheckUnlock(company);

            for (int j = 0; j < Companies.Length; j++)
            {
                if (Companies[j].stage > 1 && Companies[j].difficulty == Companies[random].difficulty || Companies[j].type == Companies[random].type)
                {
                    if (Companies[j].type != "Dark")
                    {
                        Companies[j].select = true;
                    }
                }
            }
        }
        else
        {
            SpawnRandomCompany(RandomCompany(Companies.Length), i, Companies);
        }
    }

    public void ResetPompanies()
    {
        currentStage = 0;
        currentReward = null;

        for (int i = 0; i < companies.Length; i++)
        {
            companies[i].select = false;
        }
        for (int i = 0; i < items.Length; i++)
        {
            items[i].select = false;
        }
    }
}
