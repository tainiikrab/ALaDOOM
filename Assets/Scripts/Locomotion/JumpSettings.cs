using System;
using UnityEngine;

namespace ALaDoom.Locomotion
{
[Serializable]
public sealed class JumpSettings
{
    [SerializeField, Min(0f)] private float _jumpHeight = 1.2f;

    [SerializeField, Min(0f)] private float _coyoteTime = 0.12f;

    [SerializeField, Min(0f)] private float _jumpBufferTime = 0.12f;

    [SerializeField, Min(1f)] private float _fallGravityMultiplier = 1.6f;

    [SerializeField, Min(0.1f)] private float _maxFallSpeed = 30f;

    public float JumpHeight => _jumpHeight;
    public float CoyoteTime => _coyoteTime;
    public float JumpBufferTime => _jumpBufferTime;
    public float FallGravityMultiplier => _fallGravityMultiplier;
    public float MaxFallSpeed => _maxFallSpeed;
}
}