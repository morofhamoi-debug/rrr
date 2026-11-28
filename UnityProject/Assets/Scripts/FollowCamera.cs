using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 3.9f, -6.6f);
    [SerializeField] private float smoothSpeed = 10f;
    [SerializeField] private float lookHeight = 1.0f;

    private float yaw;
    private float pitch = 16f;
    private bool initialized;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        if (target != null)
        {
            yaw = target.eulerAngles.y;
            initialized = true;
        }
    }

    public void AddLookInput(Vector2 delta)
    {
        yaw += delta.x * 0.18f;
        pitch = Mathf.Clamp(pitch - delta.y * 0.12f, 7f, 38f);
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        if (!initialized)
        {
            yaw = target.eulerAngles.y;
            initialized = true;
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 wantedPosition = target.position + rotation * offset;
        transform.position = Vector3.Lerp(transform.position, wantedPosition, smoothSpeed * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * lookHeight);
    }
}
