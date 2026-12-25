using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float maxEnergy = 100f;
    [SerializeField] private float energyLossPerSecond = 2f;

    private float energy;
    private int score;

    public float Energy
    {
        get { return energy; }
        set
        {
            if (value < 0f)
            {
                energy = 0f;
            }
            else if (value > maxEnergy)
            {
                energy = maxEnergy;
            }
            else
            {
                energy = value;
            }
        }
    }

    public int Score
    {
        get { return score; }
        set
        {
            if (value < 0)
            {
                score = 0;
            }
            else
            {
                score = value;
            }
        }
    }

    public bool HasEnergy
    {
        get { return energy > 0f; }
    }

    private void Start()
    {
        Energy = maxEnergy;
        Score = 0;
    }

    private void Update()
    {
        if (!HasEnergy)
        {
            return;
        }

        Vector3 direction = Vector3.zero;

        if (Keyboard.current.wKey.isPressed) { direction.z = 1f; }
        if (Keyboard.current.sKey.isPressed) { direction.z = -1f; }
        if (Keyboard.current.aKey.isPressed) { direction.x = -1f; }
        if (Keyboard.current.dKey.isPressed) { direction.x = 1f; }

        transform.Translate(direction * moveSpeed * Time.deltaTime);

        Energy -= energyLossPerSecond * Time.deltaTime;
    }

    private void OnGUI()
    {
        GUI.skin.label.fontSize = 28;
        GUI.Label(new Rect(20, 20, 600, 40), $"Energy: {Mathf.CeilToInt(Energy)} / {maxEnergy}");
        GUI.Label(new Rect(20, 60, 600, 40), $"Score: {score}");

        if (!HasEnergy)
        {
            GUI.Label(new Rect(20, 100, 800, 40), $"No energy left. Game over! Final score: {score}");
        }
    }
}
