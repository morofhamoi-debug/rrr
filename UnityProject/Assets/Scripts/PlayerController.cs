using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 12f;
    [SerializeField] private float gravity = -20f;

    private CharacterController controller;
    private float verticalSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        Vector2 input = ReadInput();
        Vector3 direction = new Vector3(input.x, 0f, input.y);

        if (direction.sqrMagnitude > 1f)
            direction.Normalize();

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (controller.isGrounded && verticalSpeed < 0f)
            verticalSpeed = -1f;

        verticalSpeed += gravity * Time.deltaTime;

        Vector3 movement = direction * moveSpeed;
        movement.y = verticalSpeed;

        controller.Move(movement * Time.deltaTime);
    }

    private Vector2 ReadInput()
    {
        Vector2 input = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        if (Application.isMobilePlatform)
            input = MobileInput;

        return Vector2.ClampMagnitude(input, 1f);
    }

    private Vector2 MobileInput { get; set; }

    private void OnGUI()
    {
        if (!Application.isMobilePlatform)
            return;

        float size = Mathf.Clamp(Screen.width * 0.17f, 64f, 100f);
        float gap = 8f;
        float margin = 22f;
        float left = margin;
        float bottom = Screen.height - margin - size * 2f - gap;

        GUIStyle style = new GUIStyle(GUI.skin.button)
        {
            fontSize = Mathf.RoundToInt(size * 0.34f),
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };

        bool up = GUI.RepeatButton(new Rect(left + size + gap, bottom, size, size), "▲", style);
        bool down = GUI.RepeatButton(new Rect(left + size + gap, bottom + size + gap, size, size), "▼", style);
        bool leftPressed = GUI.RepeatButton(new Rect(left, bottom + size + gap, size, size), "◀", style);
        bool right = GUI.RepeatButton(new Rect(left + (size + gap) * 2f, bottom + size + gap, size, size), "▶", style);

        MobileInput = new Vector2(
            (right ? 1f : 0f) - (leftPressed ? 1f : 0f),
            (up ? 1f : 0f) - (down ? 1f : 0f)
        );
    }
}
