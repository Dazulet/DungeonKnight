using UnityEngine;
using UnityEngine.UI;

namespace DungeonKnight
{
    [RequireComponent(typeof(Text))]
    public class LocalizedText : MonoBehaviour
    {
        [SerializeField] string key;
        [SerializeField] bool fitWidth = true;
        [SerializeField, Range(0.5f, 1f)] float widthShare = 0.92f;
        [SerializeField, Min(1)] int minFontSize = 18;

        Text label;
        int baseFontSize;
        object[] args;

        public string Key => key;
        public Text Label
        {
            get
            {
                if (label == null)
                {
                    label = GetComponent<Text>();
                    baseFontSize = label.fontSize;
                }
                return label;
            }
        }

        void OnEnable()
        {
            Loc.Changed += Refresh;
            Refresh();
        }

        void OnDisable() => Loc.Changed -= Refresh;

        public void SetKey(string newKey, params object[] newArgs)
        {
            key = newKey;
            args = newArgs;
            Refresh();
        }

        public void Refresh()
        {
            if (string.IsNullOrEmpty(key)) return;
            Label.text = args != null && args.Length > 0 ? Loc.Format(key, args) : Loc.Get(key);
            Fit();
        }

        void Fit()
        {
            if (!fitWidth) return;
            Text text = Label;
            text.fontSize = baseFontSize;
            float width = text.rectTransform.rect.width * widthShare;
            if (width <= 0f) return;
            float preferred = text.preferredWidth;
            if (preferred <= width) return;
            text.fontSize = Mathf.Max(minFontSize, Mathf.FloorToInt(baseFontSize * width / preferred));
        }

        public static void Show(Text text, string key, params object[] args)
        {
            if (text == null) return;
            LocalizedText localized = text.GetComponent<LocalizedText>();
            if (localized == null) localized = text.gameObject.AddComponent<LocalizedText>();
            localized.SetKey(key, args);
        }
    }
}
