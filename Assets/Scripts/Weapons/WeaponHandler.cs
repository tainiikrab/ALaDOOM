using System;
using System.Collections.Generic;
using ALaDoom.Combat;
using UnityEngine;

namespace ALaDoom.Weapons
{
public sealed class WeaponHandler : IDisposable
{
    private readonly Transform _aim;

    private readonly IArsenal _arsenal;
    private readonly IImpactEffects _effects;
    private readonly LayerMask _hitMask;
    private readonly Transform _owner;
    private readonly WeaponSelector _selector;
    private readonly WeaponSwitchSettings _settings;
    private readonly IWeaponViewmodel _viewmodel;
    private WeaponDefinition _current;
    private int _frameIndex;
    private float _frameTimer;
    private float _lowered = 1f;
    private bool _refire;

    private State _state = State.Empty;

    public WeaponHandler(
        IArsenal arsenal,
        Transform aim,
        Transform owner,
        LayerMask hitMask,
        IImpactEffects effects,
        IWeaponViewmodel viewmodel,
        WeaponSwitchSettings settings)
    {
        _arsenal = arsenal;
        _aim = aim;
        _owner = owner;
        _hitMask = hitMask;
        _effects = effects;
        _viewmodel = viewmodel;
        _settings = settings;
        _selector = new WeaponSelector(arsenal);
    }

    public void Dispose()
    {
        _arsenal.WeaponAddedEvent -= OnWeaponAdded;
    }

    public event Action<WeaponDefinition, bool> FiredEvent;

    public void Start()
    {
        _arsenal.WeaponAddedEvent += OnWeaponAdded;
        _selector.Start();
        _viewmodel.Hide();
        BeginRaise(_arsenal.Selected);
    }

    /// <param name="slot">weapon slot starting at 1, 0 when none.</param>
    /// <param name="cycle">+1 next weapon, -1 previous, 0 none.</param>
    public void Tick(float deltaTime, bool fireHeld, int slot, int cycle)
    {
        _selector.HandleSelection(_current, slot, cycle);

        switch (_state)
        {
            case State.Raising:
                _lowered = Mathf.MoveTowards(_lowered, 0f, deltaTime / _settings.RaiseSeconds);
                _viewmodel.SetLowered(_lowered);
                if (_lowered <= 0f)
                    _state = State.Ready;
                break;

            case State.Ready:
                if (_selector.Pending != null)
                    _state = State.Lowering;
                else if (fireHeld)
                    TryStartAttack();
                break;

            case State.Firing:
                TickAttack(deltaTime, fireHeld);
                break;

            case State.Lowering:
                _lowered = Mathf.MoveTowards(_lowered, 1f, deltaTime / _settings.LowerSeconds);
                _viewmodel.SetLowered(_lowered);
                if (_lowered >= 1f)
                    SwapToPending();
                break;
        }
    }

    private void TryStartAttack()
    {
        if (!_arsenal.HasAmmoFor(_current))
        {
            _selector.RequestBestWithAmmo(_current);
            return;
        }

        _state = State.Firing;
        _refire = false;
        _frameTimer = 0f;
        StartFrame(0);
    }

    private void TickAttack(float deltaTime, bool fireHeld)
    {
        IReadOnlyList<WeaponFrame> frames = _current.FireFrames;
        _frameTimer -= deltaTime;
        while (_frameTimer <= 0f)
        {
            int next = _frameIndex + 1;
            if (next >= frames.Count)
            {
                FinishAttack();
                return;
            }

            if (frames[next].ChecksRefire && fireHeld && _arsenal.HasAmmoFor(_current))
            {
                _refire = true;
                StartFrame(0);
                continue;
            }

            StartFrame(next);
        }
    }

    private void StartFrame(int index)
    {
        _frameIndex = index;
        WeaponFrame frame = _current.FireFrames[index];
        _frameTimer += DoomTics.ToSeconds(frame.Tics);
        _viewmodel.ShowFrame(frame.Sprite);
        if (frame.Fires)
            Fire();
    }

    private void Fire()
    {
        if (_current.UsesAmmo && !_arsenal.Ammo.TryConsume(_current.Ammo, _current.AmmoPerShot))
            return;

        bool hit = _current.Shot.Fire(_aim.position, _aim.rotation, _owner, _hitMask, _refire, _effects);
        _viewmodel.PlayFlash(_current.FlashFrames);
        FiredEvent?.Invoke(_current, hit);
    }

    private void FinishAttack()
    {
        _state = State.Ready;
        _viewmodel.ShowFrame(_current.ReadySprite);
        if (!_arsenal.HasAmmoFor(_current))
            _selector.RequestBestWithAmmo(_current);
    }

    private void SwapToPending()
    {
        WeaponDefinition next = _selector.FinishPending();
        _arsenal.Select(next);
        BeginRaise(next);
    }

    private void BeginRaise(WeaponDefinition weapon)
    {
        _current = weapon;
        _viewmodel.ShowFrame(weapon.ReadySprite);
        _lowered = 1f;
        _viewmodel.SetLowered(_lowered);
        _state = State.Raising;
    }

    private void OnWeaponAdded(WeaponDefinition weapon)
    {
        _selector.NotifyWeaponAdded(weapon);
    }

    private enum State
    {
        Empty,
        Raising,
        Ready,
        Firing,
        Lowering
    }
}
}