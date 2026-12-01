# Assignment 14-15 - Test Report

Date: 2026-12-01. Branch: `feature/release-sprint` (from `feature/sound-pass`, commit f29df01).
Unity 6000.6.0f1, Google Mobile Ads 11.7.0 (with UMP), External Dependency Manager 2.1.1.

**Where the tests ran:** sections 1-3 ran on my Windows PC: Unity Editor in batch mode and the Android build pipeline.
**Nothing here is a result from a real phone.** Phone tests (2 phones, ads on a device, FPS, Profiler) are in
`A14_15_Android_Test_Checklist.md` and are **not done yet**.

## 1. Automated Editor test (`Tools/Probes/A14/ReleaseProbe.cs`)

Result: **109/109 checks passed** (0 errors). Ads use a fake ad network inside the test, so no ad was requested.

| Group | What it checks |
|---|---|
| Release settings | IL2CPP, ARM64 only, version 1.0.0 / code 2, min API ≥ 24 (26), target API ≥ 36, package name, 512 px icon |
| Ad safety | every ad unit is a Google test ID; the AdMob app ID is Google's test app ID; no other `ca-app-pub-` ID in any script |
| Keystore | `.gitignore` blocks `*.keystore` / `*.jks`; no keystore file inside the project |
| Assignments 10-13 still there | 3 scenes in the build, URP pipeline, audio mixer + groups + snapshots, 3 levels, 5 particle prefabs |
| Font + texts | the font has all 18 Kazakh letters (upper + lower); 59 keys, no empty text, the same `{0}` `{1}` in kk/ru/en; every character of every text is in the font; every fixed text in the 3 scenes has a key |
| Old saves | an Assignment 13 `save.json` without `language` loads as Loaded and keeps progress and settings; an unknown code (`de`) is repaired; phone language kk / ru / other → kk / ru / en |
| Banner | shown on the main menu; hidden while Settings or Level Select is open; back after closing; destroyed when a level starts; shown again in the menu |
| Languages | kk / ru / en buttons switch Settings at once and save the choice in `save.json`; main menu, level select, settings, HUD, pause, game over and victory texts **fit their boxes** in all 3 languages and have glyphs |
| Pooling | 8 bolts prewarmed; 60 shots at 10 per second used only 8 bolt objects; wall hit effects reused (2 objects); after the shots every bolt is back in the pool; pool size ≤ 64 |
| Rewarded | "+1 LIFE (AD)" offered on Game Over when an ad is ready; **closing early gives no life**; full view revives with 1 heart and a short invulnerability; only one extra life per attempt; no button when no ad is loaded; no offer on Victory |
| Interstitial | none in the first 3 minutes; Retry after 60 s shows none; after 3+ minutes it shows at the Game Over screen and the scene waits for it; double taps are ignored; closing it continues; not shown while a level is running even after the cooldown; shown before the next level after a Victory; never shown in Playing state |

Not measured in the Editor: GC Alloc in bytes. `GC.GetAllocatedBytesForCurrentThread` returns 0 in Unity's Mono, and the
Profiler does not record frames in batch mode. The real before/after numbers must come from the Profiler on the phone
(checklist part 3, POOL ON/OFF button in Development builds).

## 2. Android build pipeline

All three Android builds finished on my PC with Unity in batch mode (IL2CPP, ARM64):

| Build | File | Size | Signed with |
|---|---|---|---|
| QA APK | `Builds/Release/DungeonKnight-1.0.0-vc2-qa.apk` | 36.9 MB | Android **debug** key (no keystore yet) |
| App Bundle (pipeline check) | `Builds/Verify/DungeonKnight-debug-signed-NOT-FOR-UPLOAD.aab` | 36.6 MB | Android **debug** key - not for upload |
| Profiler APK (Development + Autoconnect Profiler) | `Builds/Development/DungeonKnight-1.0.0-vc2-profiler.apk` | 47.3 MB | debug key |

Checked with the Android SDK tools:
- `aapt2 dump badging` (QA APK): package `com.daulet.dungeonknight`, versionCode 2, versionName 1.0.0, targetSdk 36, native code **arm64-v8a only**, label "Dungeon Knight".
- The manifest has `com.google.android.gms.ads.APPLICATION_ID = ca-app-pub-3940256099942544~3347511713` (Google's test app ID).
- Permissions added by the Google SDK: INTERNET, ACCESS_NETWORK_STATE, `com.google.android.gms.permission.AD_ID`, AdServices (AD_ID, attribution, topics). These match the Data safety answers (advertising ID).
- `bundletool validate`: the AAB is valid, one base module with arm64-v8a libraries; versionCode 2, targetSdk 36.
- `apksigner verify --print-certs`: signer "CN=Android Debug". The **signed** AAB for Canvas must be built again with my own keystore (Dungeon Knight > Release > Build Signed App Bundle).

Problem found: the first two builds failed in Gradle with "Unable to establish loopback connection". The cause was the short Windows temp path (`ROGSTR~1`) of the agent's terminal: Java could not create its socket file there. Setting TEMP/TMP to a normal folder fixed it. My own Unity Editor (GUI) did not have this problem before.

## 3. Screenshots (Editor, 1920×1080)

`Submission/Screenshots/A14/`: menu, settings, level select, HUD, pause, game over, victory in kk / ru / en, and gameplay.
`Submission/Store/`: 5 store screenshots, icon, feature graphic, store page PDF.
The Editor screenshots are rendered with Camera.Render in batch mode. In the Editor, enemy debug labels are hidden for the
shots (they are hidden in release builds anyway). The pause screenshots show the POOL button, which exists only in Development builds.

## 4. Not tested yet (needs a phone or my accounts)

- Real test ads on a phone: banner, interstitial, rewarded, "Test Ad" labels (📱).
- UMP consent form on a phone (needs an AdMob "European regulations" message and a test device ID).
- 30+ FPS on two phones, Profiler GC Alloc before/after pooling (📱).
- Signed AAB with my own upload key (I create the keystore myself).
- Privacy policy live on GitHub Pages (I publish it).
- Kazakh texts read by a native speaker.
