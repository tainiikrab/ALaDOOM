using System;
using System.Collections.Generic;
using ALaDoom.Audio;
using UnityEngine;

namespace ALaDoom.Weapons
{
    [Serializable]
    public sealed class Arsenal : IArsenal
    {
        [SerializeField, Tooltip("Starting weapons; the first one is in hands. Edit before Play Mode; changes during play are not tracked.")]
        private List<WeaponDefinition> _owned = new();
        [SerializeField] private AmmoStorage _ammo = new();

        public event Action<WeaponDefinition> WeaponAddedEvent;

        public event Action<WeaponDefinition> SelectedChangedEvent;

        public event Action<SoundDefinition> PickedUpEvent;

        public IAmmoStorage Ammo => _ammo;

        public IReadOnlyList<WeaponDefinition> Owned => _owned;

        public WeaponDefinition Selected { get; private set; }

        public void Initialize()
        {
            if (_owned.Count == 0)
                throw new InvalidOperationException("Player arsenal has no weapons. Assign them on Player.");

            for (int i = 0; i < _owned.Count; i++)
            {
                WeaponDefinition weapon = _owned[i];
                if (weapon == null)
                    throw new InvalidOperationException($"Player arsenal has an empty weapon entry at index {i}.");
                if (_owned.IndexOf(weapon) != i)
                    throw new InvalidOperationException($"Player arsenal lists '{weapon.name}' twice.");
            }

            _ammo.Initialize();
            Selected = _owned[0];
        }

        public bool Has(WeaponDefinition weapon)
        {
            Require(weapon);
            return _owned.Contains(weapon);
        }

        public bool TryAdd(WeaponDefinition weapon)
        {
            if (Has(weapon))
                return false;

            _owned.Add(weapon);
            WeaponAddedEvent?.Invoke(weapon);
            return true;
        }

        public bool HasAmmoFor(WeaponDefinition weapon)
        {
            Require(weapon);
            return !weapon.UsesAmmo || _ammo.Has(weapon.Ammo, weapon.AmmoPerShot);
        }

        public void Select(WeaponDefinition weapon)
        {
            if (!Has(weapon))
                throw new InvalidOperationException($"Weapon '{weapon.name}' is not owned.");
            if (Selected == weapon)
                return;

            Selected = weapon;
            SelectedChangedEvent?.Invoke(weapon);
        }

        public void NotifyPickedUp(SoundDefinition sound)
        {
            PickedUpEvent?.Invoke(sound);
        }

        private static void Require(WeaponDefinition weapon)
        {
            if (weapon == null)
                throw new ArgumentNullException(nameof(weapon));
        }
    }
}
