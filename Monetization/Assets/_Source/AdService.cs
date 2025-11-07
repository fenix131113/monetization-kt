using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Advertisements;
using UnityEngine.UI;

public class AdService : MonoBehaviour, IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
{
    [SerializeField] private Button loadBannerButton;
    [SerializeField] private Button showRewardedButton;
    [SerializeField] private Button hideBannerButton;
    [SerializeField] private bool adTestMode;
    [SerializeField] private TMP_Text errorText;

#if UNITY_IOS
     private const string GAME_ID = "5971364";
    private const string INTERSTITIAL_ID = "Interstitial_iOS";
     private const string REWARDED_ID = "Rewarded_iOS";
     private const string BANNER_ID = "Banner_iOS";
#elif UNITY_ANDROID || UNITY_EDITOR
    private const string GAME_ID = "5971365";
    private const string INTERSTITIAL_ID = "Interstitial_Android";
    private const string REWARDED_ID = "Rewarded_Android";
    private const string BANNER_ID = "Banner_Android";
#endif

    private void Awake()
    {
        Advertisement.Initialize(GAME_ID, adTestMode, this);
        loadBannerButton.onClick.AddListener(ShowBanner);
        hideBannerButton.onClick.AddListener(HideBanner);
        showRewardedButton.onClick.AddListener(LoadRewarded);
    }


    public static void Run0NUiThread(Action a)
    {
        try
        {
            using var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = unityPlayer.GetStatic<AndroidJavaObject>(fieldName: "currentActivity");
            activity.Call(methodName: "runOnUiThread", new AndroidJavaRunnable(() => a()));
        }
        catch (Exception ex)
        {
            Debug.LogError(" [ADS] run0NUiThread fail: " + ex);
        }
    }

    #region Initialization

    public void OnInitializationComplete()
    {
        Debug.Log("Initialize advertisement completed");
        loadBannerButton.interactable = true;
        hideBannerButton.interactable = true;
        showRewardedButton.interactable = true;
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.LogError($"{error.ToString()} error while initializing Ads: {message}");
    }

    #endregion

    #region LoadAds

    public void OnUnityAdsAdLoaded(string placementId)
    {
        Debug.Log("Load complete!");
        Run0NUiThread(ShowRewarded);
    }

    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        Debug.Log("Load Failed!");
        errorText.text += "\n" + message;
    }

    #endregion

    #region ShowAds

    public void OnUnityAdsShowStart(string placementId)
    {
        errorText.text = "OnUnityAdsShowStart";
    }

    public void OnUnityAdsShowClick(string placementId)
    {
        errorText.text = "OnUnityAdsShowClick";
    }

    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        if (showCompletionState == UnityAdsShowCompletionState.COMPLETED)
        {
            GetReward();
        }
    }

    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        Debug.Log($"Load Show Failed! Error: {error.ToString()} | Message: {message}");
    }

    #endregion

    #region BannerAds

    [ContextMenu("Load Rewarded")]
    public void LoadRewarded()
    {
        Advertisement.Load(REWARDED_ID, this);
    }

    [ContextMenu("Show Rewarded")]
    public void ShowRewarded()
    {
        Advertisement.Show(REWARDED_ID, this);
    }

    [ContextMenu("Show Banner")]
    public void ShowBanner()
    {
        Advertisement.Banner.SetPosition(BannerPosition.BOTTOM_CENTER);

        var loadOptions = new BannerLoadOptions
        {
            loadCallback = ShowBannerAfterLoad,
            errorCallback = OnBannerLoadError
        };

        Run0NUiThread(() => Advertisement.Banner.Load(BANNER_ID, loadOptions));
    }

    public void ShowBannerAfterLoad()
    {
        StartCoroutine(ShowBannerAfterLoadRoutine());
    }

    private IEnumerator ShowBannerAfterLoadRoutine()
    {
        yield return new WaitForSeconds(0.5f);
        var bannerOptions = new BannerOptions();
        Run0NUiThread(() => { Advertisement.Banner.Show(BANNER_ID, bannerOptions); });
    }

    public void OnBannerLoadError(string message)
    {
        Debug.LogError($"Error while loading Banner: {message}");
    }

    [ContextMenu("Hide Banner")]
    public void HideBanner()
    {
        Run0NUiThread(() => Advertisement.Banner.Hide());
    }

    #endregion

    private void GetReward()
    {
        Debug.Log("Get Reward");
    }
}