using UnityEngine;
using UnityEngine.InputSystem;

public class Magnet : MonoBehaviour
{
    [SerializeField] private float radius = 4f;
    [SerializeField] private FieldItem[] items;

    private PlayerController player;

    private void Start()
    {
        player = GetComponent<PlayerController>();
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && player.HasEnergy && Time.timeScale > 0f)
        {
            foreach (FieldItem item in items)
            {
                if (item != null && item.gameObject.activeSelf && Vector3.Distance(transform.position, item.transform.position) < radius)
                {
                    item.Apply(player);
                }
            }
        }
    }
}
