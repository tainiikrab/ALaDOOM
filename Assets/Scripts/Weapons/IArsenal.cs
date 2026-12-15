using System;
using System.Collections.Generic;
using ALaDoom.Audio;

namespace ALaDoom.Weapons
{
    public interface IArsenal
    {
        event Action<WeaponDefinition> WeaponAddedEvent;

        /// <summary>Raised when a different weapon ends up in hands.</summary>
        event Action<WeaponDefinition> SelectedChangedEvent;

        /// <summary>Raised by pickups after they actually gave something; carries the sound to play.</summary>
        event Action<SoundDefinition> PickedUpEvent;

        IAmmoStorage Ammo { get; }

        IReadOnlyList<WeaponDefinition> Owned { get; }

        /// <summary>Weapon currently in hands.</summary>
        WeaponDefinition Selected { get; }

        bool Has(WeaponDefinition weapon);

        bool TryAdd(WeaponDefinition weapon);

        bool HasAmmoFor(WeaponDefinition weapon);

        void Select(WeaponDefinition weapon);

        void NotifyPickedUp(SoundDefinition sound);
    }
}
