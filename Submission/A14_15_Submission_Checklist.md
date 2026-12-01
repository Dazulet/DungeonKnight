# Assignment 14-15 - Canvas Submission Checklist

Deadline: OR1-1 Wed 9 Dec 08:00 · OR1-2 / OR1-3 Thu 10 Dec 11:00 / 12:30 (start of my practice lesson).
Branch: `feature/release-sprint` (from `feature/sound-pass`). Nothing is published.

Legend: ✅ done in the project · 👤 I must do it myself · 📱 needs a real phone

## Part A - Ads + privacy policy

- ✅ Google Mobile Ads 11.7.0 + UMP consent, Google **test** IDs only (`Assets/Scripts/Ads/AdUnits.cs`).
- ✅ Rewarded "+1 LIFE (AD)" on Game Over; reward only in the earned callback; one per attempt.
- ✅ Interstitial only when leaving Victory / Game Over, ≥ 3 min apart. Banner only on the main menu screen.
- ✅ Privacy policy page `docs/privacy-policy/index.html` (en/ru/kk) + Settings → PRIVACY POLICY / AD PRIVACY OPTIONS.
- ✅ Contact email daulet.baltash@narxoz.kz is in the privacy policy (3 languages) and on the store page draft.
- 👤 Publish the page: GitHub → repository Settings → Pages → Deploy from a branch → branch with `docs/` (after merge: `main`), folder `/docs`. Check that https://dazulet.github.io/DungeonKnight/privacy-policy/ opens. (GitHub Pages for free accounts needs a public repository.)
- 📱 **Proof:** a screen recording of all three ad types on my phone (banner, interstitial, rewarded with early close and full view) + the privacy policy link.

## Part B - Signed build + performance

- ✅ Player settings: `com.daulet.dungeonknight`, 1.0.0, version code 2, IL2CPP, ARM64, min API 26, target API 36, adaptive icon.
- ✅ `.gitignore` blocks `*.keystore`, `*.jks`; the build stops if the keystore is inside the project.
- ✅ ObjectPool for bolts, enemy bolts, coins, hit/death effects and 5 particle effects.
- 👤 **Keystore and AAB:** Edit → Project Settings → Player → Android → Publishing Settings → Keystore Manager →
  Keystore → Create New → **In Dedicated Location** (outside `C:\UnityProjects\DungeonKnight`, for example `D:\Keys\dungeonknight-upload.keystore`).
  Set my own passwords, alias `dungeonknight`, validity 50 years. Tick **Custom Keystore**, choose the file and alias.
  Then **Dungeon Knight > Release > Build Signed App Bundle (.aab)** → `Builds/Release/DungeonKnight-1.0.0-vc2.aab`.
  Keep two copies of the keystore (private cloud + USB). Passwords go to my password manager, never to Git or chat.
- 👤 Check before every push: `git status` shows no `.keystore` / `.jks` file.
- 📱 QA APK on 2 phones (mine + a friend's), 30+ FPS, short clip on each phone (`A14_15_Android_Test_Checklist.md`).
- 📱 **Proof:** Profiler GC Alloc screenshots with POOL OFF and POOL ON (Profiler APK, phone on USB).

## Part C - Store page + kk/ru/en

- ✅ Whole UI in Kazakh, Russian and English; the font has ә ғ қ ң ө ұ ү һ і; language saved in save.json.
- ✅ `Submission/Store/`: `icon_512.png` (512×512, 32-bit PNG), `feature_graphic_1024x500.png` (24-bit PNG, no alpha),
  5 screenshots 1920×1080, `Store_Page_Draft.pdf` (name 14/30, short ≤ 80, full ≤ 4000 in kk/ru/en, Data safety, content rating, ads).
- ✅ Game in three languages: `Submission/Screenshots/A14/` (menu, settings, levels, HUD, pause, game over, victory × kk/ru/en).
- 👤 Ask a native Kazakh speaker to read the Kazakh texts (`Assets/Resources/Localization/UiStrings.json`, kk column, and the kk store text).
- ✅ `Store_Page_Draft.html` / `.pdf` made again with the contact email. If a store text changes: `python Tools/store_page.py`,
  then print `Submission/Store/Store_Page_Draft.html` to PDF (Edge: open the file → Ctrl+P → Save as PDF).

## Canvas upload

- [ ] 👤 Repository link in the submission comment.
- [ ] 👤 My commits through the two weeks (not one dump commit) + `DECISIONS.md` lines I agree with.
- [ ] 👤 `DungeonKnight-1.0.0-vc2.aab` (signed) + `DungeonKnight-1.0.0-vc2-qa.apk`.
- [ ] 📱 Proof A: ad recording + privacy policy URL.
- [ ] 📱 Proof B: Profiler screenshots, a clip on each phone.
- [ ] ✅ Proof C: `Store_Page_Draft.pdf`, language screenshots.
- [ ] 📱 Video 2-3 min MP4, English, my voice: game on the phone + script map (`A14_15_Video_Script.md`, `A14_15_Script_Map.png`).

## Not accepted (double check)

- [ ] Build starts on a phone (📱).
- [ ] No real ad unit IDs (✅ build check + test).
- [ ] No keystore in the repository (✅ .gitignore + test; 👤 check `git status`).
- [ ] Commits through the two weeks (👤).
