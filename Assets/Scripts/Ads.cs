using System;
using UnityEngine;
using GoogleMobileAds.Api;

public class Ads : MonoBehaviour
{
    //android
    private string interstitialAdID = "ca-app-pub-6028427207205871/7511661993";

    private InterstitialAd interstitial;
    private bool isAdReady = false;

    void Start()
    {
        MobileAds.Initialize(initStatus =>
        {
            Debug.Log("AdMob Initialized");
            RequestInterstitialAd();
        });
    }

    private void RequestInterstitialAd()
    {
        Debug.Log("REQUESTING AD");

        isAdReady = false;

        AdRequest request = new AdRequest();

        InterstitialAd.Load(interstitialAdID, request,
            (InterstitialAd ad, LoadAdError error) =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogError("LOAD FAILED: " + error);
                    isAdReady = false;
                    return;
                }

                Debug.Log("LOAD SUCCESS");

                interstitial = ad;
                isAdReady = true;

                // Events
                interstitial.OnAdFullScreenContentClosed += HandleInterstitialAdClosed;
                interstitial.OnAdFullScreenContentFailed += HandleInterstitialFailed;
            });
    }

    public void ShowInterstitialAd()
    {
        Debug.Log("isAdReady = " + isAdReady);
        Debug.Log("interstitial null = " + (interstitial == null));
        
        if (!isAdReady || interstitial == null)
        {
            Debug.Log("Ad NOT ready ? requesting new one");
            RequestInterstitialAd();
            return;
        }

        Debug.Log("SHOWING INTERSTITIAL AD");

        interstitial.Show();

        // Immediately mark as not ready (new SDK best practice)
        isAdReady = false;
    }

    private void HandleInterstitialAdClosed()
    {
        Debug.Log("Interstitial Closed");

        if (interstitial != null)
        {
            interstitial.OnAdFullScreenContentClosed -= HandleInterstitialAdClosed;
            interstitial.OnAdFullScreenContentFailed -= HandleInterstitialFailed;
            interstitial.Destroy();
            interstitial = null;
        }

        RequestInterstitialAd();
    }

    private void HandleInterstitialFailed(AdError error)
    {
        Debug.LogError("Interstitial failed to show: " + error);

        if (interstitial != null)
        {
            interstitial.Destroy();
            interstitial = null;
        }

        isAdReady = false;
        RequestInterstitialAd();
    }
}