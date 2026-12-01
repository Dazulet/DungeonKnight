using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DungeonKnight
{
    public class GameOverPanel : MonoBehaviour
    {
        [SerializeField] GameManager game;
        [SerializeField] ScoreManager score;
        [SerializeField] LevelGoal goal;
        [SerializeField] GameState showOn = GameState.GameOver;
        [SerializeField] GameObject panel;
        [SerializeField] Text resultText;
        [SerializeField] Button retryButton;
        [SerializeField] Button nextButton;
        [SerializeField] Button menuButton;
        [SerializeField] Button extraLifeButton;

        bool leaving;

        void Awake()
        {
            RefCheck.Valid(this, game, nameof(game));
            RefCheck.Valid(this, panel, nameof(panel));
            if (retryButton != null) retryButton.onClick.AddListener(() => Leave(game.Restart));
            if (menuButton != null) menuButton.onClick.AddListener(() => Leave(game.ReturnToMenu));
            if (nextButton != null) nextButton.onClick.AddListener(() => Leave(() => LevelSession.TryStart(NextLevel())));
            if (extraLifeButton != null) extraLifeButton.onClick.AddListener(WatchAdForLife);
            if (panel != null) panel.SetActive(false);
        }

        void OnEnable()
        {
            if (game != null) game.StateChanged += OnStateChanged;
            Ads.StatusChanged += RefreshExtraLife;
        }

        void OnDisable()
        {
            if (game != null) game.StateChanged -= OnStateChanged;
            Ads.StatusChanged -= RefreshExtraLife;
        }

        void OnStateChanged(GameState state)
        {
            if (panel == null) return;
            if (state != showOn)
            {
                panel.SetActive(false);
                return;
            }
            leaving = false;
            if (resultText != null) ShowResult();
            bool hasNext = nextButton != null && NextLevel() != null;
            if (nextButton != null) nextButton.gameObject.SetActive(hasNext);
            panel.SetActive(true);
            RefreshExtraLife();
            Button selected = hasNext ? nextButton : retryButton;
            if (selected != null && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(selected.gameObject);
        }

        public bool ExtraLifeOffered => extraLifeButton != null && extraLifeButton.gameObject.activeSelf;

        void RefreshExtraLife()
        {
            if (extraLifeButton == null) return;
            bool offer = panel != null && panel.activeSelf && game != null && game.CanRevive && Ads.RewardedReady && !leaving;
            extraLifeButton.gameObject.SetActive(offer);
        }

        public void WatchAdForLife()
        {
            if (leaving || game == null || !game.CanRevive) return;
            if (!Ads.ShowRewarded(GiveExtraLife, RefreshExtraLife)) RefreshExtraLife();
        }

        void GiveExtraLife()
        {
            if (game != null && game.Revive()) GameAudio.Play(SoundId.CoinPickup);
        }

        void Leave(Action go)
        {
            if (leaving || Ads.ShowingFullScreen) return;
            leaving = true;
            RefreshExtraLife();
            Ads.ShowInterstitialThen(go);
        }

        void ShowResult()
        {
            int points = score != null ? score.Score : 0;
            if (goal == null)
            {
                LocalizedText.Show(resultText, "result.endless", points, score != null ? score.Coins : 0);
                return;
            }
            if (goal.TimedOut)
            {
                LocalizedText.Show(resultText, "result.timeup", goal.Try, points);
                return;
            }
            int seconds = Mathf.FloorToInt(goal.ElapsedTime);
            LocalizedText.Show(resultText, "result.time", $"{seconds / 60}:{seconds % 60:00}", goal.Try, points);
        }

        LevelData NextLevel()
        {
            if (goal == null || goal.Level == null || !goal.IsComplete) return null;
            LevelCatalog catalog = LevelCatalog.Instance;
            LevelData next = catalog != null ? catalog.Find(goal.Level.levelNumber + 1) : null;
            return next != null && SaveManager.IsUnlocked(next.levelNumber) ? next : null;
        }
    }
}
