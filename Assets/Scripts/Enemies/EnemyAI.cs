using System;
using ALaDoom.Combat;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ALaDoom.Enemies
{
public enum EnemyState
{
    Idle,
    Chase,
    Attack,
    Pain,
    Dead
}

/// <summary>state machine: idle -> chase -> attack/pain + optional reload sidestep.</summary>
public sealed class EnemyAI
{
    private readonly EnemyDefinition _definition;
    private readonly EnemyLocomotionInput _locomotionInput;
    private readonly Transform _muzzle;
    private readonly Transform _self;
    private readonly RaycastHit[] _sightHits = new RaycastHit[8];
    private readonly Transform _target;
    private readonly Health _targetHealth;

    private float _nextAttackTime;
    private float _strafeSign;
    private float _strafeUntil;

    public EnemyAI(EnemyDefinition definition, Transform self, Transform muzzle, Transform target,
        Health targetHealth, EnemyLocomotionInput locomotionInput)
    {
        _definition = definition;
        _self = self;
        _muzzle = muzzle;
        _target = target;
        _targetHealth = targetHealth;
        _locomotionInput = locomotionInput;
        State = EnemyState.Idle;
    }

    public EnemyState State { get; private set; }

    public event Action AlertedEvent;

    public event Action AttackStartedEvent;

    public event Action PainEvent;

    public event Action<EnemyState> StateChangedEvent;

    public void Tick(bool frameSequenceFinished)
    {
        if (_targetHealth.IsDead)
        {
            if (State is EnemyState.Chase or EnemyState.Attack)
                SetState(EnemyState.Idle);

            return;
        }

        Vector3 toTarget = _target.position - _self.position;
        toTarget.y = 0f;
        _locomotionInput.PlanarLookDirection = toTarget;
        _locomotionInput.PlanarWorldDirection = Vector3.zero;

        switch (State)
        {
            case EnemyState.Idle:
                if (CanSeeTarget(toTarget.magnitude))
                {
                    AlertedEvent?.Invoke();
                    SetState(EnemyState.Chase);
                }

                break;
            case EnemyState.Chase:
                TickChase(toTarget);
                break;
            case EnemyState.Attack:
            case EnemyState.Pain:
                if (frameSequenceFinished)
                    SetState(EnemyState.Chase);
                break;
        }
    }

    public void NotifyDamaged()
    {
        if (State == EnemyState.Idle)
        {
            AlertedEvent?.Invoke();
            SetState(EnemyState.Chase);
        }

        if (Random.Range(0, 256) < _definition.PainChance)
        {
            PainEvent?.Invoke();
            SetState(EnemyState.Pain);
        }
    }

    public void NotifyDied()
    {
        SetState(EnemyState.Dead);
    }

    /// <summary>Called by the frame sequencer when the current frame's attack flag fires.</summary>
    public void FireAttackFrame()
    {
        if (State != EnemyState.Attack)
            return;

        _nextAttackTime = Time.time + _definition.AttackCooldown;
        AttackStartedEvent?.Invoke();
    }

    private void TickChase(Vector3 toTarget)
    {
        float distance = toTarget.magnitude;
        bool inRange = distance <= _definition.AttackRange;
        bool reloading = Time.time < _nextAttackTime;

        if (inRange && !reloading && CanSeeTarget(distance))
        {
            SetState(EnemyState.Attack);
            return;
        }

        if (inRange && reloading && _definition.StrafeWhileReloading)
        {
            if (Time.time >= _strafeUntil)
            {
                _strafeSign = Random.value < 0.5f ? -1f : 1f;
                _strafeUntil = Time.time + Random.Range(0.5f, 1.5f);
            }

            _locomotionInput.PlanarWorldDirection = Vector3.Cross(Vector3.up, toTarget.normalized) * _strafeSign;
            return;
        }

        if (distance > _definition.StopDistance)
            _locomotionInput.PlanarWorldDirection = toTarget.normalized;
    }

    private bool CanSeeTarget(float distance)
    {
        if (distance > _definition.SightRange)
            return false;

        Vector3 origin = _muzzle.position;
        Vector3 to = _target.position + Vector3.up * 0.9f - origin;
        int count = Physics.RaycastNonAlloc(origin, to.normalized, _sightHits, to.magnitude,
            _definition.ShotMask, QueryTriggerInteraction.Ignore);
        float best = float.PositiveInfinity;
        Transform first = null;
        for (int i = 0; i < count; i++)
        {
            RaycastHit hit = _sightHits[i];
            if (hit.collider.transform.IsChildOf(_self) || hit.distance >= best)
                continue;

            best = hit.distance;
            first = hit.collider.transform;
        }

        return first == null || first.IsChildOf(_target);
    }

    private void SetState(EnemyState state)
    {
        State = state;
        StateChangedEvent?.Invoke(state);
    }
}
}