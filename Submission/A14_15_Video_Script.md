# Assignment 14-15 - Video Script (2-3 min, English, my voice)

Record the game **on my phone** (screen recording) for part 1, then show `A14_15_Script_Map.png` for part 2.
Export one MP4 file (not a link). Target length: about 2 min 40 s.

## Part 1 - the game on a phone (0:00-1:30)

| Time | On screen | I say |
|---|---|---|
| 0:00 | Main menu with the test banner at the bottom | "This is Dungeon Knight, my game from weeks 9 to 13, ready for the store. This is the release candidate, version 1.0.0, version code 2, on my phone." |
| 0:10 | Point at the banner | "The banner is a Google test ad. It shows only on the main menu. When I open Settings or the level select, it hides, so it never covers a button." |
| 0:20 | Settings → ҚАЗАҚША → РУССКИЙ → ENGLISH | "The whole UI is in Kazakh, Russian and English. The font has all Kazakh letters - here is Қ, Ө, Ү, Ң. The language is saved." |
| 0:32 | Tap PRIVACY POLICY, the web page opens, go back | "Privacy policy is a public page on GitHub Pages. The same link is on my store page." |
| 0:40 | Play Level 1 for a few seconds, then die | "In the level there are no ads at all." |
| 0:50 | GAME OVER → +1 LIFE (AD) → close the ad early | "When I die I can choose a rewarded ad. If I close it early, I get nothing." |
| 1:00 | Tap again, watch to the end, knight revives | "If I watch to the end, the reward callback gives me one heart. Only one extra life per attempt." |
| 1:12 | After 3+ minutes: results screen → interstitial → next screen | "Interstitials show only between levels, at least three minutes apart. Never during a fight." |
| 1:22 | Friend's phone clip with FPS counter | "I tested on two phones, mine and my friend's. Both stay above 30 FPS." (say the real numbers) |

## Part 2 - script map (1:30-2:40)

Show `Submission/A14_15_Script_Map.png` full screen. Point at each box while I talk.

| Time | Box | I say |
|---|---|---|
| 1:30 | Column 1 → Ads | "Screens never call Google directly. MainMenuController, SettingsPanel and GameOverPanel call my static Ads class." |
| 1:40 | Ads box | "Ads.cs has all the rules. ShowRewarded gives the reward only in the earned callback, never on close. ShowInterstitialThen checks 180 seconds since the last full-screen ad. The banner is wanted only on the menu." |
| 1:55 | GoogleAdNetwork | "GoogleAdNetwork is the only class with the Google SDK. It asks for consent with UMP first, then initializes ads and moves every callback to the main thread. All ad IDs are Google test IDs, and a build check stops the build if one is not." |
| 2:08 | Loc + save.json | "For languages, LocalizedText on every label asks Loc for a key. The texts are in one JSON file with kk, ru and en. The chosen language goes into save.json with SaveManager, the same save system from week 11. Old saves still load." |
| 2:20 | Pools | "Bolts, enemy bolts, coins, hit effects and particles come from Unity's ObjectPool. Instead of Instantiate and Destroy they are switched on and off. In the Profiler, GC Alloc in PlayerCombat went from ___ to ___ bytes." (say the real numbers) |
| 2:32 | Column 4 | "ReleaseBuilder sets IL2CPP, ARM64, API 36 and version code 2 and builds the signed AAB. The keystore is outside the repository. Everything is ready up to the Publish button." |

## Checklist before recording

- [ ] Use the QA APK or the release build, not the Development build (the Development build has the POOL button).
- [ ] Phone: Do Not Disturb on, battery icon visible is fine.
- [ ] Say the **real** FPS and Profiler numbers from `A14_15_Android_Test_Checklist.md`.
- [ ] Keep it 2-3 minutes. English, my own voice.
