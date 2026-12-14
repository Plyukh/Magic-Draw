using UnityEngine;

[System.Serializable]
public class RunCheckpointData
{
    public int stage;
    public bool inMission;
    public int missionCompany = -1;
    public int missionReward = -1;
    public int[] offerCompany;
    public int[] offerReward;
    public bool[] companySelected;
    public bool[] itemSelected;
    public int level;
    public float requiredXP;
    public float[] current;
    public float[] max;
    public float[] skillPoints;
    public int[] skillDamage;
    public float[] skillEffect;
    public bool[] skillOpen;
    public int[] equippedSkill;
    public int healthPotions;
    public int manaPotions;
    public string sword = "";
    public string stave = "";
    public string book = "";
    public string amulet = "";
}

public static class RunCheckpoint
{
    const string Key = "RunCheckpoint";

    public static void Clear()
    {
        if (ES3.KeyExists(Key))
        {
            ES3.DeleteKey(Key);
        }
    }

    public static void SaveSelection(CompanyManager manager)
    {
        RunCheckpointData data = Capture(manager, false, null);
        ES3.Save(Key, data);
    }

    public static void SaveMission(CompanyManager manager, Level company)
    {
        RunCheckpointData data = Capture(manager, true, company);
        ES3.Save(Key, data);
    }

    public static void TryResume(CompanyManager manager)
    {
        if (!ES3.KeyExists(Key))
        {
            return;
        }

        RunCheckpointData data = ES3.Load<RunCheckpointData>(Key);
        if (data == null || data.stage <= 0)
        {
            return;
        }

        if (data.inMission && (data.missionCompany < 0 || data.missionCompany >= manager.Companies.Length))
        {
            Clear();
            return;
        }

        Apply(manager, data);

        GameObject startButton = GameObject.Find("Start Button");
        if (startButton != null)
        {
            startButton.SetActive(false);
        }

        if (data.inMission)
        {
            manager.ResumeMission(data.stage, data.missionCompany, data.missionReward);
        }
        else
        {
            manager.ResumeSelection(data.stage, data.offerCompany, data.offerReward);
        }
    }

    static RunCheckpointData Capture(CompanyManager manager, bool inMission, Level company)
    {
        RunCheckpointData data = new RunCheckpointData();
        data.stage = manager.CurrentStage;
        data.inMission = inMission;
        data.offerCompany = manager.OfferCompany.ToArray();
        data.offerReward = manager.OfferReward.ToArray();

        if (inMission && company != null)
        {
            data.missionCompany = manager.IndexOfCompany(company);
            data.missionReward = company.reward == null ? -1 : manager.IndexOfItem(company.reward);
        }

        data.companySelected = new bool[manager.Companies.Length];
        for (int i = 0; i < manager.Companies.Length; i++)
        {
            data.companySelected[i] = manager.Companies[i].select;
        }

        data.itemSelected = new bool[manager.Items.Length];
        for (int i = 0; i < manager.Items.Length; i++)
        {
            data.itemSelected[i] = manager.Items[i].select;
        }

        PlayerStats player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerStats>();
        player.CaptureRunStats(out data.level, out data.requiredXP, out data.current, out data.max);

        UnlockSystem unlock = Object.FindObjectOfType<UnlockSystem>();
        int skillCount = unlock.skills.Length;
        data.skillPoints = new float[skillCount];
        data.skillDamage = new int[skillCount];
        data.skillEffect = new float[skillCount];
        data.skillOpen = new bool[skillCount];
        for (int i = 0; i < skillCount; i++)
        {
            data.skillPoints[i] = unlock.skills[i].cureentPoints;
            data.skillDamage[i] = unlock.skills[i].damage;
            data.skillEffect[i] = unlock.skills[i].effectTime;
            data.skillOpen[i] = unlock.skills[i].open;
        }

        SpellManager spells = player.GetComponent<SpellManager>();
        data.equippedSkill = new int[spells.currentSpells.Length];
        for (int i = 0; i < spells.currentSpells.Length; i++)
        {
            data.equippedSkill[i] = -1;
            if (spells.currentSpells[i] == null)
            {
                continue;
            }

            for (int j = 0; j < skillCount; j++)
            {
                if (unlock.skills[j].spell == spells.currentSpells[i])
                {
                    data.equippedSkill[i] = j;
                    break;
                }
            }
        }

        Potions potions = Object.FindFirstObjectByType<Potions>(FindObjectsInactive.Include);
        if (potions != null)
        {
            data.healthPotions = potions.healthPotionsNumber;
            data.manaPotions = potions.manaPotionsNumber;
        }
        data.sword = EquippedName("Sword");
        data.stave = EquippedName("Stave");
        data.book = EquippedName("Book");
        data.amulet = EquippedName("Amulet");
        return data;
    }

