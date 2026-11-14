namespace ALaDoom.Input
{
    using System;
    using UnityEngine;
    using VContainer.Unity;

    public sealed class CursorVisibilityController : IStartable, IDisposable
    {
        private readonly IInputManager _inputManager;
        private readonly bool _hideOnStart;

        private bool _isCursorVisible;
        private bool _gameplayLocked;

        public CursorVisibilityController(IInputManager inputManager, bool hideOnStart = true)
        {
            _inputManager = inputManager;
            _hideOnStart = hideOnStart;
        }

        public void Start()
        {
            _isCursorVisible = !_hideOnStart;
            _inputManager.ToggleCursorPressedEvent += OnToggleCursorPressed;
            ApplyGameplayLock();
        }

        public void Dispose()
        {
            _inputManager.ToggleCursorPressedEvent -= OnToggleCursorPressed;
        }

        public void SetGameplayLocked(bool locked)
        {
            _gameplayLocked = locked;
            ApplyGameplayLock();
        }

        private void OnToggleCursorPressed()
        {
            _isCursorVisible = !_isCursorVisible;
            ApplyGameplayLock();
        }

        private void ApplyGameplayLock()
        {
            bool visible = _gameplayLocked || _isCursorVisible;
            Cursor.visible = visible;
            Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Locked;
        }
    }
}