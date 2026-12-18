using UnityEngine;

// CHILD CLASS of FieldItem (INCREASES THE VALUE)
// A fruit on the field. The farmer collects it and gets energy and points.
// The touch code is in FieldItem, here we only say what happens.
public class FruitPickup : FieldItem
{
    // Values we set in the Inspector (different for apple, orange and grape)
    [SerializeField] private string fruitName = "Apple";
    [SerializeField] private int points = 10;

    // Object of the data class (we create it in Start)
    private Collectible fruit;

    private void Start()
    {
        fruit = new Collectible(fruitName, points);
    }

    protected override void Apply(PlayerController player)
    {
        base.Apply(player);             // first do what the base class does (the log)
        player.Energy += energyAmount;  // more energy (the guard stops it at the max)
        player.AddPoints(fruit.Points); // points from the data object
    }
}
