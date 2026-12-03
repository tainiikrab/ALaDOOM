using ALaDoom.Items;

namespace ALaDoom.Interaction
{
    public interface IInteractableWithInventory
    {
        void Interact(IInventory inventory);
    }
}
