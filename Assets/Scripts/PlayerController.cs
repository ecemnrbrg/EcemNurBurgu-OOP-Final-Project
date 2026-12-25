using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float maxEnergy = 100f;
    [SerializeField] private float energyLossPerSecond = 3f;
    [SerializeField] private float lossGrowth = 0.03f;
    [SerializeField] private int basketSize = 6;

    private float energy;
    private int score;
    private FruitBasket basket;
    private CharacterController controller;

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

    public float MaxEnergy
    {
        get { return maxEnergy; }
    }

    public FruitBasket Basket
    {
        get { return basket; }
    }

    public bool HasEnergy
    {
        get { return energy > 0f; }
    }

    private void Start()
    {
        Energy = maxEnergy;
        Score = 0;
        basket = new FruitBasket(basketSize);
        controller = GetComponent<CharacterController>();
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

        controller.Move(direction.normalized * moveSpeed * Time.deltaTime);

        energyLossPerSecond += lossGrowth * Time.deltaTime;
        Energy -= energyLossPerSecond * Time.deltaTime;
    }

    public void UpgradeSpeed()
    {
        moveSpeed += 2f;
    }

    public void UpgradeBasket()
    {
        basket.AddSpace(2);
    }

    public void UpgradeEnergy()
    {
        maxEnergy += 30f;
    }
}
