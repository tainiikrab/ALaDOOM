namespace ALaDoom.Locomotion
{
    using UnityEngine;
    using ALaDoom.Input;

    public sealed class PlayerLocomotionInput : ILocomotionInput
    {
        private readonly IInputManager _inputManager;
        private readonly Transform _cameraTransform;

        public PlayerLocomotionInput(IInputManager inputManager, Transform cameraTransform)
        {
            _inputManager = inputManager;
            _cameraTransform = cameraTransform;
        }

        public Vector3 PlanarWorldDirection
        {
            get
            {
                Vector2 move = _inputManager.Move;
                if (move.sqrMagnitude < 0.01f)
                    return Vector3.zero;

                Vector3 forward = _cameraTransform.forward;
                forward.y = 0f;
                forward.Normalize();

                Vector3 right = _cameraTransform.right;
                right.y = 0f;
                right.Normalize();

                Vector3 direction = forward * move.y + right * move.x;
                return direction.sqrMagnitude > 1f ? direction.normalized : direction;
            }
        }
    }
}