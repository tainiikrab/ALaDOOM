using System;
using System.Collections.Generic;
using UnityEngine;

namespace ALaDoom.Weapons
{
    [Serializable]
    public sealed class AmmoStorage : IAmmoStorage
    {
        [SerializeField, Tooltip("Starting ammo per type. Edit before Play Mode; changes during play are not tracked.")]
        private Dictionary<AmmoDefinition, int> _amounts = new();

        public event Action<AmmoDefinition> ChangedEvent;

        public void Initialize()
        {
            foreach (KeyValuePair<AmmoDefinition, int> pair in _amounts)
            {
                if (pair.Key == null)
                    throw new InvalidOperationException("Ammo storage has an entry without ammo type.");
                if (pair.Value < 0 || pair.Value > pair.Key.MaxAmount)
                    throw new InvalidOperationException(
                        $"Ammo '{pair.Key.name}' = {pair.Value} is outside 0..{pair.Key.MaxAmount}.");
            }
        }

        public int Get(AmmoDefinition ammo)
        {
            if (ammo == null)
                throw new ArgumentNullException(nameof(ammo));
            return _amounts.TryGetValue(ammo, out int amount) ? amount : 0;
        }

        public bool Has(AmmoDefinition ammo, int amount) => Get(ammo) >= amount;

        public bool TryConsume(AmmoDefinition ammo, int amount)
        {
            RequireNonNegative(amount);
            int current = Get(ammo);
            if (current < amount)
                return false;
            if (amount > 0)
                Set(ammo, current - amount);
            return true;
        }

        public int Add(AmmoDefinition ammo, int amount)
        {
            RequireNonNegative(amount);
            int current = Get(ammo);
            int added = Math.Min(amount, ammo.MaxAmount - current);
            if (added <= 0)
                return 0;

            Set(ammo, current + added);
            return added;
        }

        private void Set(AmmoDefinition ammo, int value)
        {
            _amounts[ammo] = value;
            ChangedEvent?.Invoke(ammo);
        }

        private static void RequireNonNegative(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "Amount cannot be negative.");
        }
    }
}
