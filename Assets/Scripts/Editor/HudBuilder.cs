using UnityEngine;
using UnityEngine.UI;

namespace DungeonKnight.EditorTools
{
    public static class HudBuilder
    {
        public readonly struct Result
        {
            public readonly MobileJoystick Joystick;
            public readonly MobileShootButton ShootButton;

            public Result(MobileJoystick joystick, MobileShootButton shootButton)
            {
                Joystick = joystick;
                ShootButton = shootButton;
            }
        }

        static readonly Vector2 MenuButtonSize = new Vector2(560f, 140f);
        static readonly Vector2 PauseButtonSize = new Vector2(560f, 120f);
        static readonly Vector2 ToggleButtonSize = new Vector2(360f, 110f);

        public static Result Build(GameManager game, ScoreManager score, PlayerHealth player, LevelGoal goal = null)
        {
            Canvas canvas = UiFactory.Canvas("HUD Canvas");
            RectTransform safe = UiFactory.SafeArea(canvas.transform);

            Sprite heartFull = BuilderUtil.Sprite("UI/heart_full");
            Sprite heartEmpty = BuilderUtil.Sprite("UI/heart_empty");
            var hearts = new Image[3];
            for (int i = 0; i < hearts.Length; i++)
            {
                RectTransform heart = UiFactory.Rect(safe, $"Heart {i + 1}", UiFactory.TopLeft,
                    new Vector2(40f + i * 108f, -40f), new Vector2(96f, 96f));
                hearts[i] = UiFactory.Image(heart, heartFull);
            }

            RectTransform scorePanel = UiFactory.Rect(safe, "Score Panel", UiFactory.TopCenter, new Vector2(0f, -30f), new Vector2(480f, 120f));
            UiFactory.Image(scorePanel, BuilderUtil.Sprite("UI/ui_panel"));
            var left = new Vector2(0f, 0.5f);
            Text scoreText = UiFactory.Text(scorePanel, "Score", "000000", 60, left, new Vector2(28f, 0f),
                new Vector2(240f, 80f), TextAnchor.MiddleLeft);
            UiFactory.Image(UiFactory.Rect(scorePanel, "Coin Icon", left, new Vector2(280f, 0f), new Vector2(56f, 56f)),
                BuilderUtil.Sprite("UI/coin_icon"));
            Text coinText = UiFactory.Text(scorePanel, "Coins", "x0", 50, left, new Vector2(344f, 0f),
                new Vector2(110f, 80f), TextAnchor.MiddleLeft, UiFactory.Gold);

            Text fpsText = UiFactory.Text(safe, "Fps Counter", "FPS --", 34, UiFactory.TopLeft, new Vector2(40f, -150f),
                new Vector2(560f, 50f), TextAnchor.MiddleLeft, UiFactory.Gold);
            var fps = fpsText.gameObject.AddComponent<FpsCounter>();
            BuilderUtil.Set(fps, "label", fpsText);

            Button pauseButton = UiFactory.IconButton(safe, "Pause Button", BuilderUtil.Sprite("UI/pause_icon"),
                UiFactory.TopRight, new Vector2(-40f, -40f), new Vector2(140f, 140f), new Vector2(64f, 64f));

            RectTransform joystickZone = UiFactory.Rect(safe, "Joystick", UiFactory.BottomLeft, Vector2.zero, new Vector2(520f, 520f));
            UiFactory.TouchZone(joystickZone);
            RectTransform stickBase = UiFactory.Rect(joystickZone, "Base", UiFactory.BottomLeft, new Vector2(250f, 250f),
                new Vector2(360f, 360f), UiFactory.Center);
            Image baseImage = UiFactory.Image(stickBase, BuilderUtil.Sprite("UI/joystick_base"));
            RectTransform knob = UiFactory.Rect(stickBase, "Knob", UiFactory.Center, Vector2.zero, new Vector2(150f, 150f));
            UiFactory.Image(knob, BuilderUtil.Sprite("UI/joystick_knob"));
            var joystick = joystickZone.gameObject.AddComponent<MobileJoystick>();
            BuilderUtil.Set(joystick, "stickBase", stickBase);
            BuilderUtil.Set(joystick, "knob", knob);
            BuilderUtil.Set(joystick, "baseGraphic", baseImage);

            RectTransform shootZone = UiFactory.Rect(safe, "Shoot Button", UiFactory.BottomRight, new Vector2(-50f, 50f), new Vector2(300f, 300f));
            UiFactory.TouchZone(shootZone);
            RectTransform shootVisual = UiFactory.Rect(shootZone, "Visual", UiFactory.Center, Vector2.zero, new Vector2(260f, 260f));
            UiFactory.Image(shootVisual, BuilderUtil.Sprite("UI/shoot_base"));
            UiFactory.Image(UiFactory.Rect(shootVisual, "Icon", UiFactory.Center, Vector2.zero, new Vector2(128f, 128f)),
                BuilderUtil.Sprite("UI/shoot_icon"));
            var shoot = shootZone.gameObject.AddComponent<MobileShootButton>();
            BuilderUtil.Set(shoot, "visual", shootVisual);

            GameObject pauseOverlay = BuildPauseOverlay(canvas.transform, out Button resume, out Button restart, out Button pauseMenu,
                out Button effects, out Button fpsToggle, out Button poolToggle);
            GameObject gameOverOverlay = BuildGameOverOverlay(canvas.transform, out Text result, out Button extraLife, out Button retry,
                out Button gameOverMenu);

            Text goalText = null;
            Text timerText = null;
            if (goal != null)
            {
                goalText = UiFactory.Text(safe, "Goal", "TRY 1   ENEMIES 0", 44, UiFactory.TopRight, new Vector2(-200f, -60f),
                    new Vector2(620f, 80f), TextAnchor.MiddleRight);
                timerText = UiFactory.Text(safe, "Timer", "LEVEL 1   TIME 0:00", 44, UiFactory.TopRight, new Vector2(-200f, -130f),
                    new Vector2(620f, 70f), TextAnchor.MiddleRight);
                GameObject victoryOverlay = BuildVictoryOverlay(canvas.transform, out Text victoryResult, out Button next,
                    out Button again, out Button victoryMenu);
                var victory = canvas.gameObject.AddComponent<GameOverPanel>();
                BuilderUtil.Set(victory, "game", game);
                BuilderUtil.Set(victory, "score", score);
                BuilderUtil.Set(victory, "goal", goal);
                BuilderUtil.Set(victory, "showOn", (int)GameState.Victory);
                BuilderUtil.Set(victory, "panel", victoryOverlay);
                BuilderUtil.Set(victory, "resultText", victoryResult);
                BuilderUtil.Set(victory, "retryButton", again);
                BuilderUtil.Set(victory, "nextButton", next);
                BuilderUtil.Set(victory, "menuButton", victoryMenu);
            }

            var hud = canvas.gameObject.AddComponent<HudController>();
            BuilderUtil.Set(hud, "player", player);
            BuilderUtil.Set(hud, "score", score);
            BuilderUtil.Set(hud, "hearts", hearts);
            BuilderUtil.Set(hud, "heartFull", heartFull);
            BuilderUtil.Set(hud, "heartEmpty", heartEmpty);
            BuilderUtil.Set(hud, "scoreText", scoreText);
            BuilderUtil.Set(hud, "coinText", coinText);
            BuilderUtil.Set(hud, "goal", goal);
            BuilderUtil.Set(hud, "goalText", goalText);
            BuilderUtil.Set(hud, "timerText", timerText);

            var pause = canvas.gameObject.AddComponent<PauseManager>();
            BuilderUtil.Set(pause, "game", game);
            BuilderUtil.Set(pause, "pausePanel", pauseOverlay);
            BuilderUtil.Set(pause, "pauseButton", pauseButton);
            BuilderUtil.Set(pause, "resumeButton", resume);
            BuilderUtil.Set(pause, "restartButton", restart);
            BuilderUtil.Set(pause, "menuButton", pauseMenu);
            BuilderUtil.Set(pause, "effectsButton", effects);
            BuilderUtil.Set(pause, "effectsLabel", effects.GetComponentInChildren<Text>());
            BuilderUtil.Set(pause, "fpsButton", fpsToggle);
            BuilderUtil.Set(pause, "fpsLabel", fpsToggle.GetComponentInChildren<Text>());
            BuilderUtil.Set(pause, "poolButton", poolToggle);
            BuilderUtil.Set(pause, "poolLabel", poolToggle.GetComponentInChildren<Text>());
            BuilderUtil.Set(pause, "gameplayControls", new[] { joystickZone.gameObject, shootZone.gameObject, pauseButton.gameObject });

            var gameOver = canvas.gameObject.AddComponent<GameOverPanel>();
            BuilderUtil.Set(gameOver, "game", game);
            BuilderUtil.Set(gameOver, "score", score);
            BuilderUtil.Set(gameOver, "goal", goal);
            BuilderUtil.Set(gameOver, "panel", gameOverOverlay);
            BuilderUtil.Set(gameOver, "resultText", result);
            BuilderUtil.Set(gameOver, "retryButton", retry);
            BuilderUtil.Set(gameOver, "menuButton", gameOverMenu);
            BuilderUtil.Set(gameOver, "extraLifeButton", extraLife);

            return new Result(joystick, shoot);
        }

