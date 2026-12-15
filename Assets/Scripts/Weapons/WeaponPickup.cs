using UnityEngine;

namespace ALaDoom.Weapons
{
[RequireComponent(typeof(Collider))]
public sealed class WeaponPickup : MonoBehaviour
{
    [SerializeField] private WeaponDefinition _weapon;
    [SerializeField, Min(0)]
    private int _startAmmoAmount = 8;

    private void OnTriggerEnter(Collider other)
    {
        var owner = other.GetComponentInParent<IArsenalOwner>();
        if (owner == null)
            return;

        IArsenal arsenal = owner.Arsenal;
        int ammoTaken = _weapon.UsesAmmo ? arsenal.Ammo.Add(_weapon.Ammo, _startAmmoAmount) : 0;
        bool added = arsenal.TryAdd(_weapon);
        if (!added && ammoTaken == 0)
            return;

        arsenal.NotifyPickedUp(added ? _weapon.PickupSound : _weapon.Ammo.PickupSound);
        Destroy(gameObject);
    }
}
}