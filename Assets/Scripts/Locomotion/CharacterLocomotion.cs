using System;
using UnityEngine;

namespace ALaDoom.Locomotion
{
public sealed class CharacterLocomotion
    {
        private const float GroundedGravity = -2f;

        private readonly CharacterController _controller;
        private readonly Transform _body;
        private readonly ILocomotionInput _input;
        private readonly JumpSettings _jumpSettings;
        private readonly MoveSettings _moveSettings;

        private Vector3 _planarVelocity;
        private float _verticalVelocity;
        private float _lastGroundedTime = float.NegativeInfinity;
        private float _lastJumpPressedTime = float.NegativeInfinity;
        private bool _wasGrounded = true;

        public event Action JumpedEvent;

        public event Action<float> LandedEvent;

        public CharacterLocomotion(CharacterController controller, ILocomotionInput input, JumpSettings jumpSettings,
            MoveSettings moveSettings)
        {
            _controller = controller;
            _body = controller.transform;
            _input = input;
            _jumpSettings = jumpSettings;
            _moveSettings = moveSettings;
        }

        public void Tick()
        {
            float deltaTime = Time.deltaTime;
            bool grounded = _controller.isGrounded;

            float startVelocity = UpdateVerticalVelocity(grounded, Time.time, deltaTime);
            UpdatePlanarVelocity(grounded, deltaTime);

            _controller.stepOffset = _verticalVelocity > 0f ? 0f : _moveSettings.MaxStepHeight;

            Vector3 displacement = _planarVelocity * deltaTime;
            displacement.y = (startVelocity + _verticalVelocity) * 0.5f * deltaTime;
            CollisionFlags flags = _controller.Move(displacement);

            if ((flags & CollisionFlags.Above) != 0 && _verticalVelocity > 0f)
                _verticalVelocity = 0f;

            bool groundedNow = _controller.isGrounded;
            if (groundedNow && !_wasGrounded && _verticalVelocity < 0f)
                LandedEvent?.Invoke(-_verticalVelocity);
            _wasGrounded = groundedNow;

            Vector3 look = _input.PlanarLookDirection;
            if (look.sqrMagnitude > 0.01f)
                _body.rotation = Quaternion.LookRotation(look);
        }

        private float UpdateVerticalVelocity(bool grounded, float now, float deltaTime)
        {
            if (grounded && _verticalVelocity <= 0f)
                _lastGroundedTime = now;

            if (_input.JumpRequested)
                _lastJumpPressedTime = now;

            if (now - _lastGroundedTime <= _jumpSettings.CoyoteTime
                && now - _lastJumpPressedTime <= _jumpSettings.JumpBufferTime)
            {
                _verticalVelocity = Mathf.Sqrt(2f * _jumpSettings.JumpHeight * Mathf.Abs(Physics.gravity.y));
                _lastGroundedTime = float.NegativeInfinity;
                _lastJumpPressedTime = float.NegativeInfinity;
                JumpedEvent?.Invoke();
            }

            if (grounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = GroundedGravity;
                return _verticalVelocity;
            }

            float startVelocity = _verticalVelocity;
            float gravity = Physics.gravity.y;
            if (_verticalVelocity < 0f)
                gravity *= _jumpSettings.FallGravityMultiplier;

            _verticalVelocity = Mathf.Max(_verticalVelocity + gravity * deltaTime, -_jumpSettings.MaxFallSpeed);
            return startVelocity;
        }

        private void UpdatePlanarVelocity(bool grounded, float deltaTime)
        {
            Vector3 wish = _input.PlanarWorldDirection;
            bool hasInput = wish.sqrMagnitude >= 0.01f;

            if (grounded)
                _planarVelocity *= Mathf.Exp(-_moveSettings.GroundFriction * deltaTime);

            float accel = grounded ? _moveSettings.Acceleration : _moveSettings.AirAcceleration;
            _planarVelocity += wish * (accel * deltaTime);

            if (grounded && hasInput)
            {
                float maxSpeed = _moveSettings.MoveSpeed * (_input.IsSprinting ? _moveSettings.SprintMultiplier : 1f);
                _planarVelocity = Vector3.ClampMagnitude(_planarVelocity, maxSpeed);
            }
            else if (!hasInput && _planarVelocity.sqrMagnitude < _moveSettings.StopSpeed * _moveSettings.StopSpeed)
            {
                _planarVelocity = Vector3.zero;
            }
        }
    }
}