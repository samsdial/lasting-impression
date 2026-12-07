# Etapa 5 · PR 5 · Sofi

**Rama:** `stage5-sofi-end-screen`  
**Depende de:** PRs 1, 2 y 3 fusionados (usa GameBootstrap.RestartGame, SoundNames.Victory/Defeat y PlayerInput.RestartPressed).

## Archivos

- `guardianesDelHumedal/Assets/Scripts/UI/EndScreenController.cs` (nuevo)

## Pasos para subirlo

```bash
git checkout main
git pull origin main
git checkout -b stage5-sofi-end-screen
```

1. Copia cada script de abajo en su ruta (reemplaza todo el contenido del archivo).
2. Abre Unity, espera a que compile y revisa que la consola no tenga errores rojos.

```bash
git add guardianesDelHumedal/Assets
git commit -m "feat: add accessible victory and defeat end screen"
git push -u origin stage5-sofi-end-screen
```

Luego en GitHub: **Compare & pull request** hacia `main`, con este título y descripción.

**Título del PR:** `Add the accessible victory and defeat end screen`

**Descripción del PR:**

```markdown
## Summary
New `EndScreenController`: shows the result with text and color (not color alone), a message, the statistics (trash, seeds, time) and how to play again with keyboard or gamepad. It plays the victory or defeat sound with its subtitle and freezes the game behind the screen. All texts sit on the dark HUD panel (contrast at least 7:1).

## Stage 5 task
End-game logic: victory, defeat, restart and level completed, with visual and audio feedback.

## How to test
Press Play: no errors in the console. The screen is shown after the integration PR.
```

## Código

### `guardianesDelHumedal/Assets/Scripts/UI/EndScreenController.cs`

