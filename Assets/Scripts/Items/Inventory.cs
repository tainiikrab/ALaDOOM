using System.Collections.Generic;

namespace ALaDoom.Items
{
public interface IInventory
{
    bool Has(ItemDefinition item);
    void Add(ItemDefinition item);
}

public sealed class Inventory : IInventory
{
    private readonly HashSet<ItemDefinition> _items = new();

    public bool Has(ItemDefinition item)
    {
        return item != null && _items.Contains(item);
    }

    public void Add(ItemDefinition item)
    {
        if (item != null)
            _items.Add(item);
    }
}
}