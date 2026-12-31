/// <summary>
/// AdMob settings for this game. App ID is set in
/// Assets > Google Mobile Ads > Settings (already filled in).
/// Development builds always use Google's test ads.
/// </summary>
public static class AdsConfig
{
    // App ID (Assets > Google Mobile Ads > Settings) is ~7008321466, the AdMob app
    // "Maude Natasha: Office Odyssey". Before Dec 31 2026 this project used
    // ~7527973865 while the Natasha project used ~7008321466 (mixed up).

    // Interstitial unit that was already in the code. TODO: confirm in AdMob that it
    // belongs to the ~7008321466 app; if not, create one there and paste it here.
    public const string AndroidInterstitialId = "ca-app-pub-6028427207205871/7511661993";

    // Rewarded unit (created Dec 31 2026 under app ~7008321466).
    public const string AndroidRewardedId = "ca-app-pub-6028427207205871/1706627317";

    // Banner unit (created Dec 31 2026 under app ~7008321466).
    public const string AndroidBannerId = "ca-app-pub-6028427207205871/8080463973";

    // Build Settings scene indexes where a banner is allowed (menus only, never gameplay).
    public static readonly int[] BannerSceneIndexes = { 0, 8 };

    // Interstitial on every Nth game over, never more often than every N seconds.
    public const int InterstitialEveryNGameOvers = 2;
    public const float MinSecondsBetweenInterstitials = 45f;

    // Set true only to test test ads in a release build. Keep false for the store.
    public const bool ForceTestAds = false;
}
