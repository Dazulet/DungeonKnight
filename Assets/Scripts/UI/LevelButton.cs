using UnityEngine;
using UnityEngine.UI;

namespace DungeonKnight
{
    public class LevelButton : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] Text title;
        [SerializeField] Text detail;
        [SerializeField] Color lockedTextColor = new Color(0.55f, 0.5f, 0.55f);

        Color unlockedTextColor;

        public Button Button => button;

        void Awake()
        {
            RefCheck.Valid(this, button, nameof(button));
            RefCheck.Valid(this, title, nameof(title));
            RefCheck.Valid(this, detail, nameof(detail));
            if (title != null) unlockedTextColor = title.color;
        }

        public void Show(LevelData level, bool unlocked, LevelRecord record)
        {
            if (button != null) button.interactable = unlocked;
            if (title != null)
            {
                LocalizedText.Show(title, "level.title", level.levelNumber);
                title.color = unlocked ? unlockedTextColor : lockedTextColor;
            }
            if (detail == null) return;
            detail.color = unlocked ? unlockedTextColor : lockedTextColor;
            if (!unlocked)
            {
                LocalizedText.Show(detail, "level.locked");
                return;
            }
            int limit = Mathf.RoundToInt(level.timeLimit);
            string time = $"{limit / 60}:{limit % 60:00}";
            if (record != null) LocalizedText.Show(detail, "level.detail_best", level.EnemyCount, time, record.bestScore);
            else LocalizedText.Show(detail, "level.detail_new", level.EnemyCount, time);
        }
    }
}
