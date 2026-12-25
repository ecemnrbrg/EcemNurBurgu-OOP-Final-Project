using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameMenu : ScreenUI
{
    [SerializeField] private PlayerController player;
    [SerializeField] private DeliveryPoint market;

    private bool isStarted;
    private bool isPaused;

    private void Start()
    {
        Time.timeScale = 0f;
    }

    private void Update()
    {
        if (isStarted && player.HasEnergy && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SetPaused(!isPaused);
        }
    }

    protected override void DrawScreen(float width)
    {
        if (!isStarted)
        {
            DrawStartScreen(width);
        }
        else if (!player.HasEnergy)
        {
            DrawGameOver(width);
        }
        else if (isPaused)
        {
            DrawPauseScreen(width);
        }
        else if (DrawButton(new Rect(width - 110, 16, 90, 42), "Menu"))
        {
            SetPaused(true);
        }
    }

    private void DrawStartScreen(float width)
    {
        DrawBox(new Rect(width / 2 - 250, 60, 500, 180), panelColor);
        DrawText(new Rect(width / 2 - 250, 72, 500, 70), "Fruit Rush", 52);
        DrawText(new Rect(width / 2 - 250, 145, 500, 30), "Pick fruits and bring the market its order!", 18);
        DrawText(new Rect(width / 2 - 250, 180, 500, 30), "W A S D: walk     SPACE: magnet     ESC: menu", 16);

        if (DrawButton(new Rect(width / 2 - 110, 560, 220, 60), "Start"))
        {
            isStarted = true;
            SetPaused(false);
        }
    }

    private void DrawPauseScreen(float width)
    {
        DrawBox(new Rect(width / 2 - 170, 190, 340, 290), panelColor);
        DrawText(new Rect(width / 2 - 170, 205, 340, 60), "Menu", 36);

        if (DrawButton(new Rect(width / 2 - 110, 285, 220, 54), "Continue"))
        {
            SetPaused(false);
        }

        if (DrawButton(new Rect(width / 2 - 110, 365, 220, 54), "Main menu"))
        {
            Restart();
        }
    }

    private void DrawGameOver(float width)
    {
        DrawBox(new Rect(width / 2 - 170, 190, 340, 290), panelColor);
        DrawText(new Rect(width / 2 - 170, 205, 340, 60), "Game over!", 36);
        DrawText(new Rect(width / 2 - 170, 275, 340, 36), $"Score: {player.Score}", 22);
        DrawText(new Rect(width / 2 - 170, 315, 340, 36), $"Orders: {market.CompletedOrders}", 22);

        if (DrawButton(new Rect(width / 2 - 110, 385, 220, 54), "Play again"))
        {
            Restart();
        }
    }

    private void SetPaused(bool paused)
    {
        isPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
    }

    private void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
