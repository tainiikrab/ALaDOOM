using UnityEngine;

namespace ALaDoom.Weapons
{
    [RequireComponent(typeof(Collider))]
    public sealed class AmmoPickup : MonoBehaviour
    {
        [SerializeField] private AmmoDefinition _ammo;
        [SerializeField, Min(1)] private int _amount = 10;

        private void OnTriggerEnter(Collider other)
        {
            var owner = other.GetComponentInParent<IArsenalOwner>();
            if (owner == null)
                return;

            IArsenal arsenal = owner.Arsenal;
            if (arsenal.Ammo.Add(_ammo, _amount) == 0)
                return;

            arsenal.NotifyPickedUp(_ammo.PickupSound);
            Destroy(gameObject);
        }
    }
}
