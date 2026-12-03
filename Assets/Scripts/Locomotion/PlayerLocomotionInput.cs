using ALaDoom.Input;
using UnityEngine;

namespace ALaDoom.Locomotion
{
    public sealed class PlayerLocomotionInput : ILocomotionInput
    {
        private readonly IInputManager _inputManager;
        private readonly Transform _cameraTransform;

        public PlayerLocomotionInput(IInputManager inputManager, Transform cameraTransform)
        {
            _inputManager = inputManager;
            _cameraTransform = cameraTransform;
        }

        public bool IsSprinting => _inputManager.IsSprintPressed;

        public bool JumpRequested => _inputManager.WasJumpPressedThisFrame;

        public Vector3 PlanarLookDirection
        {
            get
            {
                Vector3 forward = _cameraTransform.forward;
                forward.y = 0f;
                return forward.sqrMagnitude > 0.0001f ? forward.normalized : Vector3.forward;
            }
        }

        public Vector3 PlanarWorldDirection
        {
            get
            {
                Vector2 move = _inputManager.Move;
                if (move.sqrMagnitude < 0.01f)
                    return Vector3.zero;

                Vector3 forward = PlanarLookDirection;
                Vector3 right = new Vector3(forward.z, 0f, -forward.x);

                Vector3 direction = forward * move.y + right * move.x;
                return direction.sqrMagnitude > 1f ? direction.normalized : direction;
            }
        }
    }
}
