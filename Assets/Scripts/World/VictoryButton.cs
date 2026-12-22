using System;
using ALaDoom.Interaction;
using ALaDoom.Items;
using UnityEngine;

namespace ALaDoom.World
{
[RequireComponent(typeof(Collider))]
public sealed class VictoryButton : MonoBehaviour, IInteractableWithInventory
{
    private bool _triggered;

    public event Action TriggeredEvent;

    public bool Interact(IInventory inventory)
    {
        if (_triggered)
            return true;

        _triggered = true;
        TriggeredEvent?.Invoke();
        return true;
    }
}
}
