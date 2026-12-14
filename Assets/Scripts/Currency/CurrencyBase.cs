using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CurrencyBase : MonoBehaviour
{
    const int ElementsCount = 5;
    const float LaunchInterval = 0.025f;
    const float FlySpeed = 1600f;
    const float ArriveDistance = 28f;
    const float MaxFlightTime = 0.85f;
    const int MaxFlightParticles = 48;
    const int FlaskStepPerFrame = 80;

    static readonly ParticleSystem.Particle[] buffer = new ParticleSystem.Particle[1000];
    static readonly ParticleSystem.Particle[] flaskBuffer = new ParticleSystem.Particle[1000];

    [SerializeField] private UnlockSystem unlockSystem;

    public int earthPoints;
    public int waterPoints;
    public int firePoints;
    public int airPoints;
    public int darkPoints;

    public int maxPoints;

    readonly int[] values = new int[ElementsCount];
    readonly int[] launchLeft = new int[ElementsCount];
    readonly int[] pendingPay = new int[ElementsCount];
    readonly int[] desiredFlask = new int[ElementsCount];
    readonly Queue<int>[] flightWorth = new Queue<int>[ElementsCount];

    [SerializeField] private ParticleSystem[] pointsUI;
    [SerializeField] private Text[] pointsText;

    [SerializeField] float speed;
    [SerializeField] private GameObject[] targets;
    Product currentProduct;

    [SerializeField] private bool[] moveParticle;

    [SerializeField] ParticleSystem moveEffect;

    ParticleSystem[] flyers;
    bool spending;
    float launchTimer;

    public Product SetProduct
    {
        set
        {
            currentProduct = value;
        }
    }

    void Awake()
    {
        for (int i = 0; i < ElementsCount; i++)
        {
            flightWorth[i] = new Queue<int>(MaxFlightParticles);
        }

        if (moveEffect == null || pointsUI == null || pointsUI.Length < ElementsCount)
        {
            return;
        }

        for (int i = 0; i < ElementsCount; i++)
        {
            if (pointsUI[i] == null)
            {
                return;
            }
        }

        flyers = new ParticleSystem[ElementsCount];
        for (int i = 0; i < ElementsCount; i++)
        {
            flyers[i] = CreateFlyer(i);
        }
    }

    void OnEnable()
    {
        ShowInShop();
    }

    void Start()
    {
        PrepareFlasks();
        Refresh();
    }

    public void ShowInShop()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        StartCoroutine(FillFlasksWhenReady());
    }

    IEnumerator FillFlasksWhenReady()
    {
        yield return null;
        PrepareFlasks();
        Refresh();
    }

    void PrepareFlasks()
    {
        if (pointsUI == null)
        {
            return;
        }

        for (int i = 0; i < pointsUI.Length; i++)
        {
            if (pointsUI[i] == null)
            {
                continue;
            }

            var main = pointsUI[i].main;
            main.playOnAwake = false;
            var emission = pointsUI[i].emission;
            emission.enabled = false;
        }
    }

    void Update()
    {
        if (flyers != null && spending && currentProduct != null)
        {
            FlyPayments();
        }

        PumpFlasks();
    }

    void FlyPayments()
    {
        float delta = Time.deltaTime;
        launchTimer += delta;
        bool busy = false;
        for (int i = 0; i < ElementsCount; i++)
        {
            if (!moveParticle[i] && launchLeft[i] <= 0)
            {
                continue;
            }

            busy = true;
            if (launchTimer >= LaunchInterval)
            {
                LaunchOne(i);
            }

            int arrived = MoveFlyers(i, delta);
            if (arrived > 0)
            {
                currentProduct.AddPayment(i, arrived);
            }

            if (flyers[i] == null)
            {
                moveParticle[i] = false;
            }
            else if (launchLeft[i] <= 0 && flyers[i].particleCount == 0)
            {
                moveParticle[i] = false;
                flyers[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        if (launchTimer >= LaunchInterval)
        {
            launchTimer = 0f;
        }

        if (!busy)
        {
            for (int i = 0; i < ElementsCount; i++)
            {
                int leftover = 0;
                Queue<int> worths = flightWorth[i];
                while (worths != null && worths.Count > 0)
                {
                    leftover += worths.Dequeue();
                }

                if (leftover > 0)
                {
                    currentProduct.AddPayment(i, leftover);
                }
            }

            spending = false;
            ClearFlyers();
            UpdatePoints();
        }
    }

    public void AddPoints(int points, Elements element)
    {
        int index = ElementIndex(element);
        SetPoints(index, GetPoints(index) + points);
        UpdatePoints();
    }

    public IEnumerator MoveParticle(GameObject target, int index)
    {
        SetTarget(target, index);
        int cost = Mathf.CeilToInt(currentProduct.price[index] - 0.0001f);
        int pay = Mathf.Min(cost, GetPoints(index));
        pendingPay[index] = Mathf.Max(0, pay);
        launchLeft[index] = pendingPay[index] == 0 ? 0 : Mathf.Min(pendingPay[index], MaxFlightParticles);
        moveParticle[index] = launchLeft[index] > 0;
        spending = true;
        launchTimer = LaunchInterval;
        yield break;
    }

    public void SetTarget(GameObject target, int i)
    {
        targets[i] = target;
    }

    public void UpdatePoints()
    {
        ApplyPointDisplay(true);
    }

    public void Refresh()
    {
        ApplyPointDisplay(false);
    }

    public void DeletePoints()
    {
        earthPoints = 0;
        waterPoints = 0;
        firePoints = 0;
        airPoints = 0;
        darkPoints = 0;

        for (int i = 0; i < pointsUI.Length; i++)
        {
            pointsUI[i].Clear();
        }

        UpdatePoints();
    }

    void ApplyPointDisplay(bool save)
    {
        if (pointsUI == null || pointsText == null)
        {
            return;
        }

        values[0] = Mathf.Clamp(earthPoints, 0, maxPoints);
        values[1] = Mathf.Clamp(waterPoints, 0, maxPoints);
        values[2] = Mathf.Clamp(firePoints, 0, maxPoints);
        values[3] = Mathf.Clamp(airPoints, 0, maxPoints);
        values[4] = Mathf.Clamp(darkPoints, 0, maxPoints);
        earthPoints = values[0];
        waterPoints = values[1];
        firePoints = values[2];
        airPoints = values[3];
        darkPoints = values[4];

        for (int i = 0; i < pointsUI.Length; i++)
        {
            SyncFlask(i, values[i]);
            pointsText[i].text = values[i].ToString() + "/" + maxPoints.ToString();
        }

        if (save)
        {
            unlockSystem.SaveCurrency();
        }
    }

    void LaunchOne(int index)
    {
        if (launchLeft[index] <= 0 || targets[index] == null || flyers[index] == null)
        {
            return;
        }

        if (flyers[index].particleCount >= flyers[index].main.maxParticles)
        {
            return;
        }

        if (!flyers[index].isPlaying)
        {
            flyers[index].Play();
        }

        int packets = launchLeft[index];
        int pay = pendingPay[index];
        int worth = pay / packets;
        if (pay % packets != 0)
        {
            worth++;
        }

        pendingPay[index] = pay - worth;
        launchLeft[index] = packets - 1;

        ParticleSystem.EmitParams emit = new ParticleSystem.EmitParams();
        emit.velocity = Vector3.zero;
        emit.startLifetime = MaxFlightTime;
        emit.startColor = pointsUI[index].main.startColor.color;
        Vector3 start = pointsUI[index].transform.position + (Vector3)(Random.insideUnitCircle * 14f);
        emit.position = flyers[index].transform.InverseTransformPoint(start);
        flyers[index].Emit(emit, 1);
        flightWorth[index].Enqueue(worth);

        SetPoints(index, GetPoints(index) - worth);
        SyncFlask(index, GetPoints(index));
        pointsText[index].text = GetPoints(index).ToString() + "/" + maxPoints.ToString();
    }

    int MoveFlyers(int index, float delta)
    {
        int count = flyers[index].GetParticles(buffer);
        if (count <= 0 || targets[index] == null)
        {
            return 0;
        }

        Transform space = flyers[index].transform;
        Vector3 target = space.InverseTransformPoint(targets[index].transform.position);
        float step = FlySpeed * Mathf.Max(speed, 1f) / 3.5f * delta;
        float arrive = ArriveDistance * ArriveDistance;
        int write = 0;
        int arrived = 0;
        for (int i = 0; i < count; i++)
        {
            ParticleSystem.Particle particle = buffer[i];
            particle.remainingLifetime -= delta;
            Vector3 next = Vector3.MoveTowards(particle.position, target, step);
            if (particle.remainingLifetime <= 0f || (next - target).sqrMagnitude <= arrive)
            {
                Queue<int> worths = flightWorth[index];
                arrived += worths != null && worths.Count > 0 ? worths.Dequeue() : 1;
                continue;
            }

            particle.position = next;
            particle.velocity = Vector3.zero;
            buffer[write++] = particle;
        }

        flyers[index].SetParticles(buffer, write);
        return arrived;
    }

    void ClearFlyers()
    {
        if (flyers == null)
        {
            return;
        }

        for (int i = 0; i < flyers.Length; i++)
        {
            if (flyers[i] != null)
            {
                flyers[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }

            if (flightWorth[i] != null)
            {
                flightWorth[i].Clear();
            }

            pendingPay[i] = 0;
        }
    }

    void SyncFlask(int index, int count)
    {
        if (index < 0 || index >= desiredFlask.Length)
        {
            return;
        }

        int limit = maxPoints;
        if (limit > flaskBuffer.Length)
        {
            limit = flaskBuffer.Length;
        }

        desiredFlask[index] = Mathf.Clamp(count, 0, limit);
    }

    void PumpFlasks()
    {
        if (pointsUI == null)
        {
            return;
        }

        int count = pointsUI.Length < desiredFlask.Length ? pointsUI.Length : desiredFlask.Length;
        for (int i = 0; i < count; i++)
        {
            ParticleSystem flask = pointsUI[i];
            if (flask == null)
            {
                continue;
            }

            int goal = desiredFlask[i];
            int alive = flask.particleCount;
            if (alive == goal && (goal > 0 || !flask.isPlaying))
            {
                continue;
            }

            if (goal <= 0)
            {
                if (alive > 0 || flask.isPlaying)
                {
                    flask.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                }

                continue;
            }

            if (!flask.isPlaying)
            {
                flask.Play();
            }

            if (alive > goal)
            {
                int kept = flask.GetParticles(flaskBuffer);
                flask.SetParticles(flaskBuffer, goal < kept ? goal : kept);
            }
            else
            {
                int add = goal - alive;
                if (add > FlaskStepPerFrame)
                {
                    add = FlaskStepPerFrame;
                }

                flask.Emit(add);
            }
        }
    }

    ParticleSystem CreateFlyer(int index)
    {
        Transform parent = ShopRoot(pointsUI[index].transform);
        GameObject flyerObject = Instantiate(moveEffect.gameObject, parent);
        flyerObject.SetActive(false);
        flyerObject.name = "CurrencyFlight";
        flyerObject.transform.SetAsLastSibling();

        RectTransform rect = flyerObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;
        rect.localRotation = Quaternion.identity;

        ParticleSystem flyer = flyerObject.GetComponent<ParticleSystem>();
        var main = flyer.main;
        main.playOnAwake = false;
        main.loop = false;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.simulationSpeed = 0f;
        main.startSpeed = 0f;
        main.startLifetime = 30f;
        main.maxParticles = 1000;
        main.startColor = pointsUI[index].main.startColor;

        var emission = flyer.emission;
        emission.enabled = false;
        var shape = flyer.shape;
        shape.enabled = false;
        var velocity = flyer.velocityOverLifetime;
        velocity.enabled = false;
        var noise = flyer.noise;
        noise.enabled = false;
        var force = flyer.forceOverLifetime;
        force.enabled = false;

        AudioSource audio = flyerObject.GetComponent<AudioSource>();
        if (audio != null)
        {
            audio.playOnAwake = false;
            audio.enabled = false;
        }

        flyerObject.SetActive(true);
        flyer.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        return flyer;
    }

    static Transform ShopRoot(Transform flask)
    {
        Canvas canvas = flask.GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            return flask.parent != null ? flask.parent : flask;
        }

        Transform node = flask;
        while (node.parent != null && node.parent != canvas.transform)
        {
            node = node.parent;
        }

        return node;
    }

    int GetPoints(int index)
    {
        switch (index)
        {
            case 0: return earthPoints;
            case 1: return waterPoints;
            case 2: return firePoints;
            case 3: return airPoints;
            default: return darkPoints;
        }
    }

    void SetPoints(int index, int value)
    {
        value = Mathf.Clamp(value, 0, maxPoints);
        switch (index)
        {
            case 0: earthPoints = value; break;
            case 1: waterPoints = value; break;
            case 2: firePoints = value; break;
            case 3: airPoints = value; break;
            default: darkPoints = value; break;
        }
    }

    static int ElementIndex(Elements element)
    {
        switch (element)
        {
            case Elements.Earth: return 0;
            case Elements.Water: return 1;
            case Elements.Fire: return 2;
            case Elements.Air: return 3;
            default: return 4;
        }
    }
}
