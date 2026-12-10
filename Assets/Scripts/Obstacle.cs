using UnityEngine;

// DECREASES THE VALUE
// A rock on the field. When the farmer bumps into it, the farmer loses energy.
public class Obstacle : MonoBehaviour
{
    [SerializeField] private float damage = 20f;

    // Unity calls this when something enters the rock's trigger collider
    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            player.Energy -= damage; // the guard in the setter stops it at 0
            Debug.Log($"Ouch, a rock! -{damage} energy");
        }
    }
}
