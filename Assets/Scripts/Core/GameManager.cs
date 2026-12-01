using System;
using System.Collections;
using UnityEngine;

namespace DungeonKnight
{
    public enum GameState { Playing, Paused, GameOver, Victory }

    public class GameManager : MonoBehaviour
    {
        [SerializeField] PlayerHealth player;
        [SerializeField, Min(0f)] float gameOverDelay = 0.9f;
        [SerializeField, Min(0f)] float victoryDelay = 0.9f;

        bool playerDead;
        bool levelComplete;
        bool levelFailed;
        bool revived;

        bool IsOver => playerDead || levelComplete || levelFailed;

        public GameState State { get; private set; } = GameState.Playing;
        public event Action<GameState> StateChanged;
        public bool CanRevive => playerDead && !revived && State == GameState.GameOver && player != null;

        void Awake()
        {
            Time.timeScale = 1f;
            RefCheck.Valid(this, player, nameof(player));
        }

        void OnEnable()
        {
            if (player != null) player.Died += OnPlayerDied;
        }

        void OnDisable()
        {
            if (player != null) player.Died -= OnPlayerDied;
        }

        void OnDestroy()
        {
            Time.timeScale = 1f;
        }

        public void SetPaused(bool paused)
        {
            if (IsOver || State == GameState.GameOver) return;
            GameState target = paused ? GameState.Paused : GameState.Playing;
            if (target == State) return;
            State = target;
            Time.timeScale = paused ? 0f : 1f;
            StateChanged?.Invoke(State);
        }

        public void TogglePause() => SetPaused(State == GameState.Playing);

        public void Restart() => SceneLoader.ReloadCurrent();

        public void ReturnToMenu() => SceneLoader.Load(SceneNames.MainMenu);

        void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus && State == GameState.Playing) SetPaused(true);
        }

        public bool CompleteLevel()
        {
            if (IsOver) return false;
            levelComplete = true;
            GameAudio.Play(SoundId.Victory);
            if (State == GameState.Paused) SetPausedUnchecked(GameState.Playing);
            StartCoroutine(VictoryAfterDelay());
            return true;
        }

        IEnumerator VictoryAfterDelay()
        {
            yield return new WaitForSecondsRealtime(victoryDelay);
            SetPausedUnchecked(GameState.Victory);
        }

        public bool FailLevel()
        {
            if (IsOver) return false;
            levelFailed = true;
            GameAudio.Play(SoundId.Defeat);
            if (State == GameState.Paused) SetPausedUnchecked(GameState.Playing);
            StartCoroutine(GameOverAfterDelay());
            return true;
        }

        public bool Revive()
        {
            if (!CanRevive) return false;
            revived = true;
            playerDead = false;
            player.Revive();
            SetPausedUnchecked(GameState.Playing);
            return true;
        }

        void OnPlayerDied()
        {
            if (IsOver) return;
            playerDead = true;
            GameAudio.Play(SoundId.Defeat);
            if (State == GameState.Paused) SetPausedUnchecked(GameState.Playing);
            StartCoroutine(GameOverAfterDelay());
        }

        IEnumerator GameOverAfterDelay()
        {
            yield return new WaitForSecondsRealtime(gameOverDelay);
            SetPausedUnchecked(GameState.GameOver);
            Time.timeScale = 0f;
        }

        void SetPausedUnchecked(GameState state)
        {
            State = state;
            Time.timeScale = state == GameState.Playing ? 1f : 0f;
            StateChanged?.Invoke(State);
        }
    }
}
