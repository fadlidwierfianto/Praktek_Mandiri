using System.Collections;
using UnityEngine;
using GoogleMobileAds;
using GoogleMobileAds.Api;

public class InterstitialAdsControllerV1 : MonoBehaviour
{
    public static InterstitialAdsControllerV1 Instance;
    public System.Action OnAdClosed;

    private InterstitialAd interstitialAd;
    private bool isAdLoaded = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    void Start()
    {
        Debug.Log("Initializing Mobile Ads...");
        MobileAds.Initialize(
            (InitializationStatus initStatus) =>
            {
                Debug.Log("Mobile Ads initialized, loading ad...");
                LoadAd();
            }
        );
    }

    public void LoadAd()
    {
        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }

        isAdLoaded = false;

#if UNITY_ANDROID
        string adUnitId = "ca-app-pub-3072982030167484/1016593763";
#elif UNITY_IPHONE
        string adUnitId = "ca-app-pub-3940256099942544/4411468910";
#else
        string adUnitId = "unused";
#endif

        Debug.Log($"Loading ad with ID: {adUnitId}");

        var adRequest = new AdRequest();
        InterstitialAd.Load(
            adUnitId,
            adRequest,
            (InterstitialAd ad, LoadAdError error) =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogError($"Interstitial ad failed to load: {error}");
                    isAdLoaded = false;
                    return;
                }

                Debug.Log("Interstitial ad loaded successfully!");
                interstitialAd = ad;
                isAdLoaded = true;
                ListenToAdEvents();
            }
        );
    }

    public bool TryShowAd()
    {
        Debug.Log(
            $"TryShowAd called. isAdLoaded: {isAdLoaded}, interstitialAd != null: {interstitialAd != null}"
        );

        if (interstitialAd != null && interstitialAd.CanShowAd() && isAdLoaded)
        {
            Debug.Log("Showing interstitial ad...");
            interstitialAd.Show();
            return true;
        }
        else
        {
            Debug.LogWarning("Cannot show ad - either not loaded or not ready");
            return false;
        }
    }

    private void ListenToAdEvents()
    {
        if (interstitialAd == null)
            return;

        interstitialAd.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log("Ad paid");
        };

        interstitialAd.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Ad impression recorded");
        };

        interstitialAd.OnAdClicked += () =>
        {
            Debug.Log("Ad clicked");
        };

        interstitialAd.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Ad opened");
        };

        interstitialAd.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Ad closed");
            isAdLoaded = false;
            OnAdClosed?.Invoke();
            LoadAd();
        };

        interstitialAd.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError($"Ad failed to show: {error}");
            isAdLoaded = false;
            OnAdClosed?.Invoke();
            LoadAd();
        };
    }

    public void DestroyAd()
    {
        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
            isAdLoaded = false;
        }
    }
}
