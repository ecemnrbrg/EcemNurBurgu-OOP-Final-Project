using UnityEngine;

public abstract class FieldItem : MonoBehaviour, IDescribable
{
    [SerializeField] protected float energyAmount = 20f;

    [SerializeField] private bool destroyOnTouch = true;

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            Apply(player);
        }
    }

    public virtual void Apply(PlayerController player)
    {
        Debug.Log(GetDescription());

        if (destroyOnTouch)
        {
            Destroy(gameObject);
        }
    }

    public abstract string GetDescription();
}
