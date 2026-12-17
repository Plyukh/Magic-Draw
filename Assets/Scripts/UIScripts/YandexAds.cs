using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class YandexAds : MonoBehaviour
{
    static YandexAds instance;
    static readonly Dictionary<int, Action> fullscreenCallbacks = new Dictionary<int, Action>();
    static readonly Dictionary<int, Action> rewardCallbacks = new Dictionary<int, Action>();
    static int nextId;

    int pauseDepth;
    bool pausedGameplay;
    bool gameReadySent;
    bool gameplayActive;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Boot()
    {
        GameObject host = new GameObject("YandexAds");
        DontDestroyOnLoad(host);
        host.AddComponent<YandexAds>();
    }

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        SceneManager.sceneLoaded += OnSceneLoaded;
        InitSdk();
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            instance = null;
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (gameReadySent || scene.name != "SampleScene")
        {
            return;
        }

        gameReadySent = true;
        SignalGameReady();
    }

    public static void ShowFullscreenThen(Action next)
    {
        if (instance == null || next == null)
        {
            if (next != null)
            {
                next();
            }
            return;
        }

        instance.ShowFullscreen(next);
    }

    public static void ShowRewarded(Action grantReward)
    {
        if (instance == null)
        {
            return;
        }

        instance.ShowReward(grantReward);
    }

    public static void SetSticky(bool show)
    {
        if (instance == null)
        {
            return;
        }

        instance.SetStickyVisible(show);
    }

    public static bool RunOver { get; private set; }
    public static bool RunArmed { get; private set; }

    public static void ArmRun()
    {
        RunArmed = true;
        RunOver = false;
    }

    public static void SetGameplay(bool active)
    {
        if (active)
        {
            RunOver = false;
        }

        if (instance == null || instance.gameplayActive == active)
        {
            return;
        }

        instance.gameplayActive = active;
        instance.SignalGameplay(active);
    }

    public static void MarkRunOver()
    {
        RunArmed = false;
        RunOver = true;
        SetGameplay(false);
    }

    void ShowFullscreen(Action next)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        int id = ++nextId;
        fullscreenCallbacks[id] = next;
        Yandex_ShowFullscreen(id.ToString());
#else
        next();
#endif
    }

    void ShowReward(Action grantReward)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        int id = ++nextId;
        rewardCallbacks[id] = grantReward;
        Yandex_ShowRewarded(id.ToString());
#else
        return;
#endif
    }

    void SetStickyVisible(bool show)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        Yandex_SetSticky(show ? 1 : 0);
#endif
    }

    public void OnFullscreenClosed(string idText)
    {
        int id;
        if (!int.TryParse(idText, out id))
        {
            return;
        }

        Action next;
        if (!fullscreenCallbacks.TryGetValue(id, out next))
        {
            return;
        }

        fullscreenCallbacks.Remove(id);
        if (next != null)
        {
            next();
        }
    }

    public void OnRewardedClosed(string payload)
    {
        string[] parts = payload.Split('|');
        int id;
        if (parts.Length != 2 || !int.TryParse(parts[0], out id))
        {
            return;
        }

        Action grant;
        if (!rewardCallbacks.TryGetValue(id, out grant))
        {
            return;
        }

        rewardCallbacks.Remove(id);
        if (parts[1] == "1" && grant != null)
        {
            grant();
        }
    }

    public void OnPlatformPause(string value)
    {
        bool pause = value == "1";
        if (pause)
        {
            pauseDepth++;
            if (pauseDepth > 1)
            {
                return;
            }

            AudioListener.pause = true;
            Pause gameplay = FindObjectOfType<Pause>();
            if (gameplay != null && (gameplay.location == null || !gameplay.location.Pause))
            {
                gameplay.PauseGame(true);
                pausedGameplay = true;
            }
            return;
        }

        if (pauseDepth == 0)
        {
            return;
        }

        pauseDepth--;
        if (pauseDepth > 0)
        {
            return;
        }

        AudioListener.pause = false;
        if (pausedGameplay)
        {
            pausedGameplay = false;
            Pause gameplay = FindObjectOfType<Pause>();
            if (gameplay != null)
            {
                gameplay.PauseGame(false);
            }
        }
    }

    void InitSdk()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        Yandex_Init();
#endif
    }

    void SignalGameReady()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        Yandex_GameReady();
#endif
    }

    void SignalGameplay(bool active)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        Yandex_Gameplay(active ? 1 : 0);
#endif
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    static extern void Yandex_Init();

    [DllImport("__Internal")]
    static extern void Yandex_GameReady();

    [DllImport("__Internal")]
    static extern void Yandex_ShowFullscreen(string id);

    [DllImport("__Internal")]
    static extern void Yandex_ShowRewarded(string id);

    [DllImport("__Internal")]
    static extern void Yandex_SetSticky(int show);

    [DllImport("__Internal")]
    static extern void Yandex_Gameplay(int active);
#endif
}
