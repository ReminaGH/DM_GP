using UnityEngine;


[CreateAssetMenu(fileName = "CharacterMotorSettings", menuName = "Character/Motor Settings")]
public class CharacterMotorSettings : ScriptableObject
{
    [Header("Speed")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float sprintSpeed = 7f;
    [Tooltip("How quickly horizontal speed changes, in m/s². Use a very large value for instant changes.")]
    [SerializeField] private float acceleration = 40f;

    [Header("Jumping & Gravity")]
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -20f;
    [Tooltip("Downward speed applied while grounded so the controller stays snapped to slopes and steps.")]
    [SerializeField] private float groundSnapSpeed = 2f;
    [Tooltip("A jump pressed this long before landing still happens on landing.")]
    [SerializeField] private float jumpBufferTime = 0.1f;
    [Tooltip("A jump is still allowed this long after walking off a ledge.")]
    [SerializeField] private float coyoteTime = 0.1f;

    public float WalkSpeed => walkSpeed;
    public float SprintSpeed => sprintSpeed;
    public float Acceleration => acceleration;
    public float JumpHeight => jumpHeight;
    public float Gravity => gravity;
    public float GroundSnapSpeed => groundSnapSpeed;
    public float JumpBufferTime => jumpBufferTime;
    public float CoyoteTime => coyoteTime;
}
