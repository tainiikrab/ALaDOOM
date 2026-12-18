using System;
using ALaDoom.Combat;
using ALaDoom.Locomotion;
using UnityEngine;
using VContainer;

namespace ALaDoom.Enemies
{
public sealed class Enemy : MonoBehaviour, IDamageable
{
    [SerializeField] private EnemyDefinition _definition;
    [SerializeField] private CharacterController _controller;
    [SerializeField] private Collider _hitbox;
    [SerializeField] private SpriteRenderer _renderer;
    [SerializeField] private Transform _muzzle;
    [SerializeField] private ImpactKind _impactKind = ImpactKind.Blood;

    private readonly EnemyLocomotionInput _locomotionInput = new();

    private EnemyAI _ai;
    private IImpactEffects _effects;
    private EnemyFrameSequencer _frameSequencer;
    private Health _health;
    private CharacterLocomotion _locomotion;
    private Transform _target;

    private void Update()
    {
        bool frameSequenceFinished = _frameSequencer.Tick();

        if (_ai.State == EnemyState.Dead)
            return;

        _ai.Tick(frameSequenceFinished);
        _locomotion.Tick();
    }

    private void OnDestroy()
    {
        if (_health == null)
            return;

        _health.DamagedEvent -= OnDamaged;
        _health.DiedEvent -= OnDied;
        _frameSequencer.AttackFrameReached -= OnAttackFrameReached;
    }

    public ImpactKind ImpactKind => _impactKind;

    public void ApplyDamage(in DamageInfo info)
    {
        _health.ApplyDamage(info);
    }

    public event Action AlertedEvent;

    public event Action DidAttackEvent;

    public event Action PainEvent;

    public event Action DiedEvent;

    [Inject]
    public void Construct(Player.Player player, IImpactEffects effects)
    {
        _target = player.transform;
        _effects = effects;

        _health = new Health(_definition.Health);
        _health.DamagedEvent += OnDamaged;
        _health.DiedEvent += OnDied;

        _locomotion = new CharacterLocomotion(_controller, _locomotionInput, _definition.JumpSettings,
            _definition.MoveSettings);

        _frameSequencer = new EnemyFrameSequencer(_renderer);
        _frameSequencer.AttackFrameReached += OnAttackFrameReached;

        _ai = new EnemyAI(_definition, transform, _muzzle, _target, player.Health, _locomotionInput);
        _ai.AlertedEvent += () => AlertedEvent?.Invoke();
        _ai.AttackStartedEvent += OnAttackStarted;
        _ai.PainEvent += () => PainEvent?.Invoke();
        _ai.StateChangedEvent += OnStateChanged;

        OnStateChanged(_ai.State);
    }

    private void OnStateChanged(EnemyState state)
    {
        bool loop = state is EnemyState.Idle or EnemyState.Chase;
        EnemyFrame[] frames = state switch
        {
            EnemyState.Idle => _definition.IdleFrames,
            EnemyState.Chase => _definition.WalkFrames,
            EnemyState.Attack => _definition.AttackFrames,
            EnemyState.Pain => _definition.PainFrames,
            EnemyState.Dead => _definition.DeathFrames,
            _ => throw new ArgumentOutOfRangeException(nameof(state), state, null)
        };
        _frameSequencer.Play(frames, loop);
    }

    private void OnAttackFrameReached()
    {
        _ai.FireAttackFrame();
    }

    private void OnAttackStarted()
    {
        Vector3 aimPoint = _target.position + Vector3.up * 0.9f;
        Quaternion aim = Quaternion.LookRotation(aimPoint - _muzzle.position);
        _definition.Shot.Fire(_muzzle.position, aim, transform, _definition.ShotMask, false, _effects);
        DidAttackEvent?.Invoke();
    }

    private void OnDamaged(DamageInfo info)
    {
        if (_health.IsDead || _ai.State == EnemyState.Dead)
            return;

        _ai.NotifyDamaged();
    }

    private void OnDied()
    {
        _controller.enabled = false;
        _hitbox.enabled = false;
        _ai.NotifyDied();
        DiedEvent?.Invoke();
    }
}
}