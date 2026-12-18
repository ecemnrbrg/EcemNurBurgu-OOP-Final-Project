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

    protected override void Apply(PlayerController player)
    {
        base.Apply(player);
        player.Energy += energyAmount;
        player.AddPoints(fruit.Points);
    }
}