```csharp
using System.Collections;
using GuardiansOfTheWetland.Audio;
using GuardiansOfTheWetland.Core;
using GuardiansOfTheWetland.Player;
using UnityEngine;
using UnityEngine.UI;

namespace GuardiansOfTheWetland.UI
{
    /// <summary>
    /// End-of-game screen (Stage 5). It appears when the GameSession ends with a
    /// victory (level completed) or a defeat (no water drops left) and shows:
    /// - A title whose text AND color tell the result (not color alone, WCAG 1.4.1).
    /// - A short message about the wetland and the player's statistics.
    /// - How to play again with keyboard or gamepad (no mouse needed, WCAG 2.1.1).
    /// Every result also plays its own sound with a subtitle (visual + audio feedback).
    /// The game is frozen (time scale 0) while the screen is visible.
    /// </summary>
    public class EndScreenController : MonoBehaviour
    {
        private const int TitleFontSize = 64;
        private const int BodyFontSize = 34;
        private const int HintFontSize = 30;

        // Seconds the restart keys are ignored after the screen appears,
        // so a jump button that was already being pressed does not restart by accident.
        private const float InputDelaySeconds = 0.75f;

        // Size of the central panel, in reference pixels.
        private static readonly Vector2 PanelSize = new Vector2(1100f, 560f);

        private GameObject overlay;
        private Text titleText;
        private Text messageText;
        private Text statsText;
        private float acceptInputAt;
        private bool isVisible;

        /// <summary>
        /// Builds the (hidden) end screen inside the HUD canvas and listens for the end of the game.
        /// </summary>
        public void Initialize(Canvas canvas)
        {
            BuildScreen(canvas.transform);
            overlay.SetActive(false);

            if (GameSession.Instance != null)
            {
                GameSession.Instance.GameEnded += OnGameEnded;
            }
        }

        private void OnDestroy()
        {
            // Stop listening so a destroyed screen is never called.
            if (GameSession.Instance != null)
            {
                GameSession.Instance.GameEnded -= OnGameEnded;
            }
        }

        private void Update()
        {
            // Restart keys only work while the screen is visible and after the short delay.
            if (isVisible && Time.unscaledTime >= acceptInputAt && PlayerInput.RestartPressed())
            {
                GameBootstrap.RestartGame();
            }
        }

        private void OnGameEnded(GameState finalState)
        {
            StartCoroutine(ShowRoutine(finalState));
        }

        /// <summary>
        /// Waits a moment, then plays the result sound, fills the texts and freezes the game.
        /// </summary>
        private IEnumerator ShowRoutine(GameState finalState)
        {
            bool isVictory = finalState == GameState.Won;

            // Real-time wait: it still works if something else changed the time scale.
            float delay = isVictory ? 0f : GameConfig.DefeatScreenDelaySeconds;
            yield return new WaitForSecondsRealtime(delay);

            // Audio feedback (with its subtitle, played by the AudioManager).
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySfx(isVictory ? SoundNames.Victory : SoundNames.Defeat);
            }

            FillTexts(isVictory);

            overlay.SetActive(true);
            isVisible = true;
            acceptInputAt = Time.unscaledTime + InputDelaySeconds;

            // Freeze the level behind the screen.
            Time.timeScale = 0f;
        }

        /// <summary>
        /// Writes the title, message and statistics for the given result.
        /// </summary>
        private void FillTexts(bool isVictory)
        {
            // Text and color both change, so the result is clear without seeing colors.
            if (isVictory)
            {
                titleText.text = "¡VICTORIA! Nivel 1 de 1 completado";
                titleText.color = GameConfig.EndScreenVictory;
                messageText.text = "Limpiaste el humedal y la tingua bogotana regresó a su hogar.";
            }
            else
            {
                titleText.text = "DERROTA: te quedaste sin gotas de agua";
                titleText.color = GameConfig.EndScreenDefeat;
                messageText.text = "El humedal todavía te necesita. ¡Inténtalo de nuevo, guardián!";
            }

            GameSession session = GameSession.Instance;

            // The statistics are shown only when there is a session to read them from.
            if (session != null)
            {
                statsText.text =
                    $"Basura: {session.TrashCollected}/{session.TrashTotal}    " +
                    $"Semillas: {session.SeedsCollected}/{session.SeedsTotal}    " +
                    $"Tiempo: {FormatTime(session.ElapsedSeconds)}";
            }
        }

        /// <summary>
        /// Converts seconds into a "minutes:seconds" text, for example 95 -> "1:35".
        /// </summary>
        public static string FormatTime(float seconds)
        {
            int totalSeconds = Mathf.Max(0, Mathf.FloorToInt(seconds));
            int minutes = totalSeconds / 60;
            int remainingSeconds = totalSeconds % 60;
            return $"{minutes}:{remainingSeconds:00}";
        }

        /// <summary>
        /// Creates the dark overlay, the central panel and its four texts.
        /// </summary>
        private void BuildScreen(Transform root)
        {
            // Full-screen overlay that dims the level behind the panel.
            overlay = new GameObject("EndScreenOverlay", typeof(RectTransform));
            overlay.transform.SetParent(root, false);

            Image overlayImage = overlay.AddComponent<Image>();
            overlayImage.color = GameConfig.EndScreenOverlay;

            RectTransform overlayRect = (RectTransform)overlay.transform;
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            overlayRect.offsetMin = Vector2.zero;
            overlayRect.offsetMax = Vector2.zero;

            // Opaque dark panel: every text sits on it (contrast of at least 7:1).
            Vector2 center = new Vector2(0.5f, 0.5f);
            RectTransform panel = UiFactory.CreatePanel(overlay.transform, "EndScreenPanel",
                GameConfig.HudPanel, center, center, Vector2.zero, PanelSize);

            titleText = CreateRow(panel, "EndTitle", TitleFontSize, GameConfig.HudText, 40f, 100f);
            titleText.fontStyle = FontStyle.Bold;

            messageText = CreateRow(panel, "EndMessage", BodyFontSize, GameConfig.HudText, 170f, 100f);
            statsText = CreateRow(panel, "EndStats", BodyFontSize, GameConfig.HudAccent, 300f, 60f);

            Text hintText = CreateRow(panel, "EndHint", HintFontSize, GameConfig.HudText, 420f, 90f);
            hintText.text = "Pulsa R o Enter (teclado), Start o A (control) para jugar de nuevo";
        }

        /// <summary>
        /// Creates one centered text row inside the panel.
        /// </summary>
        /// <param name="top">Distance from the top of the panel, in reference pixels.</param>
        /// <param name="height">Height of the row, in reference pixels.</param>
        private static Text CreateRow(RectTransform panel, string rowName, int fontSize,
            Color color, float top, float height)
        {
            // An invisible container decides the position; the text fills it.
            GameObject row = new GameObject(rowName + "Row", typeof(RectTransform));
            row.transform.SetParent(panel, false);

            RectTransform rect = (RectTransform)row.transform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -top);
            rect.sizeDelta = new Vector2(0f, height);

            return UiFactory.CreateText(row.transform, rowName, string.Empty, fontSize,
                color, TextAnchor.MiddleCenter);
        }
    }
}
```

feat: add accessible victory and defeat end screen
