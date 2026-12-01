using System.Collections.Generic;
using UnityEngine;

namespace DungeonKnight
{
    [CreateAssetMenu(menuName = "Dungeon Knight/Ads Settings", fileName = "AdsSettings")]
    public class AdsSettings : ScriptableObject
    {
        public const string ResourcePath = "AdsSettings";

        [Tooltip("Development builds ask for consent as if the phone were in the EEA. It works only for the test devices below.")]
        public bool debugEeaConsentInDevelopmentBuilds = true;
        [Tooltip("Hashed device IDs from logcat (UMP prints them on the first launch).")]
        public List<string> umpTestDeviceHashedIds = new List<string>();
        [Tooltip("Hashed device IDs from logcat for test ads on a phone.")]
        public List<string> adTestDeviceIds = new List<string>();

        public static AdsSettings Load()
        {
            var settings = Resources.Load<AdsSettings>(ResourcePath);
            return settings != null ? settings : CreateInstance<AdsSettings>();
        }
    }
}
