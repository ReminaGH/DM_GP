using UnityEngine;

[RequireComponent(typeof(PlayerInputReader), typeof(CharacterMotor), typeof(FirstPersonLook))]
public class PlayerController : MonoBehaviour
{
    [Header("Look Preferences")]
    [Tooltip("Mouse: degrees per unit of mouse movement.")]
    [SerializeField] private float mouseSensitivity = 0.1f;
    [Tooltip("Gamepad: degrees per second at full stick.")]
    [SerializeField] private float gamepadLookSpeed = 180f;
    [SerializeField] private bool invertY;

    [Tooltip("Lock and hide the cursor when play starts. Menus should unlock it.")]
    [SerializeField] private bool lockCursorOnStart = true;

    private PlayerInputReader input;
    private CharacterMotor    motor;
    private FirstPersonLook   look;

    public float MouseSensitivity { get => mouseSensitivity; set => mouseSensitivity = value; }
    public float GamepadLookSpeed { get => gamepadLookSpeed; set => gamepadLookSpeed = value; }
    public bool InvertY { get => invertY; set => invertY = value; }

    private void Awake()
    {
        input = GetComponent<PlayerInputReader>();
        motor = GetComponent<CharacterMotor>();
        look  = GetComponent<FirstPersonLook>();
    }

    private void OnEnable() => input.JumpPressed += motor.RequestJump;

    private void OnDisable()
    {
        input.JumpPressed -= motor.RequestJump;
        motor.SetMoveDirection(Vector3.zero);
        motor.SetSprinting(false);
    }

    private void Start()
    {
        if (lockCursorOnStart)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void Update()
    {
        Vector2 lookInput = input.Look;
        Vector2 degrees   = input.LookIsGamepad
            ? lookInput * gamepadLookSpeed * Time.deltaTime
            : lookInput * mouseSensitivity;
        look.Rotate(degrees.x, invertY ? degrees.y : -degrees.y);

        Vector2 moveInput = input.Move;
        motor.SetMoveDirection(transform.forward * moveInput.y + transform.right * moveInput.x);
        motor.SetSprinting(input.SprintHeld);
    }
}
