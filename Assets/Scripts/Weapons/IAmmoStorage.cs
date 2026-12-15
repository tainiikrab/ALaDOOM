using System;

namespace ALaDoom.Weapons
{
    public interface IAmmoStorage
    {
        event Action<AmmoDefinition> ChangedEvent;

        int Get(AmmoDefinition ammo);

        bool Has(AmmoDefinition ammo, int amount);

        bool TryConsume(AmmoDefinition ammo, int amount);

        /// <returns>How much was actually taken (0 when full).</returns>
        int Add(AmmoDefinition ammo, int amount);
    }
}
