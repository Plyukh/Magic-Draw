using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Product : MonoBehaviour
{
    [SerializeField] UnlockSystem unlockSystem;

    [SerializeField] CurrencyBase currencyBase;
    [SerializeField] private GameObject icon;

    public float bonus;
    public float addBonus;
    public float addAddBonus;

    public int currentLvl;
    public int maxLvl;

    public Text lvlText;

    public float[] price;
    public float[] currentValues;
    public float[] addPrice;

    public float[] basePrice;

    public Image[] sliders;
    public Text[] priceTexts;

    public Button buyButton;

    private Shop shop;
    public GameObject effect;
    bool upgrading;

    [SerializeField] private GameObject[] targets;
    [SerializeField] private SkillIcon[] skillIcons;

    public bool damage, effectTime, health, mana, skin;

    float[] shownValues;
    float[] shownPrices;
    int shownLvl = int.MinValue;
    int shownMaxLvl = int.MinValue;

    private void Start()
    {
        if (transform.parent == null || transform.parent.parent == null)
        {
            return;
        }

        shop = transform.parent.parent.GetComponent<Shop>();
    }

    private void Update()
    {
        if (price == null || currentValues == null)
        {
            return;
        }

        if (shownValues == null || shownValues.Length != currentValues.Length || shownPrices == null || shownPrices.Length != price.Length)
        {
            shownValues = new float[currentValues.Length];
            shownPrices = new float[price.Length];
            for (int i = 0; i < shownValues.Length; i++)
            {
                shownValues[i] = float.NaN;
            }

            for (int i = 0; i < shownPrices.Length; i++)
            {
                shownPrices[i] = float.NaN;
            }
        }

        for (int i = 0; i < price.Length && i < currentValues.Length; i++)
        {
            if (shownValues[i] == currentValues[i] && shownPrices[i] == price[i])
            {
                continue;
            }

            shownValues[i] = currentValues[i];
            shownPrices[i] = price[i];

            if (price[i] > 0f && sliders != null && i < sliders.Length && sliders[i] != null)
            {
                sliders[i].fillAmount = currentValues[i] / price[i];
            }

            if (priceTexts != null && i < priceTexts.Length && priceTexts[i] != null)
            {
                priceTexts[i].text = currentValues[i].ToString() + "/" + price[i].ToString();
            }
        }

        if (lvlText != null && (shownLvl != currentLvl || shownMaxLvl != maxLvl))
        {
            shownLvl = currentLvl;
            shownMaxLvl = maxLvl;
            lvlText.text = currentLvl.ToString() + "/" + maxLvl.ToString();
        }
    }

    public ProductProgress ToProgress()
    {
        return new ProductProgress
        {
            bonus = bonus,
            addBonus = addBonus,
            addAddBonus = addAddBonus,
            currentLvl = currentLvl,
            maxLvl = maxLvl,
            price = price,
            currentValues = currentValues,
            addPrice = addPrice,
            basePrice = basePrice
        };
    }

    public void ApplyProgress(ProductProgress data)
    {
        if (data == null)
        {
            return;
        }

        bonus = data.bonus;
        addBonus = data.addBonus;
        addAddBonus = data.addAddBonus;
        currentLvl = data.currentLvl;
        maxLvl = data.maxLvl;

        if (data.price != null)
        {
            price = data.price;
        }

        if (data.currentValues != null)
        {
            currentValues = data.currentValues;
        }

        if (data.addPrice != null)
        {
            addPrice = data.addPrice;
        }

        if (data.basePrice != null)
        {
            basePrice = data.basePrice;
        }
    }

    public ProductUiState CaptureUi()
    {
        return new ProductUiState
        {
            unlockSystem = unlockSystem,
            currencyBase = currencyBase,
            icon = icon,
            lvlText = lvlText,
            sliders = CloneArray(sliders),
            priceTexts = CloneArray(priceTexts),
            buyButton = buyButton,
            effect = effect,
            targets = CloneArray(targets),
            skillIcons = CloneArray(skillIcons),
            damage = damage,
            effectTime = effectTime,
            health = health,
            mana = mana,
            skin = skin
        };
    }

    public void RestoreUi(ProductUiState state)
    {
        if (state == null)
        {
            return;
        }

        unlockSystem = state.unlockSystem;
        currencyBase = state.currencyBase;
        icon = state.icon;
        lvlText = state.lvlText;
        sliders = state.sliders;
        priceTexts = state.priceTexts;
        buyButton = state.buyButton;
        effect = state.effect;
        targets = state.targets;
        skillIcons = state.skillIcons;
        damage = state.damage;
        effectTime = state.effectTime;
        health = state.health;
        mana = state.mana;
        skin = state.skin;
    }

    static T[] CloneArray<T>(T[] source)
    {
        return source != null ? (T[])source.Clone() : null;
    }

    public void AddValues(int index)
    {
        AddPayment(index, 1);
    }

    public void AddPayment(int index, int amount)
    {
        if (upgrading || amount <= 0)
        {
            return;
        }

        currentValues[index] = Mathf.Min(currentValues[index] + amount, price[index]);
        if (IsPaid())
        {
            upgrading = true;
            StartCoroutine(UpProduct());
        }
    }

    bool IsPaid()
    {
        for (int i = 0; i < price.Length; i++)
        {
            if (currentValues[i] + 0.01f < price[i])
            {
                return false;
            }
        }

        return true;
    }

    public void ShowProduct()
    {
        for (int i = 0; i < price.Length; i++)
        {
            if (price[i] > 0)
            {
                sliders[i].gameObject.SetActive(true);
            }
            else
            {
                sliders[i].gameObject.SetActive(false);
            }
        }

        // Buy Button active
        if (currencyBase.earthPoints < price[0])
        {
            buyButton.interactable = false;
            return;
        }
        if (currencyBase.waterPoints < price[1])
        {
            buyButton.interactable = false;
            return;
        }
        if (currencyBase.firePoints < price[2])
        {
            buyButton.interactable = false;
            return;
        }
        if (currencyBase.airPoints < price[3])
        {
            buyButton.interactable = false;
            return;
        }
        if (currencyBase.darkPoints < price[4])
        {
            buyButton.interactable = false;
            return;
        }
        if (currentLvl >= maxLvl)
        {
            buyButton.interactable = false;
            return;
        }

        buyButton.interactable = true;
    }

    public void BuyProduct()
    {
        upgrading = false;
        currencyBase.SetProduct = this;
        buyButton.interactable = false;

        shop.InteractableButtons(false);

        for (int i = 0; i < sliders.Length; i++)
        {
            if (sliders[i].gameObject.activeInHierarchy)
            {
                StartCoroutine(currencyBase.MoveParticle(sliders[i].gameObject, i));
            }
        }
    }

    public void LoadBonus()
    {
        if (health)
        {
            targets[0].GetComponent<PlayerStats>().BaseValues[0] = 50 + bonus;
        }
        else if (mana)
        {
            targets[0].GetComponent<PlayerStats>().BaseValues[1] = 50 + bonus;
        }
        else if (damage)
        {
            for (int i = 0; i < targets.Length; i++)
            {
                targets[i].GetComponent<SkillIcon>().damage = targets[i].GetComponent<SkillIcon>().baseDamage + (int)bonus;
                targets[i].GetComponent<SkillIcon>().Update();
            }
        }
        else if (effectTime)
        {
            for (int i = 0; i < targets.Length; i++)
            {
                targets[i].GetComponent<SkillIcon>().effectTime = targets[i].GetComponent<SkillIcon>().baseEffectTime + bonus;
                targets[i].GetComponent<SkillIcon>().Update();
            }
        }
        else if (skin)
        {
            if(currentLvl > 0)
            {
                OpenNewSkills(true);
            }
        }
    }

    public void ResetBonus()
    {
        currentLvl = 0;
        bonus = 0;
        addBonus = 0;
        for (int i = 0; i < price.Length; i++)
        {
            price[i] = basePrice[i];
        }
        LoadBonus();
    }

    public void OpenNewSkills(bool open)
    {
        for (int i = 0; i < skillIcons.Length; i++)
        {
            skillIcons[i].gameObject.SetActive(open);
        }
    }

    IEnumerator UpProduct()
    {
        Instantiate(effect, icon.transform);

        RectTransform rect1 = icon.GetComponent<RectTransform>();
        RectTransform rect2 = icon.transform.GetChild(0).GetComponent<RectTransform>();
        Vector2 addValues = new Vector2(5,5);
        for (int i = 0; i < 10; i++)
        {
            yield return new WaitForSeconds(0.075f);
            rect1.sizeDelta += addValues;
            rect2.sizeDelta += addValues;
        }
        for (int i = 0; i < 10; i++)
        {
            yield return new WaitForSeconds(0.075f);
            rect1.sizeDelta -= addValues;
            rect2.sizeDelta -= addValues;
        }

        shop.InteractableButtons(true);
        currentLvl += 1;
        addBonus += addAddBonus;
        bonus += addBonus;

        if (damage)
        {
            for (int i = 0; i < targets.Length; i++)
            {
                targets[i].GetComponent<SkillIcon>().damage = targets[i].GetComponent<SkillIcon>().baseDamage + (int)bonus;
            }
        }
        else if (effectTime)
        {
            for (int i = 0; i < targets.Length; i++)
            {
                targets[i].GetComponent<SkillIcon>().effectTime = targets[i].GetComponent<SkillIcon>().baseEffectTime + bonus;
            }
        }
        else if (skin)
        {
            for (int i = 0; i < unlockSystem.skills.Length; i++)
            {
                SkillIcon skillIcon = unlockSystem.skills[i];

                if (skillIcon.engType == "Dark")
                {
                    unlockSystem.UnlockSkill(skillIcon);
                }
            }

            unlockSystem.UnlockSkin(2);
            unlockSystem.skins[2].SelectSkin();

            //Effect
            Instantiate(targets[0], transform.parent.parent.parent.parent.parent.position, transform.rotation, transform.parent.parent.parent.parent.parent);
        }

        for (int i = 0; i < currentValues.Length; i++)
        {
            currentValues[i] = 0;

            if(currentLvl == maxLvl)
            {
                price[i] = 0;
            }
            else
            {
                price[i] += addPrice[i];
            }
        }

        unlockSystem.SaveProducts();
        unlockSystem.UnlockAchivement(14);
        unlockSystem.UnlockAchivement(15);
        upgrading = false;
        ShowProduct();

        StopCoroutine(UpProduct());
    }
}

[System.Serializable]
public class ProductProgress
{
    public float bonus;
    public float addBonus;
    public float addAddBonus;
    public int currentLvl;
    public int maxLvl;
    public float[] price;
    public float[] currentValues;
    public float[] addPrice;
    public float[] basePrice;
}

public class ProductUiState
{
    public UnlockSystem unlockSystem;
    public CurrencyBase currencyBase;
    public GameObject icon;
    public Text lvlText;
    public Image[] sliders;
    public Text[] priceTexts;
    public Button buyButton;
    public GameObject effect;
    public GameObject[] targets;
    public SkillIcon[] skillIcons;
    public bool damage;
    public bool effectTime;
    public bool health;
    public bool mana;
    public bool skin;
}
