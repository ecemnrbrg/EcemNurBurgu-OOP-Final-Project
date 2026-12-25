using UnityEngine;
using UnityEngine.InputSystem;

public abstract class ScreenUI : MonoBehaviour
{
    [SerializeField] protected Color panelColor = new Color(1f, 0.97f, 0.98f);
    [SerializeField] protected Color barColor = new Color(1f, 0.62f, 0.76f);
    [SerializeField] private Color hoverColor = new Color(1f, 0.74f, 0.84f);
    [SerializeField] private Color textColor = new Color(0.42f, 0.28f, 0.48f);

    protected float scale;

    private void OnGUI()
    {
        scale = Screen.height / 720f;
        DrawScreen(Screen.width / scale);
    }

    protected abstract void DrawScreen(float width);

    protected bool DrawButton(Rect area, string text)
    {
        Vector2 mouse = Mouse.current.position.ReadValue();
        mouse.y = Screen.height - mouse.y;
        bool isOver = ScaleRect(area).Contains(mouse);

        if (isOver)
        {
            DrawPill(area, text, hoverColor);
        }
        else
        {
            DrawPill(area, text, barColor);
        }

        return isOver && Mouse.current.leftButton.wasPressedThisFrame && Event.current.type == EventType.Repaint;
    }

    protected void DrawPill(Rect area, string text, Color color)
    {
        DrawBox(area, color);
        DrawText(area, text, 18);
    }

    protected void DrawBox(Rect area, Color color)
    {
        Rect box = ScaleRect(area);
        float corner = Mathf.Min(box.width, box.height, 48f * scale) / 2f;
        GUI.DrawTexture(box, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, corner);
    }

    protected void DrawText(Rect area, string text, int size)
    {
        GUI.skin.label.fontSize = Mathf.RoundToInt(size * scale);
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
