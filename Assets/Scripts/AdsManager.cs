using System;
using System.Collections.Generic;
using UnityEngine;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using UnityEngine.SceneManagement;

/// <summary>
/// One AdMob manager for the whole game.
///
/// - Created automatically before the first scene loads and kept alive across
///   scene loads (DontDestroyOnLoad), so ads work in every scene and a loaded
///   ad is not thrown away when a level restarts.
/// - Asks for consent with Google UMP (GDPR / US states) before ads start.
/// - Keeps one interstitial and one rewarded ad preloaded, retries failed
///   loads with a growing delay, and logs every load/show error with its code.
/// - Development builds use Google's test ad units automatically.
///
/// Game code only calls the static helpers:
///   AdsManager.OnGameOver();          // on the game over / respawn screen
///   AdsManager.OnLevelComplete();     // on the level complete screen
///   AdsManager.ShowRewarded(onReward, onUnavailable);
///   AdsManager.IsRewardedReady
/// </summary>
public class AdsManager : MonoBehaviour
{
    const string Tag = "[AdsManager] ";

    // Google's official test ad units (safe to click, never earn money).
    const string TestInterstitialId = "ca-app-pub-3940256099942544/1033173712";
    const string TestRewardedId = "ca-app-pub-3940256099942544/5224354917";
    const string TestBannerId = "ca-app-pub-3940256099942544/9214589741";

    public static AdsManager Instance { get; private set; }

    InterstitialAd interstitial;
    RewardedAd rewarded;
    BannerView banner;

    bool sdkStarted;
    bool interstitialLoading;
    bool rewardedLoading;
    int interstitialRetry;
    int rewardedRetry;
    int gameOversSinceLastAd;
    float lastFullScreenAdTime = -9999f;
    bool fullScreenAdShowing;

    // Consent (UMP) callbacks can arrive on an Android thread; Unity and ad calls
    // are queued here and run on Unity's main thread in Update().
    static readonly Queue<Action> mainThreadQueue = new Queue<Action>();

    static void RunOnMainThread(Action action)
    {
        lock (mainThreadQueue) mainThreadQueue.Enqueue(action);
    }

    void Update()
    {
        while (true)
        {
            Action next;
            lock (mainThreadQueue)
            {
                if (mainThreadQueue.Count == 0) return;
                next = mainThreadQueue.Dequeue();
            }
            try { next(); }
            catch (Exception e) { Debug.LogError(Tag + "Main thread action failed: " + e); }
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Bootstrap()
    {
        if (Instance != null) return;
        var go = new GameObject("AdsManager");
        DontDestroyOnLoad(go);
        Instance = go.AddComponent<AdsManager>();
    }

    static bool UseTestAds => AdsConfig.ForceTestAds || Debug.isDebugBuild;

    static string InterstitialId
    {
        get
        {
#if UNITY_ANDROID
            return UseTestAds ? TestInterstitialId : AdsConfig.AndroidInterstitialId;
#else
            return "unused";
#endif
        }
    }

    static string RewardedId
    {
        get
        {
#if UNITY_ANDROID
            if (UseTestAds) return TestRewardedId;
            // No real rewarded unit yet: no rewarded ads in release builds
            // (the "Continue" button stays hidden instead of showing test ads).
            return string.IsNullOrEmpty(AdsConfig.AndroidRewardedId) ? null : AdsConfig.AndroidRewardedId;
#else
            return null;
#endif
        }
    }

    static string BannerId
    {
        get
        {
#if UNITY_ANDROID
            if (UseTestAds) return TestBannerId;
            return string.IsNullOrEmpty(AdsConfig.AndroidBannerId) ? null : AdsConfig.AndroidBannerId;
#else
            return null;
#endif
        }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        // Every ad callback (loaded, closed, reward) comes back on Unity's main
        // thread, so game code and Unity APIs can be used safely inside them.
        Debug.Log(Tag + "AdsManager started" + (UseTestAds ? " (TEST ads)" : ""));
        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        try { RequestConsentThenStart(); }
        catch (Exception e)
        {
            Debug.LogError(Tag + "Consent step crashed, starting ads anyway: " + e.Message);
            StartSdk();
        }
    }

    // ---------------------------------------------------------------- consent

    void RequestConsentThenStart()
    {
        // If consent was already given in an earlier session, ads can start
        // right away while the consent info refreshes in the background.
        if (SafeCanRequestAds()) StartSdk();

        // Safety net: if the consent step never answers (seen on some devices),
        // start the ad SDK anyway after a few seconds instead of showing no ads.
        StartCoroutine(ConsentTimeout());

        Debug.Log(Tag + "Requesting consent info");
        var request = new ConsentRequestParameters();
        ConsentInformation.Update(request, (FormError updateError) => RunOnMainThread(() =>
        {
            if (updateError != null)
            {
                Debug.LogWarning(Tag + "Consent info update failed: " + updateError.Message);
                // No consent info (offline, or no message set up in AdMob):
                // still start the SDK so ads are not blocked for everyone.
                StartSdk();
                return;
            }

            Debug.Log(Tag + "Consent info updated, status " + ConsentInformation.ConsentStatus);
            ConsentForm.LoadAndShowConsentFormIfRequired((FormError formError) => RunOnMainThread(() =>
            {
                Debug.Log(Tag + "Consent form step finished");
                if (formError != null)
                    Debug.LogWarning(Tag + "Consent form error: " + formError.Message);

                if (SafeCanRequestAds()) StartSdk();
                else Debug.Log(Tag + "User has not allowed ads yet; ads stay off.");
            }));
        }));
    }

    const float ConsentTimeoutSeconds = 6f;

    System.Collections.IEnumerator ConsentTimeout()
    {
        yield return new WaitForSecondsRealtime(ConsentTimeoutSeconds);
        if (!sdkStarted)
        {
            Debug.LogWarning(Tag + "Consent step did not finish in " + ConsentTimeoutSeconds + " s, starting ads anyway");
            StartSdk();
        }
    }

    static bool SafeCanRequestAds()
    {
        try { return ConsentInformation.CanRequestAds(); }
        catch (Exception e)
        {
            Debug.LogWarning(Tag + "CanRequestAds failed: " + e.Message);
            return false;
        }
    }

    /// <summary>True when the privacy settings button must be shown (EEA / UK users).</summary>
    public static bool PrivacyOptionsRequired
    {
        get
        {
            try
            {
                return ConsentInformation.PrivacyOptionsRequirementStatus ==
                       PrivacyOptionsRequirementStatus.Required;
            }
            catch { return false; }
        }
    }

    /// <summary>Hook this to a "Privacy settings" button on the home screen.</summary>
    public static void ShowPrivacyOptions()
    {
        ConsentForm.ShowPrivacyOptionsForm((FormError error) =>
        {
            if (error != null) Debug.LogWarning(Tag + "Privacy options error: " + error.Message);
        });
    }

    // -------------------------------------------------------------- SDK start

    void StartSdk()
    {
        if (sdkStarted) return;
        sdkStarted = true;

        Debug.Log(Tag + "Initializing Google Mobile Ads" + (UseTestAds ? " (TEST ads)" : ""));
        MobileAds.Initialize(status => RunOnMainThread(() =>
        {
            Debug.Log(Tag + "Google Mobile Ads initialized, loading ads");
            LoadInterstitial();
            LoadRewarded();
            UpdateBannerForScene(SceneManager.GetActiveScene());
        }));
    }

    // ----------------------------------------------------------------- banner
    // Banners only on menu scenes (AdsConfig.BannerSceneIndexes), at the top,
    // away from the play buttons, never during gameplay.

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Single) UpdateBannerForScene(scene);
    }

