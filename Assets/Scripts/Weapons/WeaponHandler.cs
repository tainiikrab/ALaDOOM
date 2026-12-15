using System;
using System.Collections.Generic;
using ALaDoom.Combat;
using UnityEngine;

namespace ALaDoom.Weapons
{
public sealed class WeaponHandler : IDisposable
{
    private static readonly Comparison<WeaponDefinition> CycleComparison = (a, b) =>
        a.Slot != b.Slot ? a.Slot.CompareTo(b.Slot) : a.SlotOrder.CompareTo(b.SlotOrder);
    private readonly Transform _aim;

    private readonly IArsenal _arsenal;
    private readonly List<WeaponDefinition> _cycleOrder = new();
    private readonly IImpactEffects _effects;
    private readonly LayerMask _hitMask;
    private readonly Transform _owner;
    private readonly WeaponSwitchSettings _settings;
    private readonly IWeaponViewmodel _viewmodel;
    private WeaponDefinition _current;
    private int _frameIndex;
    private float _frameTimer;
    private float _lowered = 1f;
    private WeaponDefinition _pending;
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
    }

    private WeaponDefinition Target => _pending != null ? _pending : _current;

    public void Dispose()
    {
        _arsenal.WeaponAddedEvent -= OnWeaponAdded;
    }

    public event Action<WeaponDefinition, bool> FiredEvent;

    public void Start()
    {
        _arsenal.WeaponAddedEvent += OnWeaponAdded;
        RebuildCycleOrder();
        _viewmodel.Hide();
        BeginRaise(_arsenal.Selected);
    }

    /// <param name="slot">weapon slot starting at 1, 0 when none.</param>
    /// <param name="cycle">+1 next weapon, -1 previous, 0 none.</param>
    public void Tick(float deltaTime, bool fireHeld, int slot, int cycle)
    {
        HandleSelection(slot, cycle);

        switch (_state)
        {
            case State.Raising:
                _lowered = Mathf.MoveTowards(_lowered, 0f, deltaTime / _settings.RaiseSeconds);
                _viewmodel.SetLowered(_lowered);
                if (_lowered <= 0f)
                    _state = State.Ready;
                break;

            case State.Ready:
                if (_pending != null)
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
            RequestBestWithAmmo();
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
            RequestBestWithAmmo();
    }

    private void SwapToPending()
    {
        WeaponDefinition next = _pending;
        _pending = null;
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

    private void HandleSelection(int slot, int cycle)
    {
        if (slot > 0)
            Request(FindInSlot(slot));
        else if (cycle != 0)
            Request(FindCycled(cycle));
    }

    private void Request(WeaponDefinition weapon)
    {
        if (weapon == null || weapon == Target)
            return;

        _pending = weapon;
    }

    private WeaponDefinition FindInSlot(int slot)
    {
        int count = _cycleOrder.Count;
        WeaponDefinition target = Target;
        int start = target.Slot == slot ? _cycleOrder.IndexOf(target) + 1 : 0;
        for (int i = 0; i < count; i++)
        {
            WeaponDefinition candidate = _cycleOrder[(start + i) % count];
            if (candidate.Slot == slot && _arsenal.HasAmmoFor(candidate))
                return candidate;
        }

        return null;
    }

    private WeaponDefinition FindCycled(int direction)
    {
        int count = _cycleOrder.Count;
        int index = _cycleOrder.IndexOf(Target);
        for (int step = 1; step <= count; step++)
        {
            WeaponDefinition candidate = _cycleOrder[Wrap(index + direction * step, count)];
            if (_arsenal.HasAmmoFor(candidate))
                return candidate;
        }

        return null;
    }

    private void RequestBestWithAmmo()
    {
        WeaponDefinition best = null;
        foreach (WeaponDefinition weapon in _arsenal.Owned)
        {
            if (weapon == _current || !_arsenal.HasAmmoFor(weapon))
                continue;
            if (best == null || weapon.AutoSelectPriority > best.AutoSelectPriority)
                best = weapon;
        }

        Request(best);
    }

    private void RebuildCycleOrder()
    {
        _cycleOrder.Clear();
        _cycleOrder.AddRange(_arsenal.Owned);
        _cycleOrder.Sort(CycleComparison);
    }

    private void OnWeaponAdded(WeaponDefinition weapon)
    {
        RebuildCycleOrder();
        Request(weapon);
    }

    private static int Wrap(int value, int count)
    {
        return (value % count + count) % count;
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