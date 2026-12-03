using System;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace ALaDoom.Input
{
public sealed class PlayerInputManager : IStartable, IDisposable, IInputManager
    {
        private readonly InputSystem_Actions _actions = new();

        public event Action ToggleCursorPressedEvent;

        public Vector2 Move => _actions.Player.Move.ReadValue<Vector2>();

        public bool IsSprintPressed => _actions.Player.Sprint.IsPressed();

        public bool WasJumpPressedThisFrame => _actions.Player.Jump.WasPressedThisFrame();

        public bool WasInteractPressedThisFrame => _actions.Player.Interact.WasPressedThisFrame();

        public void Start()
        {
            _actions.Player.Enable();
            _actions.Player.ToggleCursor.performed += OnToggleCursorPressed;
        }

        public void Dispose()
        {
            _actions.Player.ToggleCursor.performed -= OnToggleCursorPressed;
            _actions.Player.Disable();
            _actions.Dispose();
        }

        private void OnToggleCursorPressed(InputAction.CallbackContext _)
        {
            ToggleCursorPressedEvent?.Invoke();
        }
    }

    public interface IInputManager
    {
        event Action ToggleCursorPressedEvent;
        Vector2 Move { get; }
        bool IsSprintPressed { get; }
        bool WasJumpPressedThisFrame { get; }
        bool WasInteractPressedThisFrame { get; }
    }
}