    static void Apply(CompanyManager manager, RunCheckpointData data)
    {
        if (data.companySelected != null)
        {
            int count = Mathf.Min(data.companySelected.Length, manager.Companies.Length);
            for (int i = 0; i < count; i++)
            {
                manager.Companies[i].select = data.companySelected[i];
            }
        }

        if (data.itemSelected != null)
        {
            int count = Mathf.Min(data.itemSelected.Length, manager.Items.Length);
            for (int i = 0; i < count; i++)
            {
                manager.Items[i].select = data.itemSelected[i];
            }
        }

        PlayerStats player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerStats>();
        player.ApplyRunStats(data.level, data.requiredXP, data.current, data.max);

        UnlockSystem unlock = Object.FindObjectOfType<UnlockSystem>();
        if (data.skillPoints != null)
        {
            int count = Mathf.Min(data.skillPoints.Length, unlock.skills.Length);
            for (int i = 0; i < count; i++)
            {
                unlock.skills[i].cureentPoints = data.skillPoints[i];
                unlock.skills[i].damage = data.skillDamage[i];
                unlock.skills[i].effectTime = data.skillEffect[i];
                unlock.skills[i].open = data.skillOpen[i];
                unlock.skills[i].Update();
            }
        }

        SpellManager spells = player.GetComponent<SpellManager>();
        if (data.equippedSkill != null)
        {
            int count = Mathf.Min(data.equippedSkill.Length, spells.currentSpells.Length);
            for (int i = 0; i < count; i++)
            {
                int skillIndex = data.equippedSkill[i];
                if (skillIndex < 0 || skillIndex >= unlock.skills.Length)
                {
                    spells.currentSpells[i] = null;
                    spells.spellIcons[i].color = new Color(1f, 1f, 1f, 0f);
                    continue;
                }

                SkillIcon skill = unlock.skills[skillIndex];
                spells.currentSpells[i] = skill.spell;
                spells.spellIcons[i].sprite = skill.icon.sprite;
                spells.spellIcons[i].color = Color.white;
            }
        }

        Potions potions = Object.FindFirstObjectByType<Potions>(FindObjectsInactive.Include);
        if (potions != null)
        {
            potions.healthPotionsNumber = data.healthPotions;
            potions.manaPotionsNumber = data.manaPotions;
        }

        Equip(manager, "Sword", data.sword);
        Equip(manager, "Stave", data.stave);
        Equip(manager, "Book", data.book);
        Equip(manager, "Amulet", data.amulet);
    }

    static string EquippedName(string slot)
    {
        GameObject socket = FindSlot(slot);
        if (socket == null || socket.transform.childCount == 0)
        {
            return "";
        }

        return socket.transform.GetChild(0).name.Replace("(Clone)", "").Trim();
    }

    static GameObject FindSlot(string slot)
    {
        Transform[] all = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        GameObject fallback = null;
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i].name != slot)
            {
                continue;
            }

            if (all[i].CompareTag(slot))
            {
                return all[i].gameObject;
            }

            if (fallback == null)
            {
                fallback = all[i].gameObject;
            }
        }

        return fallback;
    }

    static void Equip(CompanyManager manager, string slot, string itemName)
    {
        GameObject socket = FindSlot(slot);
        if (socket == null)
        {
            return;
        }

        for (int i = socket.transform.childCount - 1; i >= 0; i--)
        {
            Object.Destroy(socket.transform.GetChild(i).gameObject);
        }

        if (string.IsNullOrEmpty(itemName))
        {
            return;
        }

        Item template = null;
        for (int i = 0; i < manager.Items.Length; i++)
        {
            if (manager.Items[i].name == itemName)
            {
                template = manager.Items[i];
                break;
            }
        }

        if (template == null)
        {
            return;
        }

        Item copy = Object.Instantiate(template, socket.transform);
        copy.restored = true;
    }
}
