using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace DungeonKnight.EditorTools
{
    public class ReleaseBuildCheck : IPreprocessBuildWithReport
    {
        public int callbackOrder => -100;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.Android) return;
            foreach (string id in AdUnits.All)
                if (!AdUnits.IsGoogleTestId(id))
                    throw new BuildFailedException($"Ad unit {id} is not a Google test ID. Only test ads are allowed in this build.");
            string appId = ReleaseBuilder.GmaAndroidAppId();
            if (appId != AdUnits.AndroidTestAppId)
                throw new BuildFailedException($"The AdMob app ID is '{appId}'. Use Google's test app ID {AdUnits.AndroidTestAppId} (Dungeon Knight > Release > Configure Release Settings).");
            if (PlayerSettings.Android.useCustomKeystore && IsInsideProject(PlayerSettings.Android.keystoreName))
                throw new BuildFailedException("The keystore is inside the project folder. Move it outside the project so Git never sees it.");
        }

        public static bool IsInsideProject(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            string project = Path.GetFullPath(Directory.GetCurrentDirectory()).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            return Path.GetFullPath(path).StartsWith(project, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