    void UpdateBannerForScene(Scene scene)
    {
        if (!sdkStarted) return;
        bool wanted = Array.IndexOf(AdsConfig.BannerSceneIndexes, scene.buildIndex) >= 0;
        string id = BannerId;

        if (!wanted || string.IsNullOrEmpty(id))
        {
            banner?.Hide();
            return;
        }

        if (banner == null)
        {
            AdSize size = AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth);
            banner = new BannerView(id, size, AdPosition.Top);
            banner.OnBannerAdLoaded += () => Debug.Log(Tag + "Banner loaded");
            banner.OnBannerAdLoadFailed += (LoadAdError error) => LogLoadError("Banner", error);
            Debug.Log(Tag + "Loading banner " + id);
            banner.LoadAd(new AdRequest());
        }
        banner.Show();
    }

    // ---------------------------------------------------------- interstitial

    void LoadInterstitial()
    {
        if (!sdkStarted)
        {
            Debug.Log(Tag + "Ad SDK not started yet, interstitial will load after it starts");
            return;
        }
        if (interstitialLoading) return;
        if (interstitial != null && interstitial.CanShowAd()) return;

        interstitialLoading = true;
        string id = InterstitialId;
        Debug.Log(Tag + "Loading interstitial " + id);

        InterstitialAd.Load(id, new AdRequest(), (InterstitialAd ad, LoadAdError error) =>
        {
            interstitialLoading = false;

            if (error != null || ad == null)
            {
                LogLoadError("Interstitial", error);
                RetryLater(ref interstitialRetry, LoadInterstitial);
                return;
            }

            Debug.Log(Tag + "Interstitial loaded");
            interstitialRetry = 0;
            interstitial?.Destroy();
            interstitial = ad;

            ad.OnAdFullScreenContentOpened += () =>
            {
                fullScreenAdShowing = true;
            };
            ad.OnAdFullScreenContentClosed += () =>
            {
                Debug.Log(Tag + "Interstitial closed");
                fullScreenAdShowing = false;
                lastFullScreenAdTime = Time.realtimeSinceStartup;
                ad.Destroy();
                if (interstitial == ad) interstitial = null;
                LoadInterstitial();
            };
            ad.OnAdFullScreenContentFailed += (AdError showError) =>
            {
                Debug.LogError(Tag + "Interstitial failed to show: " +
                               (showError != null ? showError.GetCode() + " " + showError.GetMessage() : "unknown"));
                fullScreenAdShowing = false;
                ad.Destroy();
                if (interstitial == ad) interstitial = null;
                LoadInterstitial();
            };
        });
    }

    bool CooldownPassed =>
        Time.realtimeSinceStartup - lastFullScreenAdTime >= AdsConfig.MinSecondsBetweenInterstitials;

    bool TryShowInterstitial(string reason)
    {
        if (fullScreenAdShowing) return false;

        if (!CooldownPassed)
        {
            Debug.Log(Tag + "Interstitial skipped (" + reason + "): cooldown");
            return false;
        }

        if (interstitial == null || !interstitial.CanShowAd())
        {
            Debug.Log(Tag + "Interstitial not ready (" + reason + "), loading one");
            LoadInterstitial();
            return false;
        }

        Debug.Log(Tag + "Showing interstitial (" + reason + ")");
        fullScreenAdShowing = true;
        interstitial.Show();
        return true;
    }

    /// <summary>Call when the game over (or respawn) screen appears.</summary>
    public static void OnGameOver()
    {
        if (Instance == null) return;
        Instance.gameOversSinceLastAd++;

        if (Instance.gameOversSinceLastAd < AdsConfig.InterstitialEveryNGameOvers) return;

        // The counter only resets when an ad is really shown, so a slow load
        // does not cost a whole extra round of game overs.
        if (Instance.TryShowInterstitial("game over"))
            Instance.gameOversSinceLastAd = 0;
    }

    /// <summary>Call when a level complete screen appears.</summary>
    public static void OnLevelComplete()
    {
        if (Instance == null) return;
        if (Instance.TryShowInterstitial("level complete"))
            Instance.gameOversSinceLastAd = 0;
    }

    // --------------------------------------------------------------- rewarded

    void LoadRewarded()
    {
        if (!sdkStarted || rewardedLoading) return;
        if (rewarded != null && rewarded.CanShowAd()) return;

        string id = RewardedId;
        if (string.IsNullOrEmpty(id)) return;
        rewardedLoading = true;
        Debug.Log(Tag + "Loading rewarded " + id);

        RewardedAd.Load(id, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
        {
            rewardedLoading = false;

            if (error != null || ad == null)
            {
                LogLoadError("Rewarded", error);
                RetryLater(ref rewardedRetry, LoadRewarded);
                return;
            }

            Debug.Log(Tag + "Rewarded loaded");
            rewardedRetry = 0;
            rewarded?.Destroy();
            rewarded = ad;
        });
    }

    public static bool IsRewardedReady =>
        Instance != null && Instance.rewarded != null && Instance.rewarded.CanShowAd();

    /// <summary>
    /// Shows a rewarded ad. onReward runs only if the player watched it to the
    /// end. onUnavailable runs if no ad could be shown.
    /// </summary>
    public static void ShowRewarded(Action onReward, Action onUnavailable = null)
    {
        if (!IsRewardedReady || Instance.fullScreenAdShowing)
        {
            Debug.Log(Tag + "Rewarded not ready");
            if (Instance != null) Instance.LoadRewarded();
            onUnavailable?.Invoke();
            return;
        }

        var self = Instance;
        var ad = self.rewarded;
        bool earned = false;

        ad.OnAdFullScreenContentClosed += () =>
        {
            self.fullScreenAdShowing = false;
            // A rewarded ad also counts as a break, so no interstitial right after it.
            self.lastFullScreenAdTime = Time.realtimeSinceStartup;
            ad.Destroy();
            if (self.rewarded == ad) self.rewarded = null;
            self.LoadRewarded();
            if (earned) onReward?.Invoke();
        };
        ad.OnAdFullScreenContentFailed += (AdError showError) =>
        {
            Debug.LogError(Tag + "Rewarded failed to show: " +
                           (showError != null ? showError.GetCode() + " " + showError.GetMessage() : "unknown"));
            self.fullScreenAdShowing = false;
            ad.Destroy();
            if (self.rewarded == ad) self.rewarded = null;
            self.LoadRewarded();
            onUnavailable?.Invoke();
        };

        Debug.Log(Tag + "Showing rewarded");
        self.fullScreenAdShowing = true;
        ad.Show((Reward reward) => { earned = true; });
    }

    // ---------------------------------------------------------------- helpers

    static void LogLoadError(string format, LoadAdError error)
    {
        if (error == null)
        {
            Debug.LogError(Tag + format + " load failed: no ad returned");
            return;
        }
        // Common codes: 0 internal, 1 invalid request (bad ID), 2 network,
        // 3 no fill (no ad available right now / new app / limited serving).
        Debug.LogError(Tag + format + " load failed: code " + error.GetCode() + " - " + error.GetMessage() +
                       " | response: " + error.GetResponseInfo());
    }

    void RetryLater(ref int retryCount, Action load)
    {
        retryCount++;
        // 4s, 8s, 16s, 32s, then every 64s.
        float delay = Mathf.Pow(2, Mathf.Clamp(retryCount + 1, 2, 6));
        StartCoroutine(RetryRoutine(delay, load));
    }

    System.Collections.IEnumerator RetryRoutine(float delay, Action load)
    {
        // Realtime, because the games pause with Time.timeScale = 0.
        yield return new WaitForSecondsRealtime(delay);
        load();
    }
}
