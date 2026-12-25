using UnityEngine;

public class WalkAnimation : MonoBehaviour
{
    [SerializeField] private Transform model;
    [SerializeField] private Transform leftLeg;
    [SerializeField] private Transform rightLeg;
    [SerializeField] private Transform leftArm;
    [SerializeField] private Transform rightArm;
    [SerializeField] private float swingSpeed = 12f;
    [SerializeField] private float swingAngle = 40f;

    private Vector3 lastPosition;

    private void Start()
    {
        lastPosition = transform.position;
    }

    private void LateUpdate()
    {
        Vector3 move = transform.position - lastPosition;
        move.y = 0f;
        lastPosition = transform.position;

        float angle = 0f;

        if (move.magnitude > 0.0001f)
        {
            angle = Mathf.Sin(Time.time * swingSpeed) * swingAngle;
            model.rotation = Quaternion.Slerp(model.rotation, Quaternion.LookRotation(move), 12f * Time.deltaTime);
        }

        leftLeg.localRotation = Quaternion.Euler(angle, 0f, 0f);
        rightLeg.localRotation = Quaternion.Euler(-angle, 0f, 0f);
        leftArm.localRotation = Quaternion.Euler(-angle, 0f, 0f);
        rightArm.localRotation = Quaternion.Euler(angle, 0f, 0f);
    }
}