        static RectTransform Overlay(Transform canvas, string name, Color dim, string title, Color titleColor, float height = 760f)
        {
            RectTransform overlay = UiFactory.Stretch(canvas, name);
            UiFactory.Image(overlay, null, dim, raycast: true);
            RectTransform panel = UiFactory.Rect(overlay, "Panel", UiFactory.Center, Vector2.zero, new Vector2(800f, height));
            UiFactory.Image(panel, BuilderUtil.Sprite("UI/ui_panel"));
            UiFactory.Text(panel, "Title", title, 90, UiFactory.Center, new Vector2(0f, height * 0.5f - 110f), new Vector2(760f, 120f),
                color: titleColor, outline: 6f);
            return panel;
        }

        static GameObject BuildPauseOverlay(Transform canvas, out Button resume, out Button restart, out Button menu,
            out Button effects, out Button fps, out Button pool)
        {
            RectTransform panel = Overlay(canvas, "Pause Overlay", new Color(0f, 0f, 0f, 0.7f), "pause.title", UiFactory.Gold, 840f);
            resume = UiFactory.Button(panel, "Resume Button", "pause.resume", UiFactory.Center, new Vector2(0f, 150f), PauseButtonSize);
            restart = UiFactory.Button(panel, "Restart Button", "pause.restart", UiFactory.Center, new Vector2(0f, 15f), PauseButtonSize);
            menu = UiFactory.Button(panel, "Main Menu Button", "common.main_menu", UiFactory.Center, new Vector2(0f, -120f), PauseButtonSize);
            effects = UiFactory.Button(panel, "Effects Button", "pause.effects_on", UiFactory.Center, new Vector2(-188f, -268f),
                ToggleButtonSize, 40);
            fps = UiFactory.Button(panel, "Fps Button", "pause.fps_off", UiFactory.Center, new Vector2(188f, -268f),
                ToggleButtonSize, 40);
            pool = UiFactory.Button(panel, "Pool Debug Button", "pause.pool_on", UiFactory.Center, new Vector2(0f, -360f),
                new Vector2(340f, 62f), 30);
            GameObject overlay = panel.parent.gameObject;
            overlay.SetActive(false);
            return overlay;
        }

