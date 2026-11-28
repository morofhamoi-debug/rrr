using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 4.2f, -6.5f);
    [SerializeField] private float smoothSpeed = 8f;
    [SerializeField] private float lookHeight = 1.1f;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 wantedPosition = target.position + offset;
        transform.position = Vector3.Lerp(
            transform.position,
            wantedPosition,
            smoothSpeed * Time.deltaTime
        );

        transform.LookAt(target.position + Vector3.up * lookHeight);
    }
}
