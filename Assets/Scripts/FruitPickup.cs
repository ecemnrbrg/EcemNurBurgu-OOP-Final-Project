using UnityEngine;

public class FruitPickup : FieldItem
{
    [SerializeField] private string fruitName = "Apple";
    [SerializeField] private int points = 10;
    [SerializeField] private float regrowTime = 8f;

    private Collectible fruit;

    private void Start()
    {
        fruit = new Collectible(fruitName, points);
    }

    public override void Apply(PlayerController player)
    {
        if (player.Basket.IsFull)
        {
            return;
        }

        base.Apply(player);
        player.Energy += energyAmount;
        player.Basket.Add(fruit);
        gameObject.SetActive(false);
        Invoke(nameof(Regrow), regrowTime);
    }

    private void Regrow()
    {
        gameObject.SetActive(true);
    }

    public override string GetDescription()
    {
        return $"{fruit.GetDescription()}: +{energyAmount} energy";
    }
}
