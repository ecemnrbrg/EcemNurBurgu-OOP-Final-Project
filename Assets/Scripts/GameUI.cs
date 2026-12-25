using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Color panelColor = new Color(1f, 0.95f, 0.97f);
    [SerializeField] private Color barColor = new Color(1f, 0.55f, 0.72f);
    [SerializeField] private Color textColor = new Color(0.42f, 0.28f, 0.48f);

    private void OnGUI()
    {
        float energyPercent = player.Energy / player.MaxEnergy;

        DrawBox(new Rect(20, 20, 340, 160), panelColor);
        DrawText(new Rect(40, 30, 300, 36), $"Energy: {Mathf.CeilToInt(player.Energy)} / {player.MaxEnergy}");
        DrawBox(new Rect(40, 70, 300, 20), Color.white);
        DrawBox(new Rect(40, 70, 300 * energyPercent, 20), barColor);
        DrawText(new Rect(40, 98, 300, 36), $"Score: {player.Score}");
        DrawText(new Rect(40, 134, 300, 36), "SPACE = magnet");

        if (!player.HasEnergy)
        {
            DrawBox(new Rect(Screen.width / 2 - 170, Screen.height / 2 - 60, 340, 120), panelColor);
            DrawText(new Rect(Screen.width / 2 - 140, Screen.height / 2 - 42, 300, 36), "Game over!");
            DrawText(new Rect(Screen.width / 2 - 140, Screen.height / 2 + 2, 300, 36), $"Final score: {player.Score}");
        }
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
