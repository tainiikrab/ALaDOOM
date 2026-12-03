using System.Collections.Generic;
using ALaDoom.Interaction;
using ALaDoom.Items;
using UnityEngine;

namespace ALaDoom.World
{
[RequireComponent(typeof(Collider))]
public sealed class LockedDoor : MonoBehaviour, IInteractableWithInventory
{
    [SerializeField] private ItemDefinition _requiredKey;
    [SerializeField] private DoorRaiseAnimator _raiseAnimator;
    [SerializeField] private float _headClearance = 0.05f;

    private readonly HashSet<CharacterController> _playersInPortal = new();

    private bool _unlocked;

    public void Interact(IInventory inventory)
    {
        if (_raiseAnimator == null || inventory == null)
            return;

        if (_requiredKey != null && !_unlocked)
        {
            if (!inventory.Has(_requiredKey))
                return;
            _unlocked = true;
        }

        _raiseAnimator.Toggle();
    }

    public bool TryGetMinimumDoorBottomWorldY(out float minBottomY)
    {
        minBottomY = float.NegativeInfinity;
        foreach (CharacterController controller in _playersInPortal)
        {
            if (controller != null)
                minBottomY = Mathf.Max(minBottomY, controller.transform.position.y + controller.height + _headClearance);
        }

        return !float.IsNegativeInfinity(minBottomY);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<CharacterController>(out CharacterController controller))
            _playersInPortal.Add(controller);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<CharacterController>(out CharacterController controller))
            _playersInPortal.Remove(controller);
    }
}
}
