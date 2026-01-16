using System;
using System.Collections;
using GoogleMobileAds.Api;
using UnityEngine;
using UnityEngine.Advertisements;

public class admanager : MonoBehaviour, IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
{
	public static admanager instance;

	public bool removeAllAds;

	public bool AdmobPriorityInter;

	public bool UnityPriorityInter;

	public bool AdmobPriorityRewarded;

	public bool UnityPriorityRewarded;

	public string AppID;

	public string bannerAdId1;

	public string bannerAdId2;

	public string bannerAdId3;

	public string bannerAdId4;

	public string bannerAdId5;

	public string InterstitialAdID;

	public string rewarded_Ad_ID;

	public string UnityAdId;

	public string androidInterstialAdID;

	public string androidRewardedAdID;

	public string iOSInterstialAdID;

	public string iOSRewardedAdID;

	private string adIdInter;

	private string adIdReward;

	public bool untiyTestMode;

	private bool unityRewarded;

	private bool UnityRewardedReady;

	private bool UnityInterReady;

	public BannerBoxPos boxbannerpos;

	private BannerView bannerAdBottomLeft;

	private BannerView bannerAdBottomRight;

	private BannerView bannerAdTopLeft;

	private BannerView bannerAdTopCentre;

	private BannerView bannerAdBottomCentre;

	private BannerView bannerAdTopRight;

	private BannerView BannerAdBox;

	private InterstitialAd interstitial;

	private RewardedAd rewardedAd;

	private const string removeAds = "NOADS";

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Initialization()
	{
	}

	private void ShowUnityBannerAd()
	{
	}

	public void ShowGenericVideoAd()
	{
	}

	public void ShowRewardedVideAdGeneric(int i)
	{
	}

	public void ShowBoxBanner(int i)
	{
	}

	private bool CanShowAds()
	{
		return false;
	}

	public void RemoveAds(bool remove)
	{
	}

	private void RequestRewardVideo()
	{
	}

	private void ShowUnityRewardedVideo()
	{
	}

	private void ShowAdmobRewarded()
	{
	}

	public IEnumerator ShowBannerWhenInitialized()
	{
		return null;
	}

	public void reqBannerAdBottomLeft()
	{
	}

	public void hideBannerBottomLeft()
	{
	}

	public void reqBannerAdBottomRight()
	{
	}

	public void hideBannerBottomRight()
	{
	}

	public void reqBannerAdBottomCentre()
	{
	}

	public void hideBannerBottomCentre()
	{
	}

	public void reqBannerAdTopCentre()
	{
	}

	public void hideBannerTopCentre()
	{
	}

	public void reqBannerAdTopLeft()
	{
	}

	public void hideBannerTopLeft()
	{
	}

	public void reqBannerAdTopRight()
	{
	}

	public void hideBannerTopRight()
	{
	}

	public void ReqBannerAdBox()
	{
	}

	public void HideBannerAdBox()
	{
	}

	private void RequestInterstital()
	{
	}

	private void ShowUnityInterstitial()
	{
	}

	private void ShowAdmobInterstitialAd()
	{
	}

	public void HandleOnAdLoaded(object sender, EventArgs args)
	{
	}

	public void HandleOnAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
	{
	}

	public void HandleOnAdOpened(object sender, EventArgs args)
	{
	}

	public void HandleOnAdClosed(object sender, EventArgs args)
	{
	}

	public void HandleRewardedAdLoaded(object sender, EventArgs args)
	{
	}

	public void HandleRewardedAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
	{
	}

	public void HandleRewardedAdOpening(object sender, EventArgs args)
	{
	}

	public void HandleRewardedAdFailedToShow(object sender, AdErrorEventArgs args)
	{
	}

	public void HandleRewardedAdClosed(object sender, EventArgs args)
	{
	}

	public void HandleUserEarnedReward(object sender, Reward args)
	{
	}

	public void OnInitializationComplete()
	{
	}

	public void OnInitializationFailed(UnityAdsInitializationError error, string message)
	{
	}

	public void OnUnityAdsAdLoaded(string placementId)
	{
	}

	public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
	{
	}

	public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
	{
	}

	public void OnUnityAdsShowStart(string placementId)
	{
	}

	public void OnUnityAdsShowClick(string placementId)
	{
	}

	public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
	{
	}

	public void OnRewardedFinished()
	{
	}
}
