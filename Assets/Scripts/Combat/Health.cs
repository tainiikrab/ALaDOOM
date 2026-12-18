using System;
using UnityEngine;

namespace ALaDoom.Combat
{
public sealed class Health
{
    public Health(int max, int current = -1)
    {
        Max = max;
        Current = current < 0 ? max : current;
    }

    public int Current { get; private set; }

    public int Max { get; }

    public bool IsDead => Current <= 0;

    public event Action<DamageInfo> DamagedEvent;

    public event Action DiedEvent;

    public event Action HealedEvent;

    public bool Heal(int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));
        if (IsDead || Current == Max)
            return false;

        Current = Math.Min(Max, Current + amount);
        HealedEvent?.Invoke();
        return true;
    }

    public void ApplyDamage(in DamageInfo info)
    {
        if (info.Amount < 0)
        {
            Debug.LogError("Damage amount cannot be negative");
            return;
        }

        if (IsDead)
            return;

        Current = Math.Max(0, Current - info.Amount);
        DamagedEvent?.Invoke(info);
        if (IsDead)
            DiedEvent?.Invoke();
    }
}
}