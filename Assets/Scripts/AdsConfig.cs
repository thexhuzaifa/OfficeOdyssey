/// <summary>
/// AdMob settings for this game. App ID is set in
/// Assets > Google Mobile Ads > Settings (already filled in).
/// Development builds always use Google's test ads.
/// </summary>
public static class AdsConfig
{
    // Real interstitial unit (already existed in the client's AdMob account).
    public const string AndroidInterstitialId = "ca-app-pub-6028427207205871/7511661993";

    // TODO: create a Rewarded ad unit for this app in AdMob and paste its ID here.
    // While empty, release builds show no rewarded ads (the Continue button stays hidden).
    public const string AndroidRewardedId = "";

    // TODO: create a Banner ad unit for this app in AdMob and paste its ID here.
    // While empty, release builds show no banner.
    public const string AndroidBannerId = "";

    // Build Settings scene indexes where a banner is allowed (menus only, never gameplay).
    public static readonly int[] BannerSceneIndexes = { 0, 8 };

    // Interstitial on every Nth game over, never more often than every N seconds.
    public const int InterstitialEveryNGameOvers = 2;
    public const float MinSecondsBetweenInterstitials = 45f;

    // Set true only to test test ads in a release build. Keep false for the store.
    public const bool ForceTestAds = false;
}
