using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5.2f;
    [SerializeField] private float rotationSpeed = 13f;
    [SerializeField] private float gravity = -22f;
    [SerializeField] private float jumpHeight = 1.35f;

    private CharacterController controller;
    private FollowCamera followCamera;
    private float verticalSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Start()
    {
        // Keep the prototype responsive on entry-level Android phones.
        Application.targetFrameRate = 30;
        QualitySettings.SetQualityLevel(0, true);
        QualitySettings.vSyncCount = 0;
        QualitySettings.antiAliasing = 0;
        QualitySettings.shadows = ShadowQuality.Disable;
        QualitySettings.lodBias = 0.5f;
    }

    public void SetCamera(FollowCamera cameraRig)
    {
        followCamera = cameraRig;
    }

    private void Update()
    {
        Vector2 input = ReadInput(out bool jumpPressed);
        Vector3 forward = followCamera != null ? followCamera.transform.forward : Vector3.forward;
        Vector3 right = followCamera != null ? followCamera.transform.right : Vector3.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 direction = right * input.x + forward * input.y;
        if (direction.sqrMagnitude > 1f)
            direction.Normalize();

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        if (controller.isGrounded && verticalSpeed < 0f)
            verticalSpeed = -1.5f;

        if (jumpPressed && controller.isGrounded)
            verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalSpeed += gravity * Time.deltaTime;
        Vector3 movement = direction * moveSpeed;
        movement.y = verticalSpeed;
        controller.Move(movement * Time.deltaTime);
    }

    private Vector2 ReadInput(out bool jumpPressed)
    {
        jumpPressed = Input.GetKeyDown(KeyCode.Space);

        if (!Application.isMobilePlatform)
        {
            float x = 0f;
            float y = 0f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) x -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) x += 1f;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) y += 1f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) y -= 1f;
            return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
        }

        float size = Mathf.Clamp(Screen.height * 0.17f, 68f, 112f);
        float margin = 24f;
        float gap = 9f;
        Rect left = new Rect(margin, margin, size, size);
        Rect right = new Rect(margin + (size + gap) * 2f, margin, size, size);
        Rect up = new Rect(margin + size + gap, margin + size + gap, size, size);
        Rect down = new Rect(margin + size + gap, margin, size, size);
        Rect jump = new Rect(Screen.width - margin - size, margin + 10f, size, size);

        float horizontal = 0f;
        float vertical = 0f;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            Vector2 point = touch.position;

            if (left.Contains(point)) horizontal -= 1f;
            if (right.Contains(point)) horizontal += 1f;
            if (up.Contains(point)) vertical += 1f;
            if (down.Contains(point)) vertical -= 1f;

            if (jump.Contains(point) && touch.phase == TouchPhase.Began)
                jumpPressed = true;

            if (followCamera != null && point.x > Screen.width * 0.42f && !jump.Contains(point))
                followCamera.AddLookInput(touch.deltaPosition);
        }

        return Vector2.ClampMagnitude(new Vector2(horizontal, vertical), 1f);
    }

    private void OnGUI()
    {
        if (!Application.isMobilePlatform)
            return;

        float size = Mathf.Clamp(Screen.height * 0.17f, 68f, 112f);
        float margin = 24f;
        float gap = 9f;

        DrawTouchButton(new Rect(margin, margin, size, size), "◀");
        DrawTouchButton(new Rect(margin + (size + gap) * 2f, margin, size, size), "▶");
        DrawTouchButton(new Rect(margin + size + gap, margin + size + gap, size, size), "▲");
        DrawTouchButton(new Rect(margin + size + gap, margin, size, size), "▼");
        DrawTouchButton(new Rect(Screen.width - margin - size, margin + 10f, size, size), "ПРЫЖОК");
    }

    private static void DrawTouchButton(Rect screenRect, string text)
    {
        Rect guiRect = new Rect(screenRect.x, Screen.height - screenRect.y - screenRect.height, screenRect.width, screenRect.height);
        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.alignment = TextAnchor.MiddleCenter;
        style.fontSize = text == "ПРЫЖОК" ? 14 : 27;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;
        GUI.Box(guiRect, text, style);
    }
}
