using UnityEngine;

// BASE CLASS
// Everything on the field that the farmer can touch: fruits and rocks.
// The touch code is written only here, one time.
public class FieldItem : MonoBehaviour
{
    // protected: the child classes need this value, so they can use it
    [SerializeField] protected float energyAmount = 20f;

    // private: only this class uses it
    [SerializeField] private bool destroyOnTouch = true;

    // SHARED TOUCH CODE: Unity calls this when something enters the trigger
    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            Apply(player); // every child class does something different here

            if (destroyOnTouch)
            {
                Destroy(gameObject);
            }
        }
    }

    // VIRTUAL METHOD: the child classes override it
    protected virtual void Apply(PlayerController player)
    {
        Debug.Log($"The farmer touched {gameObject.name}");
    }
}
