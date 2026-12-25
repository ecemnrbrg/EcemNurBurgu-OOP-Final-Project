using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private int fruitGoal = 12;
    [SerializeField] private Color panelColor = new Color(1f, 0.95f, 0.97f);
    [SerializeField] private Color barColor = new Color(1f, 0.55f, 0.72f);
    [SerializeField] private Color textColor = new Color(0.42f, 0.28f, 0.48f);

    private void OnGUI()
    {
        float energyPercent = player.Energy / player.MaxEnergy;

        DrawBox(new Rect(20, 20, 340, 232), panelColor);
        DrawText(new Rect(40, 30, 300, 36), $"Energy: {Mathf.CeilToInt(player.Energy)} / {player.MaxEnergy}");
        DrawBox(new Rect(40, 70, 300, 20), Color.white);
        DrawBox(new Rect(40, 70, 300 * energyPercent, 20), barColor);
        DrawText(new Rect(40, 98, 300, 36), $"Score: {player.Score}");
        DrawText(new Rect(40, 134, 300, 36), player.Basket.GetDescription());
        DrawText(new Rect(40, 170, 300, 36), $"Delivered: {player.Basket.Delivered} / {fruitGoal}");
        DrawText(new Rect(40, 206, 300, 36), "SPACE = magnet");

        if (player.Basket.Delivered >= fruitGoal)
        {
            DrawResult("You win!");
        }
        else if (!player.HasEnergy)
        {
            DrawResult("Game over!");
        }
        else if (player.Basket.IsFull)
        {
            DrawBox(new Rect(20, 264, 340, 52), barColor);
            DrawText(new Rect(40, 272, 300, 36), "Basket full! Go to market");
        }
    }

    private void DrawResult(string title)
    {
        float x = Screen.width / 2 - 170;
        float y = Screen.height / 2 - 60;

        DrawBox(new Rect(x, y, 340, 120), panelColor);
        DrawText(new Rect(x + 30, y + 18, 300, 36), title);
        DrawText(new Rect(x + 30, y + 62, 300, 36), $"Final score: {player.Score}");
    }

    private void DrawBox(Rect area, Color color)
    {
        GUI.DrawTexture(area, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, 10);
    }

    private void DrawText(Rect area, string text)
    {
        GUI.skin.label.fontSize = 24;
        GUI.skin.label.fontStyle = FontStyle.Bold;
        GUI.skin.label.normal.textColor = textColor;
        GUI.Label(area, text);
    }
}
