using System;
using System.Collections.Generic;

namespace ALaDoom.Weapons
{
public sealed class WeaponSelector
{
    private static readonly Comparison<WeaponDefinition> CycleComparison = (a, b) =>
        a.Slot != b.Slot ? a.Slot.CompareTo(b.Slot) : a.SlotOrder.CompareTo(b.SlotOrder);

    private readonly IArsenal _arsenal;
    private readonly List<WeaponDefinition> _cycleOrder = new();

    public WeaponSelector(IArsenal arsenal)
    {
        _arsenal = arsenal;
    }

    public WeaponDefinition Pending { get; private set; }

    public void Start()
    {
        RebuildCycleOrder();
    }

    public void NotifyWeaponAdded(WeaponDefinition weapon)
    {
        RebuildCycleOrder();
        Request(weapon);
    }

    /// <param name="slot">weapon slot starting at 1, 0 when none.</param>
    /// <param name="cycle">+1 next weapon, -1 previous, 0 none.</param>
    public void HandleSelection(WeaponDefinition current, int slot, int cycle)
    {
        WeaponDefinition target = Pending != null ? Pending : current;
        if (slot > 0)
            Request(FindInSlot(target, slot));
        else if (cycle != 0)
            Request(FindCycled(target, cycle));
    }

    public void RequestBestWithAmmo(WeaponDefinition current)
    {
        WeaponDefinition best = null;
        foreach (WeaponDefinition weapon in _arsenal.Owned)
        {
            if (weapon == current || !_arsenal.HasAmmoFor(weapon))
                continue;
            if (best == null || weapon.AutoSelectPriority > best.AutoSelectPriority)
                best = weapon;
        }

        Request(best);
    }

    public WeaponDefinition FinishPending()
    {
        WeaponDefinition next = Pending;
        Pending = null;
        return next;
    }

    private void Request(WeaponDefinition weapon)
    {
        if (weapon == null || weapon == Pending)
            return;

        Pending = weapon;
    }

    private WeaponDefinition FindInSlot(WeaponDefinition target, int slot)
    {
        int count = _cycleOrder.Count;
        int start = target.Slot == slot ? _cycleOrder.IndexOf(target) + 1 : 0;
        for (int i = 0; i < count; i++)
        {
            WeaponDefinition candidate = _cycleOrder[(start + i) % count];
            if (candidate.Slot == slot && _arsenal.HasAmmoFor(candidate))
                return candidate;
        }

        return null;
    }

    private WeaponDefinition FindCycled(WeaponDefinition target, int direction)
    {
        int count = _cycleOrder.Count;
        int index = _cycleOrder.IndexOf(target);
        for (int step = 1; step <= count; step++)
        {
            WeaponDefinition candidate = _cycleOrder[Wrap(index + direction * step, count)];
            if (_arsenal.HasAmmoFor(candidate))
                return candidate;
        }

        return null;
    }

    private void RebuildCycleOrder()
    {
        _cycleOrder.Clear();
        _cycleOrder.AddRange(_arsenal.Owned);
        _cycleOrder.Sort(CycleComparison);
    }

    private static int Wrap(int value, int count)
    {
        return (value % count + count) % count;
    }
}
}