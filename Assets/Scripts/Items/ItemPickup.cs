using UnityEngine;

namespace ALaDoom.Items
{
    public sealed class ItemPickup : MonoBehaviour
    {
        [SerializeField] private ItemDefinition _item;

        private void OnTriggerEnter(Collider other)
        {
            var player = other.GetComponentInParent<ALaDoom.Player.Player>();
            if (player == null)
                return;

            player.Inventory.Add(_item);
            Destroy(gameObject);
        }
    }
}
