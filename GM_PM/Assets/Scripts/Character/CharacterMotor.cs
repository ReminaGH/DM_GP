using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CharacterMotor : MonoBehaviour
{
    [SerializeField] private CharacterMotorSettings settings;

    private CharacterController controller;

    private Vector3 moveDirection;
    private bool sprinting;
    private Vector3 horizontalVelocity;
    private float verticalVelocity;
    private float lastJumpRequestTime = float.NegativeInfinity;
    private float lastGroundedTime = float.NegativeInfinity;

    public bool CanMove { get; set; } = true;
    public float SpeedMultiplier { get; set; } = 1f;

    public CharacterController Controller => controller;
    public CharacterMotorSettings Settings => settings;
    public bool IsGrounded => controller.isGrounded;
    public bool IsSprinting => sprinting && horizontalVelocity.sqrMagnitude > 0.01f;
    public Vector3 Velocity => horizontalVelocity + Vector3.up * verticalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (settings == null)
        {
            Debug.LogError($"{name}: CharacterMotor has no CharacterMotorSettings assigned.", this);
            enabled = false;
        }
    }

    public void SetMoveDirection(Vector3 worldDirection)
    {
        worldDirection.y = 0f;
        moveDirection = Vector3.ClampMagnitude(worldDirection, 1f);
    }

    public void SetSprinting(bool value) => sprinting = value;

    public void RequestJump() => lastJumpRequestTime = Time.time;

    public void Stop()
    {
        moveDirection = Vector3.zero;
        horizontalVelocity = Vector3.zero;
        verticalVelocity = 0f;
        lastJumpRequestTime = float.NegativeInfinity;
    }

    private void Update()
    {
        if (!controller.enabled)
            return;

        float dt = Time.deltaTime;

        if (controller.isGrounded)
            lastGroundedTime = Time.time;

        float speed = (sprinting ? settings.sprintSpeed : settings.walkSpeed) * SpeedMultiplier;
        Vector3 targetVelocity = CanMove ? moveDirection * speed : Vector3.zero;
        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, settings.acceleration * dt);

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -settings.groundSnapSpeed;

        bool jumpBuffered = Time.time - lastJumpRequestTime <= settings.jumpBufferTime;
        bool recentlyGrounded = Time.time - lastGroundedTime <= settings.coyoteTime;
        if (CanMove && jumpBuffered && recentlyGrounded)
        {
            verticalVelocity = Mathf.Sqrt(settings.jumpHeight * -2f * settings.gravity);
            lastJumpRequestTime = float.NegativeInfinity;
            lastGroundedTime = float.NegativeInfinity;
        }

        verticalVelocity += settings.gravity * dt;

        CollisionFlags flags = controller.Move((horizontalVelocity + Vector3.up * verticalVelocity) * dt);

        // Bonk on ceilings instead of sticking to them.
        if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
            verticalVelocity = 0f;
    }
}
