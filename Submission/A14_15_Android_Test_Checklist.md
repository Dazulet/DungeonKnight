# Assignment 14-15 - Android Test Checklist (2 phones)

Do this list on **two real phones**: my phone and a friend's phone. Write the real result on each line.
Editor tests are not phone tests. Do not copy Editor results here.

| | Phone 1 (mine) | Phone 2 (friend) |
|---|---|---|
| Model | | |
| Android version | | |
| Screen (notch / hole, 20:9?) | | |
| Build file | `DungeonKnight-1.0.0-vc2-qa.apk` | `DungeonKnight-1.0.0-vc2-qa.apk` |
| Date | | |

## 0. Builds

1. QA APK (for both phones): **Dungeon Knight > Release > Build QA APK** → `Builds/Release/DungeonKnight-1.0.0-vc2-qa.apk`.
2. Profiler APK (only phone 1, USB): **Dungeon Knight > Release > Build Profiler APK (Development)** → `Builds/Development/DungeonKnight-1.0.0-vc2-profiler.apk`.
3. Signed AAB (for Canvas): see `A14_15_Submission_Checklist.md`, step "Keystore and AAB".
4. Install: phone in USB debugging, then `adb install -r <file>.apk`. Or copy the APK to the phone and open it.

The QA APK uses Google's test ads. Every ad must show a **"Test Ad"** label. If an ad has no "Test Ad" label, stop and check the ad IDs.

## 1. End to end: menu → levels → ads → save → languages

- [ ] P1 [ ] P2 The game starts in landscape. No crash in the first minute.
- [ ] P1 [ ] P2 First start: the language follows the phone language (kk or ru phone → kk or ru, other → English).
- [ ] P1 [ ] P2 Main menu: a **test banner** at the bottom. It does not cover any button.
- [ ] P1 [ ] P2 PLAY (level select) and SETTINGS: the banner hides. BACK: the banner comes back.
- [ ] P1 [ ] P2 Settings → ҚАЗАҚША / РУССКИЙ / ENGLISH: every text changes at once. No empty boxes □ anywhere (check menu, level select, settings, HUD, pause, victory, game over).
- [ ] P1 [ ] P2 Kazakh letters are visible: Ә Ғ Қ Ң Ө Ұ Ү Һ І (for example "БАПТАУЛАР", "ҚАЙТА ОЙНАУ", "ЖЕҢІС").
- [ ] P1 [ ] P2 Settings → PRIVACY POLICY opens the policy page in the browser.
- [ ] P1 [ ] P2 Start Level 1: no banner in the level. The joystick and the shoot button work.
- [ ] P1 [ ] P2 Die on purpose. GAME OVER shows "+1 LIFE (AD)" (wait 1-2 s if the ad is still loading).
- [ ] P1 [ ] P2 Tap "+1 LIFE (AD)", **close the test ad early** (X before the end). Result: still GAME OVER, no life.
- [ ] P1 [ ] P2 Tap it again and **watch to the end**. Result: the knight comes back with 1 heart and blinks for 2 s.
- [ ] P1 [ ] P2 Die again in the same attempt: no "+1 LIFE (AD)" button (one per attempt).
- [ ] P1 [ ] P2 Play less than 3 minutes, then TRY AGAIN: **no** interstitial.
- [ ] P1 [ ] P2 Play more than 3 minutes, win or lose, then NEXT LEVEL / TRY AGAIN / MAIN MENU: a **test interstitial**. After closing it, the next screen opens.
- [ ] P1 [ ] P2 No interstitial ever appears during a fight.
- [ ] P1 [ ] P2 Win Level 1 → Level 2 unlocked. Close the app fully (swipe it away). Open again: Level 2 still unlocked, the chosen language is kept.
- [ ] P1 [ ] P2 Endless mode starts and plays.
- [ ] P1 [ ] P2 Music and SFX sliders still work (Assignment 12). EFFECTS ON/OFF still works (Assignment 13).

## 2. Performance (30+ FPS)

- [ ] P1 [ ] P2 Pause → FPS: ON. Play Level 3 for 1 minute while shooting. Write the lowest FPS you see: P1 ____ P2 ____ (must be 30+).
- [ ] P1 [ ] P2 Record a short clip (10-20 s) on each phone: gameplay with the FPS counter visible.

## 3. Profiler: GC Alloc before / after pooling (phone 1, Profiler APK)

1. Install the Profiler APK. Connect the phone by USB. Unity: **Window > Analysis > Profiler**, pick the phone in the target list, press Record.
2. Start Level 1. Pause → tap **POOL: ON** at the bottom of the pause panel so it shows **POOL: OFF** (this button exists only in Development builds). Resume.
3. Hold the shoot button for 30 s. CPU Usage → Hierarchy → sort by **GC Alloc**. Open `BehaviourUpdate` → `PlayerCombat.Update()`.
   Screenshot the GC Alloc column and the GarbageCollector line in the CPU chart. File: `Profiler_GC_pool_OFF.png`.
4. Pause → **POOL: ON**. Shoot for 30 s again. Same screenshot. File: `Profiler_GC_pool_ON.png`.
5. Write the numbers: OFF ______ B per frame in PlayerCombat.Update, ON ______ B.

Development builds are slower. Use the QA APK (not Development) for the FPS numbers in part 2.

## 4. Consent (optional, from Almaty)

The consent message shows only in the EEA, UK and Switzerland. To test it from Almaty:
1. In AdMob, create a "European regulations" message for the app (needs a real AdMob account; skip if you have none).
2. Run the Profiler APK once and find the line `Use new ConsentDebugSettings.Builder().addTestDeviceHashedId("...")` in logcat.
3. Paste that ID into `Assets/Resources/AdsSettings.asset` → *Ump Test Device Hashed Ids*. Rebuild the Profiler APK.
4. Development builds then act as if the phone is in the EEA. Settings → AD PRIVACY OPTIONS becomes active.

With Google's test app ID and no AdMob message, UMP may skip the form. This is expected; write what you saw.

## 5. Bugs found

| ID | Phone | Steps | Expected | Actual | Severity | Fixed in |
|---|---|---|---|---|---|---|
| | | | | | | |
