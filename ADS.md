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
1. Create a **Rewarded** ad unit and a **Banner** ad unit for this app and paste
   their IDs into `AdsConfig.cs`. Until then, release builds show no rewarded
   ads or banner (only the interstitial).
2. Privacy & messaging: create a **GDPR message** (and US states message) for
   this app so the consent form can show.
3. Put `app-ads.txt` (in this repo) at the root of the developer website that
   is listed on the Google Play store page.

## Build
Unity 6000.2.13f1, Android. Signing keystore is NOT in this repo (keep it and
its password private). Bump Version / Bundle Version Code before each upload.
