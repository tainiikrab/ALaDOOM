namespace ALaDoom.Input
{
    using System;
    using UnityEngine;
    using UnityEngine.InputSystem;
    using VContainer.Unity;

    public sealed class PlayerInputManager : IStartable, IDisposable, IInputManager
    {
        private InputAction _move;
        private InputAction _toggleCursor;

        public event Action ToggleCursorPressedEvent;

        public Vector2 Move => _move?.ReadValue<Vector2>() ?? Vector2.zero;

        public void Start()
        {
            InputActionAsset actions = InputSystem.actions;
            if (actions == null)
                throw new InvalidOperationException("Project-wide Input Actions are not assigned.");

            _move = actions.FindAction("Player/Move", throwIfNotFound: true);
            _toggleCursor = actions.FindAction("Player/ToggleCursor", throwIfNotFound: true);
            _toggleCursor.performed += OnToggleCursorPressed;
        }

        public void Dispose()
        {
            if (_toggleCursor != null)
                _toggleCursor.performed -= OnToggleCursorPressed;

            _toggleCursor = null;
            _move = null;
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
    }
}
