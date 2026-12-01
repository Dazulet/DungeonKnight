using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace DungeonKnight.Probe
{
    public class FakeAdNetwork : IAdNetwork
    {
        public bool rewardedReady = true;
        public bool interstitialReady = true;
        public bool BannerVisible;
        public int BannerShows, BannerHides, BannerDestroys, RewardedShows, InterstitialShows, InterstitialsWhilePlaying;
        public Action PendingEarned, PendingRewardedClosed, PendingInterstitialClosed;

        public bool RewardedReady => rewardedReady;
        public bool InterstitialReady => interstitialReady;
        public bool PrivacyOptionsRequired => true;
        public void Initialize(Action ready) => ready?.Invoke();

        public void ShowRewarded(Action onEarned, Action onClosed)
        {
            RewardedShows++;
            PendingEarned = onEarned;
            PendingRewardedClosed = onClosed;
        }

        public void ShowInterstitial(Action onClosed)
        {
            InterstitialShows++;
            var game = Object.FindAnyObjectByType<GameManager>();
            if (game != null && game.State == GameState.Playing) InterstitialsWhilePlaying++;
            PendingInterstitialClosed = onClosed;
        }

        public void ShowBanner() { BannerShows++; BannerVisible = true; }
        public void HideBanner() { BannerHides++; BannerVisible = false; }
        public void DestroyBanner() { BannerDestroys++; BannerVisible = false; }
        public void ShowPrivacyOptions(Action onClosed) => onClosed?.Invoke();
    }

    [InitializeOnLoad]
    public static class ReleaseProbe
    {
        const string ActiveKey = "DK.ReleaseProbe.Mode";
        static readonly string OutDir = Path.GetFullPath("Logs/A14Probe");
        static readonly List<string> lines = new List<string>();
        static int passed, failed;
        static IEnumerator routine;
        static object waitFor;
        static double waitUntil;
        static int waitFrames;
        static FakeAdNetwork fake;
        static float clock;

        static ReleaseProbe()
        {
            string mode = SessionState.GetString(ActiveKey, "");
            if (mode == "") return;
            EditorApplication.playModeStateChanged += OnPlayMode;
        }

        public static void Run() => Start("checks");

        public static void Shots() => Start("shots");

        static void Start(string mode)
        {
            Directory.CreateDirectory(OutDir);
            File.WriteAllText(ResultsPath(mode), "");
            DeleteSave();
            if (mode == "checks")
            {
                StaticChecks();
                SaveCompatibilityChecks();
                DeleteSave();
            }
            Flush(mode);
            SessionState.SetString(ActiveKey, mode);
            EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
            EditorApplication.playModeStateChanged += OnPlayMode;
            EditorApplication.EnterPlaymode();
        }

        static string ResultsPath(string mode) => Path.Combine(OutDir, $"{mode}-results.txt");

        static void OnPlayMode(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.EnteredPlayMode) return;
            string mode = SessionState.GetString(ActiveKey, "");
            routine = mode == "shots" ? ShotsRoutine() : PlayRoutine();
            EditorApplication.update += Tick;
        }

        static void Tick()
        {
            try
            {
                if (waitFrames > 0) { waitFrames--; return; }
                if (EditorApplication.timeSinceStartup < waitUntil) return;
                if (waitFor is Func<bool> condition && !condition()) return;
                waitFor = null;
                if (routine.MoveNext())
                {
                    object current = routine.Current;
                    if (current is int frames) waitFrames = frames;
                    else if (current is float seconds) waitUntil = EditorApplication.timeSinceStartup + seconds;
                    else if (current is Func<bool> f) { waitFor = f; waitUntil = EditorApplication.timeSinceStartup; }
                    return;
                }
                Finish();
            }
            catch (Exception e)
            {
                Check(false, "probe crashed: " + e);
                Finish();
            }
        }

        static void Finish()
        {
            EditorApplication.update -= Tick;
            string mode = SessionState.GetString(ActiveKey, "");
            SessionState.EraseString(ActiveKey);
            Flush(mode);
            string[] all = File.ReadAllLines(ResultsPath(mode));
            int pass = all.Count(l => l.StartsWith("PASS")), fail = all.Count(l => l.StartsWith("FAIL"));
            failed = fail;
            lines.Add($"TOTAL passed={pass} failed={fail}");
            Flush(mode);
            DeleteSave();
            EditorApplication.Exit(failed == 0 ? 0 : 1);
        }

        static void Flush(string mode)
        {
            File.AppendAllText(ResultsPath(mode), string.Join("\n", lines) + (lines.Count > 0 ? "\n" : ""), Encoding.UTF8);
            lines.Clear();
        }

        static void Check(bool ok, string name)
        {
            if (ok) passed++; else failed++;
            lines.Add((ok ? "PASS " : "FAIL ") + name);
            Debug.Log("[A14Probe] " + (ok ? "PASS " : "FAIL ") + name);
        }

        static void Note(string text)
        {
            lines.Add("NOTE " + text);
            Debug.Log("[A14Probe] NOTE " + text);
        }

        static void DeleteSave()
        {
            foreach (string name in new[] { "save.json", "save.json.tmp", "save.broken.json" })
            {
                string path = Path.Combine(Application.persistentDataPath, name);
                if (File.Exists(path)) File.Delete(path);
            }
        }

        static void StaticChecks()
        {
            Check(PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) == ScriptingImplementation.IL2CPP, "Android scripting backend is IL2CPP");
            Check(PlayerSettings.Android.targetArchitectures == AndroidArchitecture.ARM64, "Android target architecture is ARM64 only");
            Check(PlayerSettings.Android.bundleVersionCode >= 2, $"version code raised to {PlayerSettings.Android.bundleVersionCode}");
            Check(PlayerSettings.bundleVersion == "1.0.0", "version name 1.0.0");
            Check((int)PlayerSettings.Android.minSdkVersion >= 24, $"min API {(int)PlayerSettings.Android.minSdkVersion} >= 24");
            Check((int)PlayerSettings.Android.targetSdkVersion >= 36, $"target API {(int)PlayerSettings.Android.targetSdkVersion} >= 36");
            Check(PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android) == "com.daulet.dungeonknight", "package name com.daulet.dungeonknight");
            Texture2D[] icons = PlayerSettings.GetIcons(NamedBuildTarget.Unknown, IconKind.Any);
            Check(icons.Length > 0 && icons[0] != null && icons[0].width == 512, "default icon is the 512 px store icon");

            Check(EditorBuildSettings.scenes.Count(sc => sc.enabled) == 3, "A10-A13: 3 scenes in the build (MainMenu, Dungeon, Endless)");
            Check(UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline != null, "A13: URP pipeline asset still active");
            var audio = Resources.Load<AudioLibrary>(AudioLibrary.ResourcePath);
            Check(audio != null && audio.mixer != null && audio.musicGroup != null && audio.sfxGroup != null && audio.normalSnapshot != null,
                "A12: audio library with mixer, groups and snapshots");
            Check(LevelCatalog.Instance != null && LevelCatalog.Instance.Count == 3, "A11: level catalog has 3 levels");
            foreach (string fx in new[] { "FxEnemyHit", "FxEnemyDeath", "FxPlayerDamage", "FxCoinPickup", "FxVictory" })
                Check(AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/{fx}.prefab")?.GetComponent<ParticleSystem>() != null, $"A13: particle prefab {fx}");

            foreach (string id in AdUnits.All) Check(AdUnits.IsGoogleTestId(id), $"ad unit {id} is a Google test ID");
            Check(EditorTools.ReleaseBuilder.GmaAndroidAppId() == AdUnits.AndroidTestAppId, "AdMob Android app ID is Google's test app ID");
            string[] realIds = Directory.GetFiles("Assets", "*.cs", SearchOption.AllDirectories)
                .Where(f => !f.Contains("ZzA14Probe") && File.ReadAllText(f).Contains("ca-app-pub-") && File.ReadAllText(f).Split(new[] { "ca-app-pub-" }, StringSplitOptions.None)
                    .Skip(1).Any(part => !part.StartsWith("3940256099942544"))).ToArray();
            Check(realIds.Length == 0, "no real ad unit IDs in any script" + (realIds.Length > 0 ? ": " + string.Join(", ", realIds) : ""));

            string ignore = File.ReadAllText(".gitignore");
            Check(ignore.Contains("*.keystore") && ignore.Contains("*.jks"), ".gitignore blocks *.keystore and *.jks");
            string[] keystores = Directory.GetFiles(".", "*.*", SearchOption.AllDirectories)
                .Where(f => !f.Contains("Library") && (f.EndsWith(".keystore") || f.EndsWith(".jks"))).ToArray();
            Check(keystores.Length == 0, "no keystore file inside the project folder");

            var font = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/PixelFont.ttf");
            foreach (char c in "ӘәҒғҚқҢңӨөҰұҮүҺһІі")
                Check(font.HasCharacter(c), $"font has Kazakh letter {c}");
            var missing = new HashSet<char>();
            int entries = 0;
            foreach (string key in Loc.Keys.ToList())
            {
                entries++;
                string en = Loc.Get(key, Loc.English);
                foreach (string code in Loc.Languages)
                {
                    string value = Loc.Get(key, code);
                    if (string.IsNullOrEmpty(value)) Check(false, $"text {key} is empty in {code}");
                    foreach (char c in value)
                        if (!char.IsWhiteSpace(c) && c != '{' && c != '}' && !font.HasCharacter(c)) missing.Add(c);
                    if (Placeholders(value) != Placeholders(en)) Check(false, $"text {key} in {code} has different placeholders");
                }
            }
            Check(entries >= 50, $"string table has {entries} keys");
            Check(missing.Count == 0, "font covers every character of kk/ru/en texts" + (missing.Count > 0 ? ": " + new string(missing.ToArray()) : ""));

            var allowed = new HashSet<string> { "DUNGEON KNIGHT", "FPS --", "000000", "x0", "80%", "", "LEVEL 1", "LOCKED",
                "SCORE 0\nCOINS 0", "TRY 1   ENEMIES 0", "LEVEL 1   TIME 0:00" };
            foreach (string scenePath in new[] { "Assets/Scenes/MainMenu.unity", "Assets/Scenes/Dungeon.unity", "Assets/Scenes/Endless.unity" })
            {
                Scene scene = EditorSceneManager.OpenScene(scenePath);
                Text[] texts = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Text>(true)).ToArray();
                int localized = 0;
                var raw = new List<string>();
                foreach (Text text in texts)
                {
                    var loc = text.GetComponent<LocalizedText>();
                    if (loc != null)
                    {
                        localized++;
                        if (!Loc.Has(loc.Key)) Check(false, $"{scene.name}/{text.name} uses unknown key {loc.Key}");
                    }
                    else if (!allowed.Contains(text.text)) raw.Add(text.name + "='" + text.text + "'");
                }
                Check(raw.Count == 0, $"{scene.name}: every fixed text is localized ({localized} LocalizedText)" + (raw.Count > 0 ? ": " + string.Join("; ", raw) : ""));
            }
        }

        static string Placeholders(string value)
        {
            var found = new List<string>();
            for (int i = 0; i < 6; i++) if (value.Contains("{" + i + "}")) found.Add(i.ToString());
            return string.Join(",", found);
        }

        static void SaveCompatibilityChecks()
        {
            string path = SaveManager.FilePath;
            Directory.CreateDirectory(Application.persistentDataPath);
            File.WriteAllText(path, "{\"version\":1,\"unlockedLevels\":[1,2],\"completedLevels\":[1],\"bestScores\":[{\"level\":1,\"bestScore\":700,\"bestTime\":55.0}],\"settings\":{\"screenShake\":false,\"autoAim\":true,\"effectsOff\":true,\"showFps\":false,\"musicVolume\":0.4,\"sfxVolume\":0.6}}");
            SaveManager.Load();
            Check(SaveManager.LastLoadResult == SaveLoadResult.Loaded, $"A13 save without language loads as {SaveManager.LastLoadResult}");
            Check(SaveManager.Settings.language == "" && SaveManager.IsUnlocked(2) && !SaveManager.Settings.screenShake
                && Mathf.Approximately(SaveManager.Settings.musicVolume, 0.4f), "old progress and settings kept, language empty");
            File.WriteAllText(path, "{\"version\":1,\"unlockedLevels\":[1],\"completedLevels\":[],\"bestScores\":[],\"settings\":{\"language\":\"de\"}}");
            SaveManager.Load();
            Check(SaveManager.LastLoadResult == SaveLoadResult.Repaired && SaveManager.Settings.language == "", "unknown language code is repaired to empty");
            Check(Loc.FromDevice("kk") == Loc.Kazakh && Loc.FromDevice("ru") == Loc.Russian && Loc.FromDevice("de") == Loc.English,
                "device language kk/ru/other picks kk/ru/en");
        }

        static void UseFakeAds()
        {
            fake = new FakeAdNetwork();
            clock = 0f;
            Ads.Clock = () => clock;
            Ads.UseNetwork(fake);
        }

        static Button FindButton(string name)
        {
            string parent = null;
            int slash = name.IndexOf('/');
            if (slash >= 0)
            {
                parent = name.Substring(0, slash);
                name = name.Substring(slash + 1);
            }
            return Object.FindObjectsByType<Button>(FindObjectsInactive.Include)
                .FirstOrDefault(b => b.name == name && b.gameObject.scene.IsValid() && (parent == null || HasAncestor(b.transform, parent)));
        }

        static bool HasAncestor(Transform t, string name)
        {
            for (Transform p = t.parent; p != null; p = p.parent) if (p.name == name) return true;
            return false;
        }

        static void Click(string name)
        {
            Button button = FindButton(name);
            if (button == null) { Check(false, "button not found: " + name); return; }
            button.onClick.Invoke();
        }

        static bool Active(string name)
        {
            Button button = FindButton(name);
            return button != null && button.gameObject.activeInHierarchy;
        }

        static string Label(string buttonName)
        {
            Button button = FindButton(buttonName);
            return button != null ? button.GetComponentInChildren<Text>(true).text : null;
        }

        static void CheckTextsFit(string where)
        {
            var bad = new List<string>();
            var font = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/PixelFont.ttf");
            foreach (LocalizedText loc in Object.FindObjectsByType<LocalizedText>(FindObjectsInactive.Exclude))
            {
                Text text = loc.Label;
                Canvas.ForceUpdateCanvases();
                float width = text.rectTransform.rect.width;
                if (text.preferredWidth > width + 2f) bad.Add($"{text.name}:{text.text.Replace("\n", "|")} {text.preferredWidth:0}>{width:0}");
                foreach (char c in text.text)
                    if (!char.IsWhiteSpace(c) && !font.HasCharacter(c)) bad.Add($"{text.name}: missing glyph {c}");
            }
            Check(bad.Count == 0, $"{where}: all visible texts fit their boxes and have glyphs" + (bad.Count > 0 ? ": " + string.Join("; ", bad) : ""));
        }

        static IEnumerator PlayRoutine()
        {
            yield return 3;
            UseFakeAds();
            Check(fake.BannerVisible, "menu: banner shown on the main menu");

            Click("Settings Button");
            yield return 2;
            Check(!fake.BannerVisible, "menu: banner hidden while Settings is open");
            foreach (var (button, code) in new[] { ("Kazakh Button", Loc.Kazakh), ("Russian Button", Loc.Russian), ("English Button", Loc.English) })
            {
                Click(button);
                yield return 2;
                Check(Loc.Language == code && SaveManager.Settings.language == code, $"settings: {code} selected and saved");
                Check(Label("Settings Overlay/Back Button") == Loc.Get("common.back", code) && Label("Screen Shake Button") == Loc.Get("settings.shake_on", code),
                    $"settings: labels switched to {code} ({Label("Settings Overlay/Back Button")})");
                CheckTextsFit($"settings [{code}]");
            }
            Click("Settings Overlay/Back Button");
            yield return 2;
            Check(fake.BannerVisible, "menu: banner back after Settings closes");

            foreach (string code in Loc.Languages)
            {
                Loc.SetLanguage(code);
                yield return 2;
                CheckTextsFit($"main menu [{code}]");
                Check(Label("Play Button") == Loc.Get("menu.play", code), $"main menu: Play button in {code}");
                Click("Play Button");
                yield return 2;
                Check(!fake.BannerVisible, $"menu: banner hidden on level select [{code}]");
                CheckTextsFit($"level select [{code}]");
                Click("Level Select Overlay/Back Button");
                yield return 2;
            }
            Loc.SetLanguage(Loc.English);
            string saved = File.ReadAllText(SaveManager.FilePath);
            Check(saved.Contains("\"language\": \"en\""), "save.json stores the chosen language");

            LevelSession.TryStart(LevelCatalog.Instance.First);
            yield return (Func<bool>)(() => SceneManager.GetActiveScene().name == SceneNames.Dungeon);
            yield return 0.5f;
            Check(!fake.BannerVisible && fake.BannerDestroys > 0, "level: banner destroyed when the level starts");
            CheckTextsFit("HUD [en]");

            foreach (string code in Loc.Languages)
            {
                Loc.SetLanguage(code);
                yield return 2;
                var game0 = Object.FindAnyObjectByType<GameManager>();
                game0.SetPaused(true);
                yield return 2;
                CheckTextsFit($"pause menu [{code}]");
                game0.SetPaused(false);
                yield return 2;
            }
            Loc.SetLanguage(Loc.English);

            foreach (var step in PoolingChecks()) yield return step;
            foreach (var step in RewardedChecks()) yield return step;
            foreach (var step in InterstitialChecks()) yield return step;
        }

        static IEnumerable<object> PoolingChecks()
        {
            var combat = Object.FindAnyObjectByType<PlayerCombat>();
            var player = Object.FindAnyObjectByType<PlayerHealth>();
            MethodInfo fire = typeof(PlayerCombat).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic);
            var projectile = (Projectile)typeof(PlayerCombat).GetField("projectilePrefab", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(combat);
            var hitEffect = (GameObject)typeof(Projectile).GetField("hitEffect", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(projectile);
            EnemyHealth[] enemies = Object.FindObjectsByType<EnemyHealth>(FindObjectsInactive.Exclude);
            foreach (EnemyHealth e in enemies) e.gameObject.SetActive(false);

            PrefabPool pool = Pools.Find(projectile.gameObject);
            Check(pool != null && pool.CountAll >= 8, $"pool: {pool?.CountAll} player bolts prewarmed at level start");

            var fireNow = (Action)Delegate.CreateDelegate(typeof(Action), combat, fire);
            var results = new Dictionary<bool, (long bytes, int frames, int shots)>();
            foreach (bool pooled in new[] { false, true })
            {
                Pools.Enabled = pooled;
                yield return 1.5f;
                int frames = 0, shots = 0, measured = 0;
                float start = Time.time;
                float next = start;
                while (Time.time - start < 6f)
                {
                    if (Time.time >= next && player.IsAlive)
                    {
                        fireNow();
                        measured++;
                        shots++;
                        next += 0.1f;
                    }
                    frames++;
                    yield return 1;
                }
                results[pooled] = (0, frames, measured);
                Note($"Editor play mode, pooling {(pooled ? "ON" : "OFF")}: {shots} shots in 6 s at 10 shots/s");
            }
            pool = Pools.Find(projectile.gameObject);
            PrefabPool hitPool = Pools.Find(hitEffect);
            Check(pool != null && pool.Created <= 20 && pool.Created * 2 < results[true].shots, $"pool: {results[true].shots} shots needed only {pool?.Created} bolt objects");
            Check(hitPool != null && hitPool.Created <= 10, $"pool: wall hit effects reused ({hitPool?.Created} created)");
            yield return 2.5f;
            Check(pool.CountActive == 0 && pool.CountInactive == pool.CountAll, $"pool: every bolt was released ({pool.CountActive} active, {pool.CountAll} total)");
            Check(pool.CountAll <= Pools.MaxSize, "pool: size stays under the max size");
            Pools.Enabled = true;
            foreach (EnemyHealth e in enemies) if (e != null) e.gameObject.SetActive(true);
        }

        static void Kill(PlayerHealth player)
        {
            FieldInfo inv = typeof(PlayerHealth).GetField("invulnerableUntil", BindingFlags.Instance | BindingFlags.NonPublic);
            for (int i = 0; i < 20 && player.IsAlive; i++)
            {
                inv.SetValue(player, 0f);
                player.TakeDamage(1);
            }
        }

        static IEnumerable<object> RewardedChecks()
        {
            var game = Object.FindAnyObjectByType<GameManager>();
            var player = Object.FindAnyObjectByType<PlayerHealth>();
            fake.rewardedReady = true;
            Kill(player);
            yield return (Func<bool>)(() => game.State == GameState.GameOver);
            yield return 2;
            Check(Active("Extra Life Button"), "rewarded: +1 LIFE (AD) offered on the death screen when an ad is ready");
            CheckTextsFit("game over [en]");

            Click("Extra Life Button");
            yield return 2;
            Check(fake.RewardedShows == 1 && Ads.ShowingFullScreen, "rewarded: tapping the button shows the rewarded ad");
            fake.PendingRewardedClosed();
            yield return 3;
            Check(game.State == GameState.GameOver && !player.IsAlive, "rewarded: closing the ad early gives no life");
            Check(Active("Extra Life Button"), "rewarded: the offer stays after an early close");

            Click("Extra Life Button");
            yield return 2;
            fake.PendingEarned();
            fake.PendingRewardedClosed();
            yield return 3;
            Check(game.State == GameState.Playing && player.IsAlive && player.Hearts == 1, "rewarded: full view revives the knight with 1 heart");
            Check(!Active("Extra Life Button") && FindButton("Pause Button").gameObject.activeInHierarchy, "rewarded: death screen closed, controls back");
            Check(player.IsInvulnerable, "rewarded: short invulnerability after revive");

            yield return 2.5f;
            Kill(player);
            yield return (Func<bool>)(() => game.State == GameState.GameOver);
            yield return 2;
            Check(!Active("Extra Life Button"), "rewarded: only one extra life per attempt");
        }

        static IEnumerable<object> InterstitialChecks()
        {
            Check(fake.InterstitialShows == 0, "interstitial: none shown during the first 3 minutes");
            clock = 60f;
            Click("Retry Button");
            yield return (Func<bool>)(() => Object.FindAnyObjectByType<GameManager>()?.State == GameState.Playing && Time.timeSinceLevelLoad > 0.3f);
            Check(fake.InterstitialShows == 0, "interstitial: retry after 60 s shows no interstitial");

            var game = Object.FindAnyObjectByType<GameManager>();
            var player = Object.FindAnyObjectByType<PlayerHealth>();
            fake.rewardedReady = false;
            Kill(player);
            yield return (Func<bool>)(() => game.State == GameState.GameOver);
            yield return 2;
            Check(!Active("Extra Life Button"), "rewarded: no button when no ad is loaded");
            clock = 200f;
            Click("Game Over Overlay/Main Menu Button");
            yield return 1f;
            Check(fake.InterstitialShows == 1 && SceneManager.GetActiveScene().name == SceneNames.Dungeon,
                "interstitial: shown after 3+ minutes at the results screen, scene waits for it");
            Click("Retry Button");
            yield return 2;
            Check(fake.InterstitialShows == 1, "interstitial: double taps while the ad is open are ignored");
            fake.PendingInterstitialClosed();
            yield return (Func<bool>)(() => SceneManager.GetActiveScene().name == SceneNames.MainMenu);
            yield return 3;
            Check(true, "interstitial: closing the ad continues to the main menu");
            Check(fake.BannerVisible, "menu: banner shown again after returning");

            fake.rewardedReady = true;
            LevelSession.TryStart(LevelCatalog.Instance.First);
            yield return (Func<bool>)(() => SceneManager.GetActiveScene().name == SceneNames.Dungeon);
            yield return 0.6f;
            yield return (Func<bool>)(() => EnemyHealth.ActiveCount > 0);
            game = Object.FindAnyObjectByType<GameManager>();
            clock = 500f;
            Check(Ads.InterstitialDue, "interstitial: cooldown passed, but the level is running");
            for (int round = 0; round < 40 && game.State == GameState.Playing; round++)
            {
                foreach (EnemyHealth e in Object.FindObjectsByType<EnemyHealth>(FindObjectsInactive.Exclude))
                    if (e.IsAlive) e.TakeDamage(999, Vector2.zero);
                yield return 0.5f;
            }
            yield return (Func<bool>)(() => game.State == GameState.Victory);
            yield return 2;
            Check(fake.InterstitialShows == 1, "interstitial: not shown in the middle of a level");
            Check(!Active("Extra Life Button"), "rewarded: no extra life offer on the victory screen");
            CheckTextsFit("victory [en]");
            Click("Next Level Button");
            yield return 1f;
            Check(fake.InterstitialShows == 2, "interstitial: shown before the next level");
            fake.PendingInterstitialClosed();
            yield return (Func<bool>)(() => Time.timeSinceLevelLoad > 0.5f && LevelSession.Current.levelNumber == 2);
            Check(LevelSession.Current.levelNumber == 2, "interstitial: closing it starts level 2");
            Check(fake.InterstitialsWhilePlaying == 0, "interstitial: never shown while the game is in Playing state");
        }

        static IEnumerator ShotsRoutine()
        {
            yield return 3;
            UseFakeAds();
            SaveManager.CompleteLevel(1, 1250, 74f);
            string dir = Path.GetFullPath("Submission/Screenshots/A14");
            string store = Path.GetFullPath("Submission/Store");
            Directory.CreateDirectory(dir);
            Directory.CreateDirectory(store);

            Loc.SetLanguage(Loc.English);
            yield return 1f;
            foreach (object step in Capture(Path.Combine(store, "screenshot_1_menu_en.png"))) yield return step;
            foreach (string code in Loc.Languages)
            {
                Loc.SetLanguage(code);
                yield return 3;
                foreach (object step in Capture(Path.Combine(dir, $"menu_{code}.png"))) yield return step;
                Click("Settings Button");
                yield return 3;
                foreach (object step in Capture(Path.Combine(dir, $"settings_{code}.png"))) yield return step;
                Click("Settings Overlay/Back Button");
                yield return 2;
                Click("Play Button");
                yield return 3;
                foreach (object step in Capture(Path.Combine(dir, $"levels_{code}.png"))) yield return step;
                Click("Level Select Overlay/Back Button");
                yield return 2;
            }
            Loc.SetLanguage(Loc.Kazakh);
            yield return 2;
            Click("Settings Button");
            yield return 3;
            foreach (object step in Capture(Path.Combine(store, "screenshot_4_settings_kk.png"))) yield return step;
            Click("Settings Overlay/Back Button");

            Loc.SetLanguage(Loc.English);
            LevelSession.TryStart(LevelCatalog.Instance.Find(2));
            yield return (Func<bool>)(() => SceneManager.GetActiveScene().name == SceneNames.Dungeon);
            var combat = Object.FindAnyObjectByType<PlayerCombat>();
            MethodInfo fire = typeof(PlayerCombat).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic);
            for (int i = 0; i < 26; i++)
            {
                if (i > 12) fire.Invoke(combat, null);
                yield return 0.2f;
            }
            foreach (object step in Capture(Path.Combine(store, "screenshot_2_gameplay_en.png"))) yield return step;
            foreach (object step in Capture(Path.Combine(dir, "gameplay_en.png"))) yield return step;

            foreach (string code in Loc.Languages)
            {
                Loc.SetLanguage(code);
                yield return 3;
                foreach (object step in Capture(Path.Combine(dir, $"hud_{code}.png"))) yield return step;
                var g = Object.FindAnyObjectByType<GameManager>();
                g.SetPaused(true);
                yield return 3;
                foreach (object step in Capture(Path.Combine(dir, $"pause_{code}.png"))) yield return step;
                g.SetPaused(false);
                yield return 2;
            }

            Loc.SetLanguage(Loc.Russian);
            var game = Object.FindAnyObjectByType<GameManager>();
            var player = Object.FindAnyObjectByType<PlayerHealth>();
            Kill(player);
            yield return (Func<bool>)(() => game.State == GameState.GameOver);
            yield return 4;
            foreach (object step in Capture(Path.Combine(store, "screenshot_5_extra_life_ru.png"))) yield return step;
            foreach (string code in Loc.Languages)
            {
                Loc.SetLanguage(code);
                yield return 3;
                foreach (object step in Capture(Path.Combine(dir, $"gameover_{code}.png"))) yield return step;
            }

            Loc.SetLanguage(Loc.Kazakh);
            LevelSession.TryStart(LevelCatalog.Instance.First);
            yield return (Func<bool>)(() => Time.timeSinceLevelLoad > 0.3f && SceneManager.GetActiveScene().name == SceneNames.Dungeon);
            yield return (Func<bool>)(() => EnemyHealth.ActiveCount > 0);
            game = Object.FindAnyObjectByType<GameManager>();
            for (int round = 0; round < 40 && game.State == GameState.Playing; round++)
            {
                foreach (EnemyHealth e in Object.FindObjectsByType<EnemyHealth>(FindObjectsInactive.Exclude))
                    if (e.IsAlive) e.TakeDamage(999, Vector2.zero);
                yield return 0.5f;
            }
            yield return (Func<bool>)(() => game.State == GameState.Victory);
            yield return 1.2f;
            foreach (string code in new[] { Loc.Kazakh, Loc.Russian, Loc.English })
            {
                Loc.SetLanguage(code);
                yield return 3;
                foreach (object step in Capture(Path.Combine(dir, $"victory_{code}.png"))) yield return step;
            }

            Loc.SetLanguage(Loc.English);
            SceneLoader.Load(SceneNames.Endless);
            yield return (Func<bool>)(() => SceneManager.GetActiveScene().name == SceneNames.Endless);
            combat = Object.FindAnyObjectByType<PlayerCombat>();
            for (int i = 0; i < 40; i++)
            {
                if (i > 20 && i % 2 == 0) fire.Invoke(combat, null);
                yield return 0.2f;
            }
            foreach (object step in Capture(Path.Combine(store, "screenshot_3_endless_en.png"))) yield return step;
            Check(true, "screenshots written");
        }

        static IEnumerable<object> Capture(string path)
        {
            Camera cam = Camera.main;
            var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
            RenderTexture previousTarget = cam.targetTexture;
            cam.targetTexture = rt;
            var canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude).Where(c => c.isRootCanvas).ToArray();
            var modes = canvases.Select(c => c.renderMode).ToArray();
            var orders = canvases.Select(c => c.sortingOrder).ToArray();
            foreach (Canvas c in canvases)
            {
                c.renderMode = RenderMode.ScreenSpaceCamera;
                c.worldCamera = cam;
                c.planeDistance = 1f;
                c.sortingOrder = 30000 + c.sortingOrder;
            }
            foreach (EnemyStateLabel label in Object.FindObjectsByType<EnemyStateLabel>(FindObjectsInactive.Exclude))
                foreach (TextMesh mesh in label.GetComponentsInChildren<TextMesh>(true)) mesh.gameObject.SetActive(false);
            yield return 3;
            Canvas.ForceUpdateCanvases();
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            cam.targetTexture = previousTarget;
            for (int i = 0; i < canvases.Length; i++)
            {
                canvases[i].renderMode = modes[i];
                canvases[i].sortingOrder = orders[i];
            }
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            rt.Release();
            Object.DestroyImmediate(rt);
            Note("screenshot " + Path.GetFileName(path));
        }
    }
}
