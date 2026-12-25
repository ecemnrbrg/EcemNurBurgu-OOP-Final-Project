using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private int fruitGoal = 12;
    [SerializeField] private Color panelColor = new Color(1f, 0.97f, 0.98f);
    [SerializeField] private Color barColor = new Color(1f, 0.62f, 0.76f);
    [SerializeField] private Color barBackColor = new Color(0.96f, 0.87f, 0.91f);
    [SerializeField] private Color textColor = new Color(0.42f, 0.28f, 0.48f);

    private float scale;

    private void OnGUI()
    {
        scale = Screen.height / 720f;
        float width = Screen.width / scale;
        float energyPercent = player.Energy / player.MaxEnergy;

        DrawPill(new Rect(20, 16, 180, 42), $"Market: {player.Basket.Delivered} / {fruitGoal}", panelColor);
        DrawPill(new Rect(width - 180, 16, 160, 42), $"Score: {player.Score}", panelColor);

        DrawPill(new Rect(width / 2 - 170, 16, 340, 42), "", panelColor);
        DrawBox(new Rect(width / 2 - 160, 25, 320, 24), barBackColor);
        DrawBox(new Rect(width / 2 - 160, 25, 320 * energyPercent, 24), barColor);
        DrawText(new Rect(width / 2 - 160, 25, 320, 24), $"Energy: {Mathf.CeilToInt(player.Energy)}");

        DrawPill(new Rect(width / 2 - 85, 672, 170, 34), "SPACE: magnet", panelColor);
        DrawBasketBubble();

        if (player.Basket.Delivered >= fruitGoal)
        {
            DrawResult("You win!", width);
        }
        else if (!player.HasEnergy)
        {
            DrawResult("Game over!", width);
        }
    }

    private void DrawBasketBubble()
    {
        Vector3 point = Camera.main.WorldToScreenPoint(player.transform.position + Vector3.up * 1.5f);
        float x = point.x / scale;
        float y = (Screen.height - point.y) / scale;

        if (player.Basket.IsFull)
        {
            DrawPill(new Rect(x - 95, y - 40, 190, 34), "Full! Go to market", barColor);
        }
        else
        {
            DrawPill(new Rect(x - 36, y - 40, 72, 34), player.Basket.GetDescription(), panelColor);
        }
    }

    private void DrawResult(string title, float width)
    {
        DrawBox(new Rect(width / 2 - 150, 290, 300, 130), panelColor);
        DrawText(new Rect(width / 2 - 150, 310, 300, 40), title);
        DrawText(new Rect(width / 2 - 150, 355, 300, 40), $"Final score: {player.Score}");
    }

    private void DrawPill(Rect area, string text, Color color)
    {
        DrawBox(area, color);
        DrawText(area, text);
    }

    private void DrawBox(Rect area, Color color)
    {
        Rect box = ScaleRect(area);
        float corner = Mathf.Min(box.width, box.height, 48f * scale) / 2f;
        GUI.DrawTexture(box, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, corner);
    }

    private void DrawText(Rect area, string text)
    {
        GUI.skin.label.fontSize = Mathf.RoundToInt(18 * scale);
        GUI.skin.label.fontStyle = FontStyle.Bold;
        GUI.skin.label.alignment = TextAnchor.MiddleCenter;
        GUI.skin.label.normal.textColor = textColor;
        GUI.Label(ScaleRect(area), text);
    }

    private Rect ScaleRect(Rect area)
    {
        return new Rect(area.x * scale, area.y * scale, area.width * scale, area.height * scale);
    }
}
