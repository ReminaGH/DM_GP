using UnityEngine;
using GMPM.Character;

namespace GMPM.Player
{
    [RequireComponent(typeof(PlayerInputReader), typeof(CharacterMotor), typeof(FirstPersonLook))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Look Preferences")]
        [Tooltip("Mouse: degrees per unit of mouse movement.")]
        [SerializeField] private float mouseSensitivity = 0.1f;
        [Tooltip("Gamepad: degrees per second at full stick.")]
        [SerializeField] private float gamepadLookSpeed = 180f;
        [SerializeField] private bool invertY;

        [Header("Body")]
        [Tooltip("Parent of the camera root; moved down while crouching.")]
        [SerializeField] private Transform head;

        private PlayerInputReader input;
        private CharacterMotor motor;
        private FirstPersonLook look;
        private PlayerInteractor interactor;

        private Vector3 headStandingPos;

        public float MouseSensitivity { get => mouseSensitivity; set => mouseSensitivity = value; }
        public float GamepadLookSpeed { get => gamepadLookSpeed; set => gamepadLookSpeed = value; }
        public bool InvertY { get => invertY; set => invertY = value; }

        private void Awake()
        {
            input = GetComponent<PlayerInputReader>();
            motor = GetComponent<CharacterMotor>();
            look = GetComponent<FirstPersonLook>();
            interactor = GetComponent<PlayerInteractor>();

            if (head != null)
                headStandingPos = head.localPosition;
            else
                Debug.LogError($"{name}: PlayerController has no head assigned.", this);
        }

        private void OnEnable()
        {
            input.JumpPressed += motor.RequestJump;
            input.SprintChanged += motor.SetSprinting;
            input.CrouchChanged += motor.SetCrouching;
            input.InteractChanged += OnInteractChanged;
        }

        private void OnDisable()
        {
            input.JumpPressed -= motor.RequestJump;
            input.SprintChanged -= motor.SetSprinting;
            input.CrouchChanged -= motor.SetCrouching;
            input.InteractChanged -= OnInteractChanged;
            motor.SetMoveDirection(Vector3.zero);
            motor.SetSprinting(false);
            motor.SetCrouching(false);
        }

        private void OnInteractChanged(bool pressed)
        {
            if (pressed && interactor != null)
            {
                Debug.Log("Interact Pressed");
                interactor.TryInteract();
            }
        }

        private void Update()
        {
            Vector2 lookInput = input.Look;
            Vector2 degrees = input.LookIsGamepad
                ? lookInput * gamepadLookSpeed * Time.deltaTime
                : lookInput * mouseSensitivity;
            look.Rotate(degrees.x, invertY ? degrees.y : -degrees.y);

            Vector2 moveInput = input.Move;
            motor.SetMoveDirection(transform.forward * moveInput.y + transform.right * moveInput.x);

            if (head != null)
                head.localPosition = headStandingPos + Vector3.down * motor.HeightOffset;
        }
    }
}