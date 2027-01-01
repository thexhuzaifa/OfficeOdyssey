# Ads setup (AdMob)

All ad code is in `Assets/Scripts/AdsManager.cs`; IDs and limits in `Assets/Scripts/AdsConfig.cs`.

- AdsManager creates itself at startup and stays alive in every scene, so a
  loaded ad is no longer thrown away when a level restarts.
- Consent (GDPR / US states) is asked with Google UMP before ads start.
- Interstitial: every 2nd game over, at least 45 s apart (AdsConfig).
- Failed loads retry automatically; every load/show error is logged with
  `[AdsManager]` and its error code (`adb logcat -s Unity`).
- Development Build = Google test ads automatically. Release = real IDs.

## Still to do in AdMob
1. Done: app ID fixed to ~7008321466 (it was ~7527973865), Rewarded and Banner
   unit IDs are in `AdsConfig.cs` (Dec 31 2026). Jan 1 2027: interstitial
   switched to /7788059828 ("int1", the one under ~7008321466); the old
   /7511661993 is not under this app.
   Check AdMob > Apps > this app > App settings: an app-level frequency cap
   (for example 1 impression per user per day) stops every ad after the first.
2. Privacy & messaging: create a **GDPR message** (and US states message) for
   this app so the consent form can show.
3. Put `app-ads.txt` (in this repo) at the root of the developer website that
   is listed on the Google Play store page.

## Build
Unity 6000.2.13f1, Android. Signing keystore is NOT in this repo (keep it and
its password private). Bump Version / Bundle Version Code before each upload.
