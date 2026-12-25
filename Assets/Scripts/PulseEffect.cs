using UnityEngine;

public class PulseEffect : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float amount = 0.03f;

    private Vector3 startScale;

    private void Start()
    {
        startScale = transform.localScale;
    }

    private void Update()
    {
        transform.localScale = startScale * (1f + Mathf.Sin(Time.unscaledTime * speed) * amount);
    }
}
