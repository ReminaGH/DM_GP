using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GMPM.Player
{
    public class PlayerInputReader : MonoBehaviour, Player_Actions.IPlayerActions
    {
        private Player_Actions input;

        public Vector2 Move => input.Player.Move.ReadValue<Vector2>();
        public Vector2 Look => input.Player.Look.ReadValue<Vector2>();

        public bool LookIsGamepad { get; private set; }

        public event Action JumpPressed;
        public event Action<bool> SprintChanged;
        public event Action<bool> LeftClickChanged;
        public event Action<bool> InteractChanged;
        public event Action<bool> CrouchChanged;

        private void Awake()
        {
            input = new Player_Actions();
            input.Player.AddCallbacks(this);
        }

        private void OnEnable() => input.Enable();

        private void OnDisable() => input.Disable();

        private void OnDestroy()
        {
            input.Player.RemoveCallbacks(this);
            input.Dispose();
        }

        public string InteractBindingDisplay =>
            input.Player.Interact.GetBindingDisplayString(
                InputBinding.MaskByGroup(LookIsGamepad ? "Gamepad" : "Keyboard&Mouse"));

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
            if (context.performed) SprintChanged?.Invoke(true);
            else if (context.canceled) SprintChanged?.Invoke(false);
        }

        public void OnCrouch(InputAction.CallbackContext context)
        {
            if (context.performed) CrouchChanged?.Invoke(true);
            else if (context.canceled) CrouchChanged?.Invoke(false);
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
}

