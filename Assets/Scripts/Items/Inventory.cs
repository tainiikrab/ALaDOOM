using System;
using System.Collections.Generic;
using UnityEngine;

namespace ALaDoom.Items
{
public interface IInventory
{
    event Action<ItemDefinition> ItemAddedEvent;

    bool Has(ItemDefinition item);
    void Add(ItemDefinition item);
}

[Serializable]
public sealed class Inventory : IInventory
{
    [SerializeField] private List<ItemDefinition> _items = new();

    public event Action<ItemDefinition> ItemAddedEvent;

    public bool Has(ItemDefinition item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));
        return _items.Contains(item);
    }

    public void Add(ItemDefinition item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));
        if (_items.Contains(item))
            return;

        _items.Add(item);
        ItemAddedEvent?.Invoke(item);
    }
}
}