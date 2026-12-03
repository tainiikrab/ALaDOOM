using System;
using UnityEngine;

namespace ALaDoom.Locomotion
{
[Serializable]
public sealed class MoveSettings
{
    [SerializeField, Min(0.01f)] private float _moveSpeed = 5f;

    [SerializeField, Min(1f)] private float _sprintMultiplier = 1.75f;

    [SerializeField, Min(0f)] private float _acceleration = 50f;

    [SerializeField, Min(0f)] private float _groundFriction = 3.5f;

    [SerializeField, Min(0f)] private float _airAcceleration = 0f;

    [SerializeField, Min(0f)] private float _stopSpeed = 0.2f;

    [SerializeField, Min(0f)] private float _maxStepHeight = 0.75f;

    [SerializeField, Min(0.01f)] private float _viewHeightSmooth = 16f;

    public float MoveSpeed => _moveSpeed;

    public float SprintMultiplier => _sprintMultiplier;

    public float Acceleration => _acceleration;

    public float GroundFriction => _groundFriction;

    public float AirAcceleration => _airAcceleration;

    public float StopSpeed => _stopSpeed;

    public float MaxStepHeight => _maxStepHeight;

    public float ViewHeightSmooth => _viewHeightSmooth;
}
}
