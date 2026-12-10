using UnityEngine;

// INCREASES THE VALUE
// A fruit on the field. The farmer collects it and gets energy and points.
public class FruitPickup : MonoBehaviour
{
    // Values we set in the Inspector (different for apple, orange and grape)
    [SerializeField] private string fruitName = "Apple";
    [SerializeField] private int points = 10;
    [SerializeField] private float energyAmount = 25f;

    // Object of the data class (we create it in Start)
    private Collectible fruit;

    private void Start()
    {
        fruit = new Collectible(fruitName, points);
    }

    // Unity calls this when something enters the fruit's trigger collider
    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            player.Energy += energyAmount; // the guard in the setter stops it at the max
            player.AddPoints(fruit.Points);
            Debug.Log($"{fruit.Name} collected! +{fruit.Points} points");
            Destroy(gameObject); // the fruit is eaten, so it disappears
        }
    }
}
