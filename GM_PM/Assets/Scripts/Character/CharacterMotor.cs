using System;
using UnityEngine;

namespace GMPM.Character
{
    [RequireComponent(typeof(CharacterController))]
    public class CharacterMotor : MonoBehaviour
    {
        public struct GroundInfo
        {
            public bool     HasGround;
            public bool     IsStable;
            public Vector3  Point;
            public Vector3  Normal;
            public Vector3  ContactNormal;
            public float    Distance;
            public Collider Collider;
        }

        private const int   ProbeBufferSize = 8;
        private const float ProbeLift = 0.1f;
        private const float ProbeRadiusScale = 0.95f;
        private const float FaceRayHeight = 0.05f;
        private const float FaceRayInset = 0.01f;
        private const float UngroundTime = 0.1f;

        [SerializeField] private CharacterMotorSettings settings;

        private CharacterController controller;
        private readonly RaycastHit[] probeHits = new RaycastHit[ProbeBufferSize];

        private Vector3    moveDirection;
        private bool       sprintRequested;
        private bool       isSprinting;
        private Vector3    velocity;
        private GroundInfo ground;
        private float      ungroundUntil = float.NegativeInfinity;
        private float      lastJumpRequestTime = float.NegativeInfinity;
        private float      lastGroundedTime = float.NegativeInfinity;

        private float   standingHeight;
        private Vector3 standingCenter;
        private bool    crouchRequested;
        private bool    isCrouching;

        public event Action        Jumped;
        public event Action<float> Landed;
        public event Action<bool>  SprintChanged;
        public event Action<bool>  CrouchChanged;

        public bool CanMove { get; set; } = true;
        public float SpeedMultiplier { get; set; } = 1f;

        public CharacterController Controller => controller;
        public CharacterMotorSettings Settings => settings;
        public GroundInfo Ground => ground;
        public bool IsGrounded => ground.IsStable;
        public bool IsSprinting => isSprinting;
        public bool IsCrouching => isCrouching;
        public float HeightOffset => standingHeight - controller.height;
        public Vector3 Velocity => velocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();

            if (settings == null)
            {
                Debug.LogError($"{name}: CharacterMotor has no CharacterMotorSettings assigned.", this);
                enabled = false;
                return;
            }

            controller.slopeLimit = settings.MaxSlopeAngle;
            standingHeight        = controller.height;
            standingCenter        = controller.center;
        }

        public void SetMoveDirection(Vector3 worldDirection)
        {
            worldDirection.y = 0f;
            moveDirection = Vector3.ClampMagnitude(worldDirection, 1f);
        }

        public void SetSprinting(bool value) => sprintRequested = value;
        public void SetCrouching(bool value) => crouchRequested = value;

        public void RequestJump() => lastJumpRequestTime = Time.time;

        public void AddVelocity(Vector3 delta)
        {
            velocity += delta;
            if (delta.y > 0f)
                Unground();
        }

        public void Stop()
        {
            moveDirection = Vector3.zero;
            velocity = Vector3.zero;
            lastJumpRequestTime = float.NegativeInfinity;
        }

        private void LateUpdate()
        {
            if (!controller.enabled)
                return;

            float dt = Time.deltaTime;
            if (dt <= 0f)
                return;

            bool wasGrounded = ground.IsStable;

            UpdateCrouching(dt);
            UpdateSprinting();

            if (wasGrounded)
                UpdateGroundVelocity(dt);
            else
                UpdateAirVelocity(dt);

            TryJump();

            Vector3 velocityBeforeMove = velocity;
            controller.Move(velocity * dt);

            UpdateGround(snap: wasGrounded && Time.time >= ungroundUntil);

            if (!ground.IsStable)
                return;

            lastGroundedTime = Time.time;

            if (!wasGrounded)
            {
                velocity = Vector3.ProjectOnPlane(velocity, ground.Normal);
                Landed?.Invoke(Mathf.Max(0f, -velocityBeforeMove.y));
            }
        }

