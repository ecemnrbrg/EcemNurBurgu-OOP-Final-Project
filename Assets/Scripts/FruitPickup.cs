using UnityEngine;

public class FruitPickup : FieldItem
{
    [SerializeField] private string fruitName = "Apple";
    [SerializeField] private int points = 10;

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
        player.Basket.Add(fruit);
    }

    public override string GetDescription()
    {
        return $"{fruit.GetDescription()}: in the basket";
    }
}
