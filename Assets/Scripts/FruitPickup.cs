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
        base.Apply(player);
        player.Energy += energyAmount;
        player.Score += fruit.Points;
    }

    public override string GetDescription()
    {
        return $"{fruit.GetDescription()}: +{energyAmount} energy";
    }
}