        private void UpdateGroundVelocity(float dt)
        {
            Vector3 normal = ground.Normal;

       
            velocity = DirectionAlongSurface(velocity, normal) * velocity.magnitude;

            Vector3 target = CanMove
                ? DirectionAlongSurface(moveDirection, normal) * (moveDirection.magnitude * CurrentSpeed())
                : Vector3.zero;

            bool speedingUp = target.sqrMagnitude > velocity.sqrMagnitude && Vector3.Dot(target, velocity) >= 0f;
            float rate = speedingUp ? settings.GroundAcceleration : settings.GroundDeceleration;
            velocity = Vector3.MoveTowards(velocity, target, rate * dt);
        }

        private void UpdateAirVelocity(float dt)
        {
            Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
            Vector3 wish = CanMove ? moveDirection * CurrentSpeed() : Vector3.zero;

            Vector3 awayFromSlope = Vector3.zero;
            if (ground.HasGround)
            {
                awayFromSlope = new Vector3(ground.Normal.x, 0f, ground.Normal.z).normalized;
                float into = Vector3.Dot(wish, awayFromSlope);
                if (into < 0f)
                    wish -= awayFromSlope * into;
            }

            float rate = wish != Vector3.zero ? settings.AirAcceleration : settings.AirDeceleration;
            horizontal = Vector3.MoveTowards(horizontal, wish, rate * dt);

            velocity = horizontal + Vector3.up * (velocity.y + settings.Gravity * dt);

            if (ground.HasGround)
                velocity = RemoveInto(velocity, ground.Normal);
        }

        private float CurrentSpeed() => (isCrouching ? settings.CrouchSpeed : isSprinting ? settings.SprintSpeed : settings.WalkSpeed) * SpeedMultiplier;

        private void UpdateSprinting()
        {
            bool sprinting = CanMove && sprintRequested && !isCrouching && moveDirection != Vector3.zero;
            if (sprinting == isSprinting)
                return;

            isSprinting = sprinting;
            SprintChanged?.Invoke(isSprinting);
        }

        private void UpdateCrouching(float dt)
        {
            bool crouching = crouchRequested || (isCrouching && !CanStandUp());
            if (crouching != isCrouching)
            {
                isCrouching = crouching;
                CrouchChanged?.Invoke(isCrouching);
            }

            float target = isCrouching ? settings.CrouchHeight : standingHeight;
            if (Mathf.Approximately(controller.height, target))
                return;

            SetHeight(Mathf.MoveTowards(controller.height, target, settings.CrouchTransitionSpeed * dt));
        }

        private bool CanStandUp()
        {
            float radius = controller.radius * ProbeRadiusScale;
            Vector3 topSphereCenter = transform.TransformPoint(controller.center)
                                    + Vector3.up * (controller.height * 0.5f - controller.radius);
            float distance = standingHeight - controller.height + controller.skinWidth;

            int count = Physics.SphereCastNonAlloc(topSphereCenter, radius, Vector3.up, probeHits, distance,
                                                   settings.GroundLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (probeHits[i].collider != controller)
                    return false;
            }
            return true;
        }

        private void SetHeight(float height)
        {
            controller.height = height;
            controller.center = standingCenter + Vector3.down * ((standingHeight - height) * 0.5f);
        }

        private void TryJump()
        {
            bool jumpBuffered = Time.time - lastJumpRequestTime <= settings.JumpBufferTime;
            bool recentlyGrounded = Time.time - lastGroundedTime <= settings.CoyoteTime;
            if (!CanMove || !jumpBuffered || !recentlyGrounded)
                return;

            float jumpSpeed = Mathf.Sqrt(settings.JumpHeight * -2f * settings.Gravity);
            velocity = new Vector3(velocity.x, jumpSpeed, velocity.z);

            lastJumpRequestTime = float.NegativeInfinity;
            lastGroundedTime = float.NegativeInfinity;
            Unground();
            Jumped?.Invoke();
        }

