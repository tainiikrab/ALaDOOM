using ALaDoom.Items;

namespace ALaDoom.Interaction
{
public interface IInteractableWithInventory
{
    /// <returns>false when the object refuses the use, like a locked door with no key</returns>
    bool Interact(IInventory inventory);
}
}