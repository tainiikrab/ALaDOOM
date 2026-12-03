using System;
using UnityEngine;

namespace ALaDoom.Locomotion
{
    public sealed class WalkCameraBob : IDisposable
    {
        private const float Amplitude = 0.08f;
        private const float BobRadiansPerMeter = 2.1f;

        private const float MinLandingSpeed = 4.5f;
        private const float DipImpulsePerSpeed = 0.8f;
        private const float MaxDipImpulse = 3f;
        private const float MaxDipOffset = 0.2f;
        private const float DipStiffness = 120f;
        private const float DipDamping = 18f;

        private readonly CharacterController _controller;
        private readonly CharacterLocomotion _locomotion;
        private readonly Transform _bobPivot;
        private readonly float _viewHeightSmooth;
        private readonly float _maxViewLag;
        private readonly BobEnvelope _envelope = new();

        private float _phase;
        private float _dipOffset;
        private float _dipVelocity;
        private float _smoothedBodyY;
        private bool _viewHeightInitialized;

        public WalkCameraBob(
            CharacterController controller,
            CharacterLocomotion locomotion,
            Transform bobPivot,
            float viewHeightSmooth,
            float maxViewLag)
        {
            _controller = controller;
            _locomotion = locomotion;
            _bobPivot = bobPivot;
            _viewHeightSmooth = viewHeightSmooth;
            _maxViewLag = maxViewLag;
        }

        public void Start()
        {
            _locomotion.LandedEvent += OnLanded;
        }

        public void Dispose()
        {
            _locomotion.LandedEvent -= OnLanded;
        }

        public void LateTick()
        {
            float deltaTime = Time.deltaTime;
            Vector3 velocity = _controller.velocity;
            velocity.y = 0f;
            float horizontalSpeed = velocity.magnitude;

            _envelope.Update(horizontalSpeed, _controller.isGrounded, deltaTime);
            if (_envelope.IsActive)
                _phase += horizontalSpeed * BobRadiansPerMeter * deltaTime;
            else if (_envelope.Weight == 0f)
                _phase = 0f;

            UpdateLandingDip(deltaTime);

            float offsetY = Mathf.Sin(_phase) * Amplitude * _envelope.Weight + _dipOffset + ViewHeightLag(deltaTime);
            _bobPivot.localPosition = new Vector3(0f, offsetY, 0f);
        }

        private float ViewHeightLag(float deltaTime)
        {
            float currentY = _controller.transform.position.y;
            if (!_viewHeightInitialized)
            {
                _smoothedBodyY = currentY;
                _viewHeightInitialized = true;
                return 0f;
            }

            float blend = 1f - Mathf.Exp(-_viewHeightSmooth * deltaTime);
            _smoothedBodyY = Mathf.Lerp(_smoothedBodyY, currentY, blend);
            _smoothedBodyY = Mathf.Clamp(_smoothedBodyY, currentY - _maxViewLag, currentY + _maxViewLag);
            return _smoothedBodyY - currentY;
        }

        private void OnLanded(float impactSpeed)
        {
            if (impactSpeed < MinLandingSpeed)
                return;

            float impulse = Mathf.Min((impactSpeed - MinLandingSpeed) * DipImpulsePerSpeed, MaxDipImpulse);
            _dipVelocity -= impulse;
        }

        private void UpdateLandingDip(float deltaTime)
        {
            float acceleration = -DipStiffness * _dipOffset - DipDamping * _dipVelocity;
            _dipVelocity += acceleration * deltaTime;
            _dipOffset += _dipVelocity * deltaTime;

            if (_dipOffset < -MaxDipOffset)
            {
                _dipOffset = -MaxDipOffset;
                _dipVelocity = Mathf.Max(_dipVelocity, 0f);
            }
        }
    }
}
