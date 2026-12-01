using System;
using System.Collections.Generic;
using UnityEngine;

namespace DungeonKnight
{
    public static class Loc
    {
        public const string Kazakh = "kk";
        public const string Russian = "ru";
        public const string English = "en";
        public const string TablePath = "Localization/UiStrings";

        public static readonly string[] Languages = { Kazakh, Russian, English };

        [Serializable]
        class Entry
        {
            public string key;
            public string en;
            public string ru;
            public string kk;
        }

        [Serializable]
        class Table
        {
            public List<Entry> entries = new List<Entry>();
        }

        static Dictionary<string, Entry> entries;
        static string language;

        public static event Action Changed;

        public static string Language
        {
            get
            {
                if (language == null) language = StartLanguage();
                return language;
            }
        }

        public static IEnumerable<string> Keys => Entries.Keys;

        public static bool IsSupported(string code) => Array.IndexOf(Languages, code) >= 0;

        public static bool Has(string key) => !string.IsNullOrEmpty(key) && Entries.ContainsKey(key);

        public static void SetLanguage(string code)
        {
            if (!IsSupported(code)) return;
            bool changed = code != Language;
            language = code;
            SaveManager.SetLanguage(code);
            if (changed) Changed?.Invoke();
        }

        public static string Get(string key) => Get(key, Language);

        public static string Get(string key, string code)
        {
            if (string.IsNullOrEmpty(key)) return string.Empty;
            if (!Entries.TryGetValue(key, out Entry entry))
            {
                Debug.LogWarning($"Loc: no text for key '{key}'.");
                return key;
            }
            string value = code == Kazakh ? entry.kk : code == Russian ? entry.ru : entry.en;
            return string.IsNullOrEmpty(value) ? entry.en : value;
        }

        public static string Format(string key, params object[] args) => string.Format(Get(key), args);

        static Dictionary<string, Entry> Entries
        {
            get
            {
                if (entries == null) entries = LoadTable();
                return entries;
            }
        }

        static Dictionary<string, Entry> LoadTable()
        {
            var result = new Dictionary<string, Entry>();
            var asset = Resources.Load<TextAsset>(TablePath);
            if (asset == null)
            {
                Debug.LogError($"Loc: the text table Resources/{TablePath}.json is missing.");
                return result;
            }
            Table table = JsonUtility.FromJson<Table>(asset.text);
            if (table?.entries == null) return result;
            foreach (Entry entry in table.entries)
                if (entry != null && !string.IsNullOrEmpty(entry.key)) result[entry.key] = entry;
            return result;
        }

        static string StartLanguage()
        {
            string saved = SaveManager.Settings.language;
            return IsSupported(saved) ? saved : FromDevice(DeviceLanguageCode());
        }

        public static string FromDevice(string deviceCode)
        {
            if (deviceCode == Kazakh) return Kazakh;
            if (deviceCode == Russian) return Russian;
            return English;
        }

        static string DeviceLanguageCode()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var localeClass = new AndroidJavaClass("java.util.Locale"))
                using (AndroidJavaObject locale = localeClass.CallStatic<AndroidJavaObject>("getDefault"))
                    return locale.Call<string>("getLanguage");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Loc: could not read the phone language: {e.Message}");
            }
#endif
            return Application.systemLanguage == SystemLanguage.Russian ? Russian : English;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            entries = null;
            language = null;
        }
    }
}
