using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour, Player_Actions.IPlayerActions
{
    private Player_Actions input;

    public Vector2 Move => input.Player.Move.ReadValue<Vector2>();
    public Vector2 Look => input.Player.Look.ReadValue<Vector2>();

    public bool LookIsGamepad { get; private set; }

    public bool SprintHeld { get; private set; }
    public bool CrouchHeld { get; private set; }

    public event Action JumpPressed;
    public event Action<bool> LeftClickChanged;
    public event Action<bool> InteractChanged;
    public event Action<bool> CrouchChanged;

    private void Awake()
    {
        input = new Player_Actions();
        input.Player.AddCallbacks(this);
    }

    private void OnEnable() => input.Enable();

    private void OnDisable()
    {
        input.Disable();
        SprintHeld = false;
        CrouchHeld = false;
    }

    private void OnDestroy()
    {
        input.Player.RemoveCallbacks(this);
        input.Dispose();
    }

    public void OnMove(InputAction.CallbackContext context) { }

    public void OnLook(InputAction.CallbackContext context)
    {
        if (context.performed)
            LookIsGamepad = context.control?.device is Gamepad;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
            JumpPressed?.Invoke();
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed) SprintHeld = true;
        else if (context.canceled) SprintHeld = false;
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
        if (context.performed) { CrouchHeld = true; CrouchChanged?.Invoke(true); }
        else if (context.canceled) { CrouchHeld = false; CrouchChanged?.Invoke(false); }
    }

    public void OnLeftClick(InputAction.CallbackContext context)
    {
        if (context.performed) LeftClickChanged?.Invoke(true);
        else if (context.canceled) LeftClickChanged?.Invoke(false);
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed) InteractChanged?.Invoke(true);
        else if (context.canceled) InteractChanged?.Invoke(false);
    }
}
