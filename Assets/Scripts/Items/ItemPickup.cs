using UnityEngine;

namespace ALaDoom.Items
{
public sealed class ItemPickup : MonoBehaviour
{
    [SerializeField] private ItemDefinition _item;

    private void OnTriggerEnter(Collider other)
    {
        var owner = other.GetComponentInParent<IInventoryOwner>();
        if (owner == null)
            return;

        owner.Inventory.Add(_item);
        Destroy(gameObject);
    }
}
}