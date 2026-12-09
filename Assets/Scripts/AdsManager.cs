using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

/// <summary>
/// Менеджер рекламы AdMob (Часть A).
/// Использует ТОЛЬКО официальные тестовые ID Google (ca-app-pub-3940256099942544/...).
/// Вызывается из ConsentManager после проверки согласия UMP.
/// </summary>
public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }

#if UNITY_ANDROID
    // Официальные ТЕСТОВЫЕ ID Google для Android (безопасны для кликов)
    private const string BannerId     = "ca-app-pub-3940256099942544/6300978111";
    private const string InterId      = "ca-app-pub-3940256099942544/1033173712";
    private const string RewardedId   = "ca-app-pub-3940256099942544/5224354917";
#else
    // Официальные ТЕСТОВЫЕ ID Google для iOS
    private const string BannerId     = "ca-app-pub-3940256099942544/2934735716";
    private const string InterId      = "ca-app-pub-3940256099942544/4411468910";
    private const string RewardedId   = "ca-app-pub-3940256099942544/1712485313";
#endif

    [Header("Настройки")]
    [Tooltip("Минимальный интервал между полноэкранной рекламой в секундах (по правилам >= 180 сек)")]
    [SerializeField] private float interstitialCooldownSeconds = 180f;

    [Tooltip("Ссылка на вашу Privacy Policy (GitHub Pages)")]
    [SerializeField] private string privacyPolicyUrl = "https://yourusername.github.io/your-game/privacy-policy.html";

    private BannerView bannerView;
    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;

    private bool isInitialized = false;
    private float lastFullScreenAdTime = -999f;

    /// <summary>
    /// Показывайте кнопку "+1 жизнь (реклама)" только когда это свойство true.
    /// </summary>
    public bool RewardReady => rewardedAd != null && rewardedAd.CanShowAd();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Инициализация SDK. Вызывается ОДИН раз из ConsentManager после получения согласия.
    /// </summary>
    public void Init()
    {
        if (isInitialized) return;
        isInitialized = true;

        MobileAds.Initialize((InitializationStatus status) =>
        {
            Debug.Log("[AdsManager] AdMob initialized.");
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                LoadInterstitial();
                LoadRewarded();
            });
        });
    }

    // ==================== BANNER (ТОЛЬКО В МЕНЮ И НА ЭКРАНЕ РЕЗУЛЬТАТОВ) ====================

    public void ShowBanner()
    {
        if (!isInitialized) return;

        DestroyBanner();
        bannerView = new BannerView(BannerId, AdSize.Banner, AdPosition.Top);
        bannerView.LoadAd(new AdRequest());
        Debug.Log("[AdsManager] Banner requested (Menu/Results only).");
    }

    /// <summary>
    /// Обязательно вызывайте при старте уровня, чтобы баннер не перекрывал HUD и джойстик!
    /// </summary>
    public void DestroyBanner()
    {
        if (bannerView != null)
        {
            bannerView.Destroy();
            bannerView = null;
        }
    }

    // ==================== INTERSTITIAL (ТОЛЬКО МЕЖДУ УРОВНЯМИ, >= 3 МИН) ====================

    private void LoadInterstitial()
    {
        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }

        InterstitialAd.Load(InterId, new AdRequest(), (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogWarning("[AdsManager] Interstitial failed to load: " + error);
                return;
            }

            interstitialAd = ad;
            interstitialAd.OnAdFullScreenContentClosed += () =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(LoadInterstitial);
            };
        });
    }

    /// <summary>
    /// Вызывайте после закрытия экрана результатов уровня (никогда внутри уровня!).
    /// </summary>
    public void OnResultsClosed()
    {
        float elapsed = Time.realtimeSinceStartup - lastFullScreenAdTime;
        bool cooledDown = elapsed >= interstitialCooldownSeconds;

        if (cooledDown && interstitialAd != null && interstitialAd.CanShowAd())
        {
            lastFullScreenAdTime = Time.realtimeSinceStartup;
            interstitialAd.Show();
            Debug.Log("[AdsManager] Interstitial shown.");
        }
        else
        {
            Debug.Log($"[AdsManager] Interstitial skipped. Cooldown elapsed: {elapsed:F1}s / {interstitialCooldownSeconds}s");
        }
    }

    // ==================== REWARDED (НАГРАДА ТОЛЬКО ПОСЛЕ ПОЛНОГО ПРОСМОТРА) ====================

    private void LoadRewarded()
    {
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        RewardedAd.Load(RewardedId, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogWarning("[AdsManager] Rewarded failed to load: " + error);
                return;
            }

            rewardedAd = ad;
            rewardedAd.OnAdFullScreenContentClosed += () =>
            {
                // Здесь награду НЕ выдаем! Только предзагружаем следующую рекламу.
                MobileAdsEventExecutor.ExecuteInUpdate(LoadRewarded);
            };
        });
    }

    /// <summary>
    /// Вызывается, когда игрок сам нажал кнопку "+1 жизнь (реклама)".
    /// </summary>
    public void ShowRewarded(Action giveReward)
    {
        if (!RewardReady)
        {
            Debug.LogWarning("[AdsManager] Rewarded ad is not ready yet.");
            return;
        }

        lastFullScreenAdTime = Time.realtimeSinceStartup;

        rewardedAd.Show((Reward reward) =>
        {
            // ЕДИНСТВЕННОЕ место, где выдается награда: игрок досмотрел ролик до конца.
            // ExecuteInUpdate гарантирует выполнение в главном потоке Unity.
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                Debug.Log($"[AdsManager] Reward earned: {reward.Type} x{reward.Amount}");
                giveReward?.Invoke();
            });
        });
    }

    // ==================== PRIVACY POLICY ====================

    public void OpenPrivacyPolicy()
    {
        if (!string.IsNullOrEmpty(privacyPolicyUrl))
        {
            Application.OpenURL(privacyPolicyUrl);
        }
    }

    private void OnDestroy()
    {
        DestroyBanner();
    }
}
