namespace ALaDoom.Player
{
    using UnityEngine;
    using VContainer;
    using ALaDoom.Input;
    using ALaDoom.Items;
    using ALaDoom.Interaction;
    using ALaDoom.Locomotion;

    public sealed class Player : MonoBehaviour
    {
        [SerializeField] private CharacterController _controller;
        [SerializeField] private Transform _cameraTransform;
        [SerializeField] private Transform _cameraBobPivot;

        [Header("Move")]
        [SerializeField] private MoveSettings _moveSettings = new();

        [Header("Jump")]
        [SerializeField] private JumpSettings _jumpSettings = new();

        [Header("Interact")]
        [SerializeField] private float _interactDistance = 3f;
        [SerializeField] private LayerMask _interactMask = ~0;

        private CharacterLocomotion _locomotion;
        private WalkCameraBob _cameraBob;
        private PlayerInteractor _interactor;

        public IInventory Inventory { get; private set; }

        [Inject]
        public void Construct(IInputManager input, IInventory inventory)
        {
            Inventory = inventory;
            var locomotionInput = new PlayerLocomotionInput(input, _cameraTransform);
            _locomotion = new CharacterLocomotion(
                _controller,
                locomotionInput,
                _jumpSettings,
                _moveSettings);
            _cameraBob = new WalkCameraBob(
                _controller,
                _locomotion,
                _cameraBobPivot,
                _moveSettings.ViewHeightSmooth,
                _moveSettings.MaxStepHeight);
            _cameraBob.Start();
            _interactor = new PlayerInteractor(
                _cameraTransform,
                input,
                inventory,
                _interactDistance,
                _interactMask);
        }

        private void Update()
        {
            _locomotion?.Tick();
            _interactor?.Tick();
        }

        private void LateUpdate()
        {
            _cameraBob?.LateTick();
        }

        private void OnDestroy()
        {
            _cameraBob?.Dispose();
        }
    }
}