using UnityEngine;

/// <summary>
/// Kept only so the existing "Ads" objects in the scenes stay valid.
/// All ad logic now lives in AdsManager, which creates itself at startup
/// and works in every scene.
/// </summary>
public class Ads : MonoBehaviour
{
    public void ShowInterstitialAd()
    {
        AdsManager.OnGameOver();
    }
}
