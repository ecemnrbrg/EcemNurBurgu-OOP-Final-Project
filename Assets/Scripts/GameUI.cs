using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField] private PlayerController player;

    private void OnGUI()
    {
        GUI.skin.label.fontSize = 28;
        GUI.Label(new Rect(20, 20, 600, 40), $"Energy: {Mathf.CeilToInt(player.Energy)} / {player.MaxEnergy}");
        GUI.Label(new Rect(20, 60, 600, 40), $"Score: {player.Score}");
        GUI.Label(new Rect(20, 100, 600, 40), "SPACE = magnet");

        if (!player.HasEnergy)
        {
            GUI.Label(new Rect(20, 140, 800, 40), $"No energy left. Game over! Final score: {player.Score}");
        }
    }
}