        static GameObject BuildVictoryOverlay(Transform canvas, out Text result, out Button next, out Button again, out Button menu)
        {
            RectTransform panel = Overlay(canvas, "Victory Overlay", new Color(0.02f, 0.12f, 0.08f, 0.8f), "victory.title", UiFactory.Gold);
            result = UiFactory.Text(panel, "Result", "victory.cleared", 56, UiFactory.Center, new Vector2(0f, 130f),
                new Vector2(740f, 160f));
            result.lineSpacing = 1.3f;
            var size = new Vector2(MenuButtonSize.x, 110f);
            next = UiFactory.Button(panel, "Next Level Button", "victory.next", UiFactory.Center, new Vector2(0f, -20f), size);
            again = UiFactory.Button(panel, "Play Again Button", "victory.again", UiFactory.Center, new Vector2(0f, -150f), size);
            menu = UiFactory.Button(panel, "Main Menu Button", "common.main_menu", UiFactory.Center, new Vector2(0f, -280f), size);
            GameObject overlay = panel.parent.gameObject;
            overlay.SetActive(false);
            return overlay;
        }

        static GameObject BuildGameOverOverlay(Transform canvas, out Text result, out Button extraLife, out Button retry, out Button menu)
        {
            RectTransform panel = Overlay(canvas, "Game Over Overlay", new Color(0.16f, 0.02f, 0.05f, 0.8f), "gameover.title",
                new Color(1f, 0.42f, 0.42f), 860f);
            result = UiFactory.Text(panel, "Result", "SCORE 0\nCOINS 0", 56, UiFactory.Center, new Vector2(0f, 175f),
                new Vector2(740f, 150f));
            result.lineSpacing = 1.3f;
            var size = new Vector2(MenuButtonSize.x, 120f);
            extraLife = UiFactory.Button(panel, "Extra Life Button", "gameover.extra_life", UiFactory.Center, new Vector2(0f, 30f), size, 52);
            extraLife.GetComponent<Image>().color = new Color(1f, 0.86f, 0.45f);
            extraLife.gameObject.SetActive(false);
            retry = UiFactory.Button(panel, "Retry Button", "gameover.retry", UiFactory.Center, new Vector2(0f, -110f), size);
            menu = UiFactory.Button(panel, "Main Menu Button", "common.main_menu", UiFactory.Center, new Vector2(0f, -250f), size);
            GameObject overlay = panel.parent.gameObject;
            overlay.SetActive(false);
            return overlay;
        }
    }
}
