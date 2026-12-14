using System;
using ALaDoom.Input;
using ALaDoom.Items;
using UnityEngine;

namespace ALaDoom.Interaction
{
public sealed class PlayerInteractor
{
    private const float MaxWallNormalY = 0.5f;

    private readonly Transform _camera;
    private readonly float _distance;
    private readonly IInputManager _input;
    private readonly IInventory _inventory;
    private readonly LayerMask _mask;

    public PlayerInteractor(
        Transform camera,
        IInputManager input,
        IInventory inventory,
        float distance,
        LayerMask mask)
    {
        _camera = camera;
        _input = input;
        _inventory = inventory;
        _distance = distance;
        _mask = mask;
    }

    public event Action UseDeniedEvent;

    public event Action UseFailedEvent;

    public void Tick()
    {
        if (!_input.WasInteractPressedThisFrame)
            return;

        var ray = new Ray(_camera.position, _camera.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, _distance, _mask, QueryTriggerInteraction.Collide))
        {
            var interactable = hit.collider.GetComponentInParent<IInteractableWithInventory>();
            if (interactable != null)
            {
                if (!interactable.Interact(_inventory))
                    UseDeniedEvent?.Invoke();
                return;
            }
        }

        // grunts when use hits a wall
        if (Physics.Raycast(ray, out RaycastHit solid, _distance, _mask, QueryTriggerInteraction.Ignore)
            && Mathf.Abs(solid.normal.y) < MaxWallNormalY)
            UseFailedEvent?.Invoke();
    }
}
}