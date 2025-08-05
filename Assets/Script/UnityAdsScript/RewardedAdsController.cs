using System.Collections;
using System.Collections.Generic;
using GoogleMobileAds.Api;
using UnityEngine;

public class RewardedAdsController : MonoBehaviour
{
    public static RewardedAdsController Instance;

    private RewardedAd rewardedAd;

#if UNITY_ANDROID
    private const string AD_UNIT_ID = "ca-app-pub-3072982030167484/5885777061";
#elif UNITY_IPHONE
    private const string AD_UNIT_ID = "ca-app-pub-3940256099942544/1712485313";
#else
    private const string AD_UNIT_ID = "unused";
#endif

    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    public void Start()
    {
        // Initialize the Google Mobile Ads SDK.
        MobileAds.Initialize(
            (InitializationStatus initStatus) =>
            {
                // This callback is called once the MobileAds SDK is initialized.
                LoadAd();
            }
        );
    }

    void LoadAd()
    {
        // Create our request used to load the ad.
        var adRequest = new AdRequest();

        // Send the request to load the ad.
        RewardedAd.Load(
            AD_UNIT_ID,
            adRequest,
            (RewardedAd ad, LoadAdError error) =>
            {
                if (error != null)
                {
                    Debug.LogError("Rewarded ad failed to load: " + error);
                    return;
                }

                Debug.Log("Rewarded ad loaded successfully");
                rewardedAd = ad;

                // Register event handlers
                RegisterEventHandlers(rewardedAd);
            }
        );
    }

    public void ShowAd()
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show(
                (Reward reward) =>
                {
                    Debug.Log($"User earned reward: {reward.Amount} {reward.Type}");
                    // Handle reward logic here
                    OnUserEarnedReward(reward);
                }
            );
        }
        else
        {
            Debug.Log("Rewarded ad is not ready yet.");
            // Optionally reload ad
            LoadAd();
        }
    }

    void RegisterEventHandlers(RewardedAd ad)
    {
        ad.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log($"Ad paid: {adValue.Value} {adValue.CurrencyCode}");
        };

        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Ad impression recorded");
        };

        ad.OnAdClicked += () =>
        {
            Debug.Log("Ad clicked");
        };

        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Ad full screen content opened");
            // Pause game if needed
        };

        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Ad full screen content closed");
            // Resume game and reload ad
            LoadAd();
        };

        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Ad failed to open full screen content: " + error);
            // Load a new ad
            LoadAd();
        };
    }

    void OnUserEarnedReward(Reward reward)
    {
        // Implement your reward logic here
        // For example: give coins, lives, power-ups, etc.
        int rewardAmount = (int)reward.Amount;
        PointController.Instance.AddScore(rewardAmount);
        Debug.Log("Implementing reward logic...");
    }

    void SetServerSideVerification()
    {
        if (rewardedAd != null)
        {
            var options = new ServerSideVerificationOptions
            {
                CustomData = "SAMPLE_CUSTOM_DATA_STRING"
            };
            rewardedAd.SetServerSideVerificationOptions(options);
        }
    }

    void OnDestroy()
    {
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
        }
    }
}
