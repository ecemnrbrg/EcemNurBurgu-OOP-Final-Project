using UnityEngine;

public class GameUI : ScreenUI
{
    [SerializeField] private PlayerController player;
    [SerializeField] private DeliveryPoint market;
    [SerializeField] private Color barBackColor = new Color(0.96f, 0.87f, 0.91f);

    protected override void DrawScreen(float width)
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        float energyPercent = player.Energy / player.MaxEnergy;

        DrawPill(new Rect(20, 16, 230, 42), $"Order: {market.CurrentOrder.GetDescription()}", panelColor);
        DrawPill(new Rect(width - 270, 16, 150, 42), $"Score: {player.Score}", panelColor);

        DrawBox(new Rect(width / 2 - 170, 16, 340, 42), panelColor);
        DrawBox(new Rect(width / 2 - 160, 25, 320, 24), barBackColor);
        DrawBox(new Rect(width / 2 - 160, 25, 320 * energyPercent, 24), barColor);
        DrawText(new Rect(width / 2 - 160, 25, 320, 24), $"Energy: {Mathf.CeilToInt(player.Energy)}", 18);

        DrawPill(new Rect(width / 2 - 85, 672, 170, 34), "SPACE: magnet", panelColor);
        DrawBasketBubble();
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
}
