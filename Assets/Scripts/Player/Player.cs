using ALaDoom.Audio;
using ALaDoom.Combat;
using ALaDoom.Input;
using ALaDoom.Interaction;
using ALaDoom.Items;
using ALaDoom.Locomotion;
using ALaDoom.Weapons;
using UnityEngine;
using VContainer;

namespace ALaDoom.Player
{
public sealed class Player : MonoBehaviour, IInventoryOwner, IArsenalOwner, IDamageable, IHealable
{
    [Header("Health"), SerializeField, Min(1)] private int _maxHealth = 100;
    [SerializeField] private int _startHealth = 100;
    [SerializeField] private ImpactKind _impactKind = ImpactKind.Blood;

    [SerializeField] private CharacterController _controller;
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private Transform _cameraBobPivot;

    [Header("Move"), SerializeField]
    private MoveSettings _moveSettings = new();

    [Header("Jump"), SerializeField]
    private JumpSettings _jumpSettings = new();

    [Header("Interact"), SerializeField]
    private float _interactDistance = 3f;
    [SerializeField] private LayerMask _interactMask = ~0;

    [Header("Weapons"), SerializeField]
    private WeaponSwitchSettings _weaponSwitchSettings = new();
    [SerializeField, Tooltip("Layers hitscan shots can hit.")]
    private LayerMask _shotMask = Physics.DefaultRaycastLayers;
    [SerializeField, Tooltip("Edit Mode: starting weapons and ammo. Play Mode: live state, editable.")]
    private Arsenal _arsenal = new();

    [Header("Inventory"), SerializeField]
    private Inventory _inventory = new();

    [Header("Sound"), SerializeField,
     Tooltip("Player's own sound origin: weapons, pickups, pain. New sounds cut the previous one.")]
    private SoundSource _sound;
    [SerializeField] private PlayerSoundSettings _soundSettings = new();
    private WalkCameraBob _cameraBob;
    private IInputManager _input;
    private PlayerInteractor _interactor;

    private CharacterLocomotion _locomotion;
    private PlayerSoundEffects _soundEffects;
    private WeaponHandler _weaponHandler;

    public Health Health { get; private set; }

    private void Start()
    {
        _weaponHandler.Start();
    }

    private void Update()
    {
        _locomotion?.Tick();
        _interactor?.Tick();
        _weaponHandler.Tick(Time.deltaTime, _input.IsAttackPressed, _input.WeaponSlotPressedThisFrame,
            ReadWeaponCycle());
    }

    private void LateUpdate()
    {
        _cameraBob?.LateTick();
    }

    private void OnDestroy()
    {
        _cameraBob?.Dispose();
        _weaponHandler?.Dispose();
        _soundEffects?.Dispose();
    }

    public IArsenal Arsenal => _arsenal;

    public ImpactKind ImpactKind => _impactKind;

    public void ApplyDamage(in DamageInfo info)
    {
        Health.ApplyDamage(info);
    }

    public bool TryHeal(int amount, SoundDefinition pickupSound)
    {
        if (!Health.Heal(amount))
            return false;

        _arsenal.NotifyPickedUp(pickupSound);
        return true;
    }

    public IInventory Inventory => _inventory;

    [Inject]
    public void Construct(
        IInputManager input,
        IImpactEffects impactEffects,
        IWeaponViewmodel weaponViewmodel)
    {
        _input = input;
        Health = new Health(_maxHealth, _startHealth);
        _arsenal.Initialize();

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
            _inventory,
            _interactDistance,
            _interactMask);

        _weaponHandler = new WeaponHandler(
            _arsenal,
            _cameraTransform,
            transform,
            _shotMask,
            impactEffects,
            weaponViewmodel,
            _weaponSwitchSettings);

        _soundEffects = new PlayerSoundEffects(
            _sound,
            _locomotion,
            _interactor,
            _inventory,
            _arsenal,
            _weaponHandler,
            Health,
            _soundSettings);
        _soundEffects.Start();
    }

    private int ReadWeaponCycle()
    {
        if (_input.WasNextWeaponPressedThisFrame)
            return 1;
        return _input.WasPreviousWeaponPressedThisFrame ? -1 : 0;
    }
}
}