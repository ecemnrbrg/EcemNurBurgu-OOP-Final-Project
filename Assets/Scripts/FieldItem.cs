using UnityEngine;

public class FieldItem : MonoBehaviour
{
    [SerializeField] protected float energyAmount = 20f;

    [SerializeField] private bool destroyOnTouch = true;

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            Apply(player);

            if (destroyOnTouch)
            {
                Destroy(gameObject);
            }
        }
    }

    protected virtual void Apply(PlayerController player)
    {
        Debug.Log($"The farmer touched {gameObject.name}");
    }
}