        private void Unground()
        {
            ground = default;
            ungroundUntil = Time.time + UngroundTime;
        }

        private void UpdateGround(bool snap)
        {
            ground = default;
            if (Time.time < ungroundUntil)
                return;

            float groundedRange = controller.skinWidth + settings.GroundCheckDistance;
            float range = snap ? Mathf.Max(groundedRange, settings.GroundSnapDistance) : groundedRange;

            if (!ProbeGround(range, out GroundInfo info))
                return;

            if (info.Distance > groundedRange)
            {
                if (!info.IsStable)
                    return;

                controller.Move(Vector3.down * (info.Distance - controller.skinWidth));
                info.Distance = 0f;
            }

            ground = info;
        }

        private bool ProbeGround(float range, out GroundInfo info)
        {
            info = default;

            float radius = controller.radius * ProbeRadiusScale;
            Vector3 bottomSphereCenter = transform.TransformPoint(controller.center)
                                       + Vector3.down * (controller.height * 0.5f - controller.radius);
            Vector3 origin = bottomSphereCenter + Vector3.up * ProbeLift;

            int count = Physics.SphereCastNonAlloc(origin, radius, Vector3.down, probeHits, ProbeLift + range,
                                                   settings.GroundLayers, QueryTriggerInteraction.Ignore);

            int nearest = -1;
            for (int i = 0; i < count; i++)
            {
                RaycastHit candidate = probeHits[i];
           
                if (candidate.collider == controller || candidate.distance <= 0f)
                    continue;
                if (nearest < 0 || candidate.distance < probeHits[nearest].distance)
                    nearest = i;
            }

            if (nearest < 0)
                return false;

            RaycastHit hit = probeHits[nearest];

            Vector3 faceNormal = hit.normal;
            Vector3 toCenter = bottomSphereCenter - hit.point;
            toCenter.y = 0f;
            Vector3 rayOrigin = hit.point + Vector3.up * FaceRayHeight + toCenter.normalized * FaceRayInset;
            if (hit.collider.Raycast(new Ray(rayOrigin, Vector3.down), out RaycastHit faceHit, FaceRayHeight * 2f))
                faceNormal = faceHit.normal;

            bool faceStable = IsWalkable(faceNormal);
            bool contactStable = IsWalkable(hit.normal);

            info.HasGround = true;
            info.IsStable = faceStable || contactStable;
            info.Normal = faceStable || !contactStable ? faceNormal : hit.normal;
            info.ContactNormal = hit.normal;
            info.Point = hit.point;
            info.Collider = hit.collider;
       
            info.Distance = hit.distance - ProbeLift - (controller.radius - radius);
            return true;
        }

        private bool IsWalkable(Vector3 normal) => Vector3.Angle(normal, Vector3.up) <= settings.MaxSlopeAngle;

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (hit.point.y < controller.bounds.min.y + controller.stepOffset)
                return;

            velocity = RemoveInto(velocity, hit.normal);
        }

        private static Vector3 DirectionAlongSurface(Vector3 direction, Vector3 surfaceNormal)
        {
            Vector3 right = Vector3.Cross(direction, Vector3.up);
            return Vector3.Cross(surfaceNormal, right).normalized;
        }

        private static Vector3 RemoveInto(Vector3 vector, Vector3 normal)
        {
            float into = Vector3.Dot(vector, normal);
            return into < 0f ? vector - normal * into : vector;
        }

        private void OnDrawGizmosSelected()
        {
            if (!Application.isPlaying || !ground.HasGround)
                return;

            Gizmos.color = ground.IsStable ? Color.green : Color.red;
            Gizmos.DrawLine(ground.Point, ground.Point + ground.Normal);
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(ground.Point, ground.Point + ground.ContactNormal * 0.5f);
        }
    }
}
