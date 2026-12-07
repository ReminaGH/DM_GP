using System;
using UnityEngine;


[RequireComponent(typeof(CharacterController))]
public class CharacterMotor : MonoBehaviour
{
    [SerializeField] private CharacterMotorSettings settings;

    private CharacterController controller;

    private Vector3 moveDirection;
    private bool sprintRequested;
    private bool isSprinting;
    private Vector3 horizontalVelocity;
    private float verticalVelocity;
    private float lastJumpRequestTime = float.NegativeInfinity;
    private float lastGroundedTime = float.NegativeInfinity;

    public event Action Jumped;
    public event Action<float> Landed;
    public event Action<bool> SprintChanged;

    public bool CanMove { get; set; } = true;
    public float SpeedMultiplier { get; set; } = 1f;

    public CharacterController Controller => controller;
    public CharacterMotorSettings Settings => settings;
    public bool IsGrounded => controller.isGrounded;
    public bool IsSprinting => isSprinting;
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

    public void SetSprinting(bool value) => sprintRequested = value;

    public void RequestJump() => lastJumpRequestTime = Time.time;

    public void Stop()
    {
        moveDirection = Vector3.zero;
        horizontalVelocity = Vector3.zero;
        verticalVelocity = 0f;
        lastJumpRequestTime = float.NegativeInfinity;
    }

    private void LateUpdate()
    {
        if (!controller.enabled)
            return;

        float dt = Time.deltaTime;
        bool wasGrounded = controller.isGrounded;

        if (wasGrounded)
            lastGroundedTime = Time.time;

        UpdateSprinting();

        float speed = (isSprinting ? settings.SprintSpeed : settings.WalkSpeed) * SpeedMultiplier;
        Vector3 targetVelocity = CanMove ? moveDirection * speed : Vector3.zero;
        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, settings.Acceleration * dt);

        if (wasGrounded && verticalVelocity < 0f)
            verticalVelocity = -settings.GroundSnapSpeed;

        TryJump();

        verticalVelocity += settings.Gravity * dt;
        float fallSpeed = -verticalVelocity;

        CollisionFlags flags = controller.Move((horizontalVelocity + Vector3.up * verticalVelocity) * dt);

        // Stop rising when hitting a ceiling instead of sliding along it.
        if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
            verticalVelocity = 0f;

        if (!wasGrounded && controller.isGrounded)
            Landed?.Invoke(fallSpeed);
    }

    private void UpdateSprinting()
    {
        // Sprinting only counts while actually trying to move.
        bool sprinting = CanMove && sprintRequested && moveDirection != Vector3.zero;
        if (sprinting == isSprinting)
            return;

        isSprinting = sprinting;
        SprintChanged?.Invoke(isSprinting);
    }

    private void TryJump()
    {
        // Jump buffer: a press shortly before landing still counts.
        // Coyote time: a jump shortly after walking off a ledge still counts.
        bool jumpBuffered = Time.time - lastJumpRequestTime <= settings.JumpBufferTime;
        bool recentlyGrounded = Time.time - lastGroundedTime <= settings.CoyoteTime;
        if (!CanMove || !jumpBuffered || !recentlyGrounded)
            return;

        verticalVelocity = Mathf.Sqrt(settings.JumpHeight * -2f * settings.Gravity);
        lastJumpRequestTime = float.NegativeInfinity;
        lastGroundedTime = float.NegativeInfinity;
        Jumped?.Invoke();
    }
}
