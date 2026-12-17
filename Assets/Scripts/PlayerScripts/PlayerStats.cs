using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerStats : Health
{
    private Collider2D collider;

    [SerializeField] private float[] baseValue;

    [SerializeField] private float[] maxValue;

    [SerializeField] private float[] currentValue;

    [SerializeField] private Image[] sliders;
    [SerializeField] private int lvl;
    [SerializeField] private int addStats;
    [SerializeField] private Text currentLvlText;
    [SerializeField] private Text[] valueText;
    [SerializeField] private GameObject lvlUpEffect;

    [SerializeField] private float requiredXP;

    [SerializeField] private GameObject stats;
    [SerializeField] private Chapter chapter;

    [SerializeField] private AddValueEffect addHealthEffect, addManaEffect;
    [SerializeField] private GameObject applyDamageEffect, applyMagicEffect;
    [SerializeField] private GameObject destroyEffect;

    private AudioSource audioSource;
    [SerializeField] AudioClip hit, dead;

    [SerializeField] private GameObject ShoopUI;
    [SerializeField] private Button[] shopButtons;
    private bool shopping,hub;

    private UnlockSystem unlockSystem;
    private GameOver gameOver;
    private Pause pause;

    [HideInInspector] public bool cheat;

    float[] shownStat;
    float[] shownStatMax;
    int shownLvl = int.MinValue;

    public float CurrentLvl
    {
        get
        {
            return lvl;
        }
    }
    public float CurrentMana
    {
        get
        {
            return currentValue[1];
        }
    }
    public float CurrentXP
    {
        get
        {
            return currentValue[2];
        }
    }
    public float MaxMana
    {
        get
        {
            return maxValue[1];
        }
    }
    public float MaxHealth
    {
        get
        {
            return maxValue[0];
        }
    }
    public float MaxXp
    {
        get
        {
            return maxValue[2];
        }
    }
    public Chapter Chapter
    {
        get
        {
            return chapter;
        }
    }
    public GameObject Stats
    {
        get
        {
            return stats;
        }
    }
    public float[] BaseValues
    {
        get
        {
            return baseValue;
        }
        set
        {
            baseValue = value;
        }
    }

    private void Awake()
    {
        collider = GetComponent<Collider2D>();
        audioSource = GetComponent<AudioSource>();
        unlockSystem = FindObjectOfType<UnlockSystem>();
        gameOver = FindObjectOfType<GameOver>();
        pause = FindObjectOfType<Pause>();
    }

    private void Update()
    {

        //Scrennshot
        if (Input.GetKeyDown(KeyCode.Space) && tag == "Player")
        {
            ScreenCapture.CaptureScreenshot("Screenshot.png");
        }

        maxHP = maxValue[0];
        currentHP = currentValue[0];

        if (shownLvl != lvl)
        {
            shownLvl = lvl;
            currentLvlText.text = lvl.ToString();
        }

        if (shownStat == null || shownStat.Length != sliders.Length)
        {
            shownStat = new float[sliders.Length];
            shownStatMax = new float[sliders.Length];
            for (int i = 0; i < sliders.Length; i++)
            {
                shownStat[i] = float.NaN;
                shownStatMax[i] = float.NaN;
            }
        }

        for (int i = 0; i < sliders.Length; i++)
        {
            if (shownStat[i] == currentValue[i] && shownStatMax[i] == maxValue[i])
            {
                continue;
            }

            shownStat[i] = currentValue[i];
            shownStatMax[i] = maxValue[i];
            sliders[i].fillAmount = currentValue[i] / maxValue[i];
            valueText[i].text = currentValue[i].ToString() + "/" + maxValue[i].ToString();
        }

        for (int i = 0; i < maxValue.Length - 1; i++)
        {
            if(currentValue[i] > maxValue[i])
            {
                currentValue[i] = maxValue[i];
            }
        }
    }

    public void AddBonus(float HealthBonus, float ManaBonus)
    {
        maxValue[0] = maxValue[0] + HealthBonus;
        maxValue[1] = maxValue[1] + ManaBonus;
    }

    public void ApplyDamage(float Damage, bool Ghost_Projectile = false, bool Animation_Sound = true)
    {
        if (Damage > 0)
        {
            if (Ghost_Projectile == false)
            {
                SwordItems sword = EquippedSword();
                if (sword != null)
                {
                    float Initial_Damage = Damage;
                    sword.Block(ref Damage);
                    AddXP(Initial_Damage / 10);
                }
            }

            AddValueEffect ApplyDamageEffect = Instantiate(applyDamageEffect.GetComponent<AddValueEffect>(), sliders[0].transform);
            ApplyDamageEffect.effectValue = -Damage;

            Damage = Mathf.Round(Damage);
            if (!cheat)
            {
                currentValue[0] -= Damage;
            }

            if (currentValue[0] <= 0)
            {
                currentValue[0] = 0;
                Death();
                return;
            }

            StartCoroutine(ApplyDamageCoroutine());

            if (Animation_Sound == true)
            {
                audioSource.clip = hit;
                audioSource.pitch = 1.25f;
                audioSource.Play();

                unlockSystem.UnlockAchivement(5);
            }
        }
    }

    public override void Death()
    {
        Death(true);
    }

    public void Death(bool allowReincarnation)
    {
        collider.isTrigger = false;

        StartCoroutine(pause.PauseDead(1.5f));

        GetComponent<PlayerAnimations>().Dead();
        Instantiate(destroyEffect, gameObject.transform);

        audioSource.clip = dead;
        audioSource.pitch = 1f;
        audioSource.Play();

        if (allowReincarnation)
        {
            AmuletItems amulet = FindObjectOfType<AmuletItems>();
            if (amulet != null && amulet.reincarnation)
            {
                amulet.Reincarnation();
                return;
            }
        }

        unlockSystem.UnlockAchivement(0);

        YandexAds.MarkRunOver();
        gameOver.Game_Over();
    }

    public void ResetStats()
    {
        RunCheckpoint.Clear();

        unlockSystem.products[8].LoadBonus();
        unlockSystem.products[9].LoadBonus();

        maxValue[0] = baseValue[0];
        maxValue[1] = baseValue[1];
        maxValue[2] = baseValue[2];

        collider.isTrigger = true;

        lvl = 1;
        requiredXP = 15;

        for (int i = 0; i < currentValue.Length; i++)
        {
            currentValue[i] = 0;
        }
    }

    public void CaptureRunStats(out int level, out float xpRequired, out float[] current, out float[] max)
    {
        level = lvl;
        xpRequired = requiredXP;
        current = (float[])currentValue.Clone();
        max = (float[])maxValue.Clone();
    }

    public void ApplyRunStats(int level, float xpRequired, float[] current, float[] max)
    {
        lvl = level;
        requiredXP = xpRequired;
        shopping = false;
        hub = false;

        if (current != null)
        {
            for (int i = 0; i < currentValue.Length && i < current.Length; i++)
            {
                currentValue[i] = current[i];
            }
        }
        if (max != null)
        {
            for (int i = 0; i < maxValue.Length && i < max.Length; i++)
            {
                maxValue[i] = max[i];
            }
        }

        collider.isTrigger = true;
        stats.SetActive(true);
    }

    Transform swordSocket;

    SwordItems EquippedSword()
    {
        if (swordSocket == null)
        {
            Transform[] all = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].name == "Sword" && all[i].CompareTag("Sword"))
                {
                    swordSocket = all[i];
                    break;
                }
            }
        }

        if (swordSocket == null || swordSocket.childCount == 0)
        {
            return null;
        }

        return swordSocket.GetChild(0).GetComponent<SwordItems>();
    }

    public void ApplyMagic(float Magic, out bool canCast)
    {
        canCast = true;
        if(Magic <= currentValue[1])
        {
            if(Magic != 0)
            {
                AddValueEffect ApplyMagicEffect = Instantiate(applyMagicEffect.GetComponent<AddValueEffect>(), sliders[1].transform);
                ApplyMagicEffect.effectValue = -Magic;
                if (!cheat)
                {
                    currentValue[1] -= Magic;
                }
            }
        }
        else
        {
            canCast = false;
        }
    }
    public void ApplyMagicRecovery(float MagicRecovery)
    {
        currentValue[1] += MagicRecovery;

        if (currentValue[1] >= maxValue[1])
        {
            currentValue[1] = maxValue[1];
        }
    }
    public void ApplyMagicRecoveryEffect(float Division)
    {
        AddValueEffect mana = Instantiate(addManaEffect, sliders[1].transform);

        mana.valueType = Value.Mana;
        mana.division = Division;
        mana.value = maxValue[1];
        mana.playerStats = this;
    }
    public override void ApplyHeal(float Heal)
    {
        if (currentHP > 0 || FindObjectOfType<Angel>() || lvl == 1 && currentValue[0] == 0 && currentValue[1] == 0)
        {
            currentValue[0] += Heal;

            if (currentValue[0] >= maxValue[0])
            {
                currentValue[0] = maxValue[0];
            }
        }
    }
    public void ApplyHealEffect(float Division)
    {
        AddValueEffect hp = Instantiate(addHealthEffect, sliders[0].transform);
        hp.valueType = Value.Health;
        hp.division = Division;
        hp.value = maxValue[0];
        hp.playerStats = this;
    }
    public void AddXP(double XP)
    {
        XP = System.Math.Round(XP, 0, System.MidpointRounding.AwayFromZero);
        if (XP > 0)
        {
            FindObjectOfType<CanvasEffectManager>().SpawnXPEffect(XP.ToString());
            if (CurrentLvl < 75)
            {
                currentValue[2] += System.Convert.ToInt32(XP);
                if (currentValue[2] >= maxValue[2])
                {
                    lvl += 1;

                    float bufetXP;

                    bufetXP = currentValue[2] - maxValue[2];

                    maxValue[2] += requiredXP;

                    requiredXP += 5;

                    currentValue[2] = 0;
                    currentValue[2] += bufetXP;

                    LvlUp();
                }
            }
            else
            {
                currentValue[2] = maxValue[2];
            }
        }
    }

    void FirstStage()
    {
        if (shopping)
        {
            ShoopUI.SetActive(true);
            shopping = false;
            CurrencyBase currencyBase = FindFirstObjectByType<CurrencyBase>(FindObjectsInactive.Include);
            if (currencyBase != null)
            {
                currencyBase.ShowInShop();
            }

            for (int i = 0; i < shopButtons.Length; i++)
            {
                shopButtons[i].interactable = true;
            }
        }
        else if (hub)
        {
            gameOver.StartButton.SetActive(true);
            hub = false;
        }
        else if (lvl == 1 && currentValue[0] == 0 && currentValue[1] == 0)
        {
            stats.SetActive(true);
            chapter.Open_Close_Book();
            chapter.transform.GetChild(0).GetChild(0).GetChild(0).GetComponent<SkillIcon>().IconInfo.LvlUpButton();
            chapter.BookButton.interactable = false;
            ApplyHealEffect(1);
            ApplyMagicRecoveryEffect(1);
        }
    }
    public void Shoping()
    {
        shopping = true;
    }
    public void Hub()
    {
        hub = true;
    }

    public void LvlUp()
    {
        maxValue[0] += addStats;
        maxValue[1] += addStats;

        chapter.Open_Close_Book();
        chapter.BookButton.interactable = false;

        Instantiate(lvlUpEffect, gameObject.transform.position, lvlUpEffect.transform.rotation, gameObject.transform.parent);
        chapter.transform.GetChild(0).GetChild(0).GetChild(0).GetComponent<SkillIcon>().IconInfo.LvlUpButton();

        ApplyHealEffect(2);
        ApplyMagicRecoveryEffect(2);

        if (CurrentLvl == 5)
        {
            unlockSystem.UnlockAchivement(7);
        }
        if (CurrentLvl == 10)
        {
            unlockSystem.UnlockAchivement(8);
        }
    }

    public void SetDestroyEffect(GameObject NewEffect)
    {
        destroyEffect = NewEffect;
    }
}