namespace ALaDoom.Locomotion
{
    using UnityEngine;
    using VContainer.Unity;

    public sealed class CharacterLocomotion : ITickable
    {
        private const float GroundedGravity = -2f;

        private readonly CharacterController _controller;
        private readonly Transform _body;
        private readonly ILocomotionInput _input;
        private readonly float _moveSpeed;

        private float _verticalVelocity;

        public CharacterLocomotion(CharacterController controller, ILocomotionInput input, float moveSpeed = 5f)
        {
            _controller = controller;
            _body = controller.transform;
            _input = input;
            _moveSpeed = moveSpeed;
        }

        public void Tick()
        {
            Vector3 planar = _input.PlanarWorldDirection;
            Vector3 horizontal = planar * _moveSpeed;

            if (_controller.isGrounded)
            {
                if (_verticalVelocity < 0f)
                    _verticalVelocity = GroundedGravity;
            }
            else
            {
                _verticalVelocity += Physics.gravity.y * Time.deltaTime;
            }

            Vector3 velocity = horizontal;
            velocity.y = _verticalVelocity;
            _controller.Move(velocity * Time.deltaTime);

            if (planar.sqrMagnitude > 0.01f)
                _body.rotation = Quaternion.LookRotation(planar);
        }
    }
}