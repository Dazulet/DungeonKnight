using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace DungeonKnight.EditorTools
{
    public static class ReleaseBuilder
    {
        static string Label => $"DungeonKnight-{ReleaseInfo.Version}-vc{ReleaseInfo.VersionCode}";
        public static string AabPath => $"Builds/Release/{Label}.aab";
        public static string QaApkPath => $"Builds/Release/{Label}-qa.apk";
        public static string ProfilerApkPath => $"Builds/Development/{Label}-profiler.apk";
        public const string VerifyAabPath = "Builds/Verify/DungeonKnight-debug-signed-NOT-FOR-UPLOAD.aab";
        public const string BrandingRoot = "Assets/Branding";
        public const string AdsSettingsPath = "Assets/Resources/AdsSettings.asset";
        const string GmaSettingsPath = "Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset";
        const AndroidSdkVersions TargetApi = (AndroidSdkVersions)36;

        public static void ConfigureRelease()
        {
            PlayerSettings.bundleVersion = ReleaseInfo.Version;
            PlayerSettings.Android.bundleVersionCode = ReleaseInfo.VersionCode;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, ReleaseInfo.PackageName);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.targetSdkVersion = TargetApi;
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Minimal);
            ConfigureIcons();
            ConfigureAdsSettings();
            AssetDatabase.SaveAssets();
        }

        static void ConfigureIcons()
        {
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>($"{BrandingRoot}/app_icon_512.png");
            var background = AssetDatabase.LoadAssetAtPath<Texture2D>($"{BrandingRoot}/adaptive_background.png");
            var foreground = AssetDatabase.LoadAssetAtPath<Texture2D>($"{BrandingRoot}/adaptive_foreground.png");
            if (icon == null)
            {
                Debug.LogWarning("Release: app icon not found. Run Tools/generate_store_art.py first.");
                return;
            }
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            if (background != null && foreground != null)
            {
                PlatformIcon[] adaptive = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive);
                foreach (PlatformIcon slot in adaptive) slot.SetTextures(background, foreground);
                PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive, adaptive);
            }
        }

        static void ConfigureAdsSettings()
        {
            if (AssetDatabase.LoadAssetAtPath<AdsSettings>(AdsSettingsPath) == null)
            {
                BuilderUtil.EnsureFolder("Assets/Resources");
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<AdsSettings>(), AdsSettingsPath);
            }

            var gma = AssetDatabase.LoadAssetAtPath<ScriptableObject>(GmaSettingsPath);
            if (gma == null)
            {
                Type type = AppDomain.CurrentDomain.GetAssemblies()
                    .Select(a => a.GetType("GoogleMobileAds.Editor.GoogleMobileAdsSettings"))
                    .FirstOrDefault(t => t != null);
                if (type == null)
                {
                    Debug.LogError("Release: the Google Mobile Ads plugin is not installed.");
                    return;
                }
                type.GetMethod("LoadInstance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)?.Invoke(null, null);
                gma = AssetDatabase.LoadAssetAtPath<ScriptableObject>(GmaSettingsPath);
            }
            if (gma == null) return;
            var so = new SerializedObject(gma);
            so.FindProperty("adMobAndroidAppId").stringValue = AdUnits.AndroidTestAppId;
            so.FindProperty("adMobIOSAppId").stringValue = AdUnits.IosTestAppId;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(gma);
        }

        public static string GmaAndroidAppId()
        {
            var gma = AssetDatabase.LoadAssetAtPath<ScriptableObject>(GmaSettingsPath);
            return gma != null ? new SerializedObject(gma).FindProperty("adMobAndroidAppId").stringValue : null;
        }

        [MenuItem("Dungeon Knight/Release/Configure Release Settings", priority = 40)]
        public static void ConfigureFromMenu()
        {
            ConfigureRelease();
            Debug.Log($"Release: {ReleaseInfo.PackageName} {ReleaseInfo.Version} (version code {ReleaseInfo.VersionCode}), IL2CPP, ARM64, target API 36, test ad IDs.");
        }

        [MenuItem("Dungeon Knight/Release/Build Signed App Bundle (.aab)", priority = 41)]
        public static void BuildReleaseBundle()
        {
            if (!PlayerSettings.Android.useCustomKeystore || string.IsNullOrEmpty(PlayerSettings.Android.keystoreName))
            {
                EditorUtility.DisplayDialog("Dungeon Knight", "Set up your keystore first:\nPlayer Settings > Android > Publishing Settings > Keystore Manager.\nKeep the keystore file outside the project folder.", "OK");
                return;
            }
            Build(AabPath, BuildOptions.None, true);
        }

        [MenuItem("Dungeon Knight/Release/Build QA APK", priority = 42)]
        public static void BuildQaApk() => Build(QaApkPath, BuildOptions.None, false);

        [MenuItem("Dungeon Knight/Release/Build Profiler APK (Development)", priority = 43)]
        public static void BuildProfilerApk() =>
            Build(ProfilerApkPath, BuildOptions.Development | BuildOptions.ConnectWithProfiler, false);

        public static void PrepareBatch()
        {
            ConfigureRelease();
            DungeonKnightBuilder.RebuildScenes();
            Exit(true);
        }

        public static void BuildVerifyBundleBatch() => Exit(Build(VerifyAabPath, BuildOptions.None, true));

        public static void BuildQaApkBatch() => Exit(Build(QaApkPath, BuildOptions.None, false));

        public static void BuildProfilerApkBatch() =>
            Exit(Build(ProfilerApkPath, BuildOptions.Development | BuildOptions.ConnectWithProfiler, false));

        public static void BuildSignedBundleBatch()
        {
            string keystore = Environment.GetEnvironmentVariable("DK_KEYSTORE");
            if (string.IsNullOrEmpty(keystore) || !File.Exists(keystore))
            {
                Debug.LogError("Release: set DK_KEYSTORE, DK_KEYSTORE_PASS, DK_KEY_ALIAS and DK_KEY_PASS to build a signed bundle from the command line.");
                Exit(false);
                return;
            }
            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = keystore;
            PlayerSettings.Android.keystorePass = Environment.GetEnvironmentVariable("DK_KEYSTORE_PASS");
            PlayerSettings.Android.keyaliasName = Environment.GetEnvironmentVariable("DK_KEY_ALIAS");
            PlayerSettings.Android.keyaliasPass = Environment.GetEnvironmentVariable("DK_KEY_PASS");
            Exit(Build(AabPath, BuildOptions.None, true));
        }

        static bool Build(string path, BuildOptions options, bool appBundle)
        {
            ConfigureRelease();
            string folder = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);
            bool useKeystore = PlayerSettings.Android.useCustomKeystore;
            if (path == VerifyAabPath) PlayerSettings.Android.useCustomKeystore = false;
            bool previousBundle = EditorUserBuildSettings.buildAppBundle;
            EditorUserBuildSettings.buildAppBundle = appBundle;
            try
            {
                var buildOptions = new BuildPlayerOptions
                {
                    scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                    locationPathName = path,
                    target = BuildTarget.Android,
                    targetGroup = BuildTargetGroup.Android,
                    options = options,
                };
                BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
                bool ok = report.summary.result == BuildResult.Succeeded;
                if (ok) Debug.Log($"Release: {path} written ({new FileInfo(path).Length / (1024f * 1024f):0.0} MB file, {report.summary.totalTime.TotalMinutes:0.0} min).");
                else Debug.LogError($"Release: build {report.summary.result} with {report.summary.totalErrors} errors.");
                return ok;
            }
            finally
            {
                EditorUserBuildSettings.buildAppBundle = previousBundle;
                PlayerSettings.Android.useCustomKeystore = useKeystore;
            }
        }

        static void Exit(bool ok)
        {
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }
    }
}
