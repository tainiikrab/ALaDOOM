using UnityEngine;
using ALaDoom.Input;
using ALaDoom.Items;

namespace ALaDoom.Interaction
{
    public sealed class PlayerInteractor
    {
        private readonly Transform _camera;
        private readonly IInputManager _input;
        private readonly IInventory _inventory;
        private readonly float _distance;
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

        public void Tick()
        {
            if (!_input.WasInteractPressedThisFrame)
                return;

            Ray ray = new Ray(_camera.position, _camera.forward);
            if (!Physics.Raycast(ray, out RaycastHit hit, _distance, _mask, QueryTriggerInteraction.Collide))
                return;

            var interactable = hit.collider.GetComponentInParent<IInteractableWithInventory>();
            interactable?.Interact(_inventory);
        }
    }
}
