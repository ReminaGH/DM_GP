using UnityEngine;
using UnityEngine.Serialization;

namespace GMPM.Character
{
    [CreateAssetMenu(fileName = "CharacterMotorSettings", menuName = "Character/Motor Settings")]
    public class CharacterMotorSettings : ScriptableObject
    {
        [Header("Speed")]
        [SerializeField] private float walkSpeed = 4f;
        [SerializeField] private float sprintSpeed = 7f;

        [Header("Ground Momentum")]
        [Tooltip("How quickly speed builds up on the ground, in m/s². Lower feels heavier.")]
        [FormerlySerializedAs("acceleration")]
        [SerializeField] private float groundAcceleration = 25f;
        [Tooltip("How quickly the character brakes or turns on the ground, in m/s². Lower means more sliding.")]
        [SerializeField] private float groundDeceleration = 30f;

        [Header("Air Momentum")]
        [Tooltip("How much input can steer the character in the air, in m/s². Low values keep jump momentum.")]
        [SerializeField] private float airAcceleration = 8f;
        [Tooltip("How quickly horizontal speed fades in the air with no input, in m/s².")]
        [SerializeField] private float airDeceleration = 1f;

        [Header("Jumping & Gravity")]
        [SerializeField] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -20f;
        [Tooltip("A jump pressed this long before landing still happens on landing.")]
        [SerializeField] private float jumpBufferTime = 0.1f;
        [Tooltip("A jump is still allowed this long after walking off a ledge.")]
        [SerializeField] private float coyoteTime = 0.1f;

        [Header("Crouching")]
        [Tooltip("Capsule height while crouched. Must be at least twice the controller radius.")]
        [SerializeField] private float crouchHeight = 1f;
        [SerializeField] private float crouchSpeed = 2f;
        [Tooltip("How fast the capsule shrinks/grows, in m/s.")]
        [SerializeField] private float crouchTransitionSpeed = 8f;

        [Header("Ground Detection")]
        [Tooltip("Steepest slope, in degrees, the character can stand and walk on. Steeper slopes make it slide.")]
        [SerializeField, Range(0f, 89f)] private float maxSlopeAngle = 45f;
        [Tooltip("Extra distance below the capsule that still counts as standing on the ground.")]
        [SerializeField] private float groundCheckDistance = 0.05f;
        [Tooltip("While grounded, the character is pulled down onto ground this far below it, so it stays on " +
                 "slopes, crests and steps down instead of briefly going airborne.")]
        [SerializeField] private float groundSnapDistance = 0.35f;
        [Tooltip("Layers the character can stand on.")]
        [SerializeField] private LayerMask groundLayers = ~0;

        public float WalkSpeed => walkSpeed;
        public float SprintSpeed => sprintSpeed;
        public float GroundAcceleration => groundAcceleration;
        public float GroundDeceleration => groundDeceleration;
        public float AirAcceleration => airAcceleration;
        public float AirDeceleration => airDeceleration;
        public float JumpHeight => jumpHeight;
        public float Gravity => gravity;
        public float JumpBufferTime => jumpBufferTime;
        public float CoyoteTime => coyoteTime;
        public float MaxSlopeAngle => maxSlopeAngle;
        public float GroundCheckDistance => groundCheckDistance;
        public float GroundSnapDistance => groundSnapDistance;
        public LayerMask GroundLayers => groundLayers;
        public float CrouchHeight => crouchHeight;
        public float CrouchSpeed => crouchSpeed;
        public float CrouchTransitionSpeed => crouchTransitionSpeed;
    }
}
