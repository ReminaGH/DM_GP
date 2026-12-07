using UnityEngine;

[CreateAssetMenu(fileName = "CharacterMotorSettings", menuName = "Character/Motor Settings")]
public class CharacterMotorSettings : ScriptableObject
{
    [Header("Speed")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 7f;
    [Tooltip("How quickly horizontal speed changes, in m/s². Use a very large value for instant changes.")]
    public float acceleration = 40f;

    [Header("Jumping & Gravity")]
    public float jumpHeight = 1.2f;
    public float gravity = -20f;
    [Tooltip("Downward speed applied while grounded so the controller stays snapped to slopes and steps.")]
    public float groundSnapSpeed = 2f;
    [Tooltip("A jump pressed this long before landing still happens on landing.")]
    public float jumpBufferTime = 0.1f;
    [Tooltip("A jump is still allowed this long after walking off a ledge.")]
    public float coyoteTime = 0.1f;
}
