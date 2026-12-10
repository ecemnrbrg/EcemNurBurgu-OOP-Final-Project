using UnityEngine;
using UnityEngine.InputSystem;

// MAIN CHARACTER
// The little farmer that the player moves with the keyboard (W A S D).
public class PlayerController : MonoBehaviour
{
    // Values we set in the Inspector.
    // They are private. [SerializeField] only shows them in the Inspector.
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float maxEnergy = 100f;
    [SerializeField] private float energyLossPerSecond = 2f;

    // PROTECTED VALUE
    // The real value is a private field...
    private float energy;

    // The score is private too. Only this class can change it.
    private int score;

    // ...and other scripts can only change the energy with this property.
    public float Energy
    {
        get { return energy; }
        set
        {
            // GUARD: never below 0, never above the max energy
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

    // CALCULATED PROPERTY (get only)
    // It is not saved anywhere. It is calculated from the energy every time.
    public bool HasEnergy
    {
        get { return energy > 0f; }
    }

    // A MonoBehaviour has no constructor, so the start values are set here
    private void Start()
    {
        Energy = maxEnergy; // start with full energy
        score = 0;
    }

    private void Update()
    {
        // No energy = the farmer cannot move
        if (!HasEnergy)
        {
            return;
        }

        // KEYBOARD MOVEMENT (W A S D)
        Vector3 direction = Vector3.zero;

        if (Keyboard.current.wKey.isPressed) { direction.z = 1f; }
        if (Keyboard.current.sKey.isPressed) { direction.z = -1f; }
        if (Keyboard.current.aKey.isPressed) { direction.x = -1f; }
        if (Keyboard.current.dKey.isPressed) { direction.x = 1f; }

        transform.Translate(direction * moveSpeed * Time.deltaTime);

        // TIME: the energy goes down a little every second
        Energy -= energyLossPerSecond * Time.deltaTime;
    }

    // FruitPickup calls this when the farmer collects a fruit
    public void AddPoints(int points)
    {
        score += points;
    }

    // Shows the energy and the score on the screen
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
