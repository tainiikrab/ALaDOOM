using UnityEngine;

namespace ALaDoom.Items
{
public sealed class HealthPickup : MonoBehaviour
{
    [SerializeField] private ItemDefinition _item;
    [SerializeField, Min(1)] private int _amount = 25;

    private void OnTriggerEnter(Collider other)
    {
        var healable = other.GetComponentInParent<IHealable>();
        if (healable == null)
            return;

        if (!healable.TryHeal(_amount, _item.PickupSound))
            return;

        Destroy(gameObject);
    }
}
}
