using System;
using ALaDoom.Audio;
using ALaDoom.Combat;
using ALaDoom.Interaction;
using ALaDoom.Items;
using ALaDoom.Locomotion;
using ALaDoom.Weapons;

namespace ALaDoom.Player
{
    public sealed class PlayerSoundEffects : IDisposable
    {
        private readonly SoundSource _source;
        private readonly CharacterLocomotion _locomotion;
        private readonly PlayerInteractor _interactor;
        private readonly IInventory _inventory;
        private readonly IArsenal _arsenal;
        private readonly WeaponHandler _weapons;
        private readonly Health _health;
        private readonly PlayerSoundSettings _settings;

        public PlayerSoundEffects(
            SoundSource source,
            CharacterLocomotion locomotion,
            PlayerInteractor interactor,
            IInventory inventory,
            IArsenal arsenal,
            WeaponHandler weapons,
            Health health,
            PlayerSoundSettings settings)
        {
            _source = source;
            _locomotion = locomotion;
            _interactor = interactor;
            _inventory = inventory;
            _arsenal = arsenal;
            _weapons = weapons;
            _health = health;
            _settings = settings;
        }

        public void Start()
        {
            _locomotion.LandedEvent += OnLanded;
            _interactor.UseFailedEvent += OnUseFailed;
            _interactor.UseDeniedEvent += OnUseDenied;
            _inventory.ItemAddedEvent += OnItemAdded;
            _arsenal.PickedUpEvent += _source.Play;
            _weapons.FiredEvent += OnFired;
            _health.DamagedEvent += OnDamaged;
        }

        public void Dispose()
        {
            _locomotion.LandedEvent -= OnLanded;
            _interactor.UseFailedEvent -= OnUseFailed;
            _interactor.UseDeniedEvent -= OnUseDenied;
            _inventory.ItemAddedEvent -= OnItemAdded;
            _arsenal.PickedUpEvent -= _source.Play;
            _weapons.FiredEvent -= OnFired;
            _health.DamagedEvent -= OnDamaged;
        }

        private void OnLanded(float impactSpeed)
        {
            if (impactSpeed >= _settings.MinLandingSpeed)
                _source.Play(_settings.Land);
        }

        private void OnUseFailed()
        {
            _source.Play(_settings.UseFailed);
        }

        private void OnUseDenied()
        {
            _source.Play(_settings.UseDenied);
        }

        private void OnItemAdded(ItemDefinition item)
        {
            _source.Play(item.PickupSound);
        }

        private void OnFired(WeaponDefinition weapon, bool hit)
        {
            if (hit || !weapon.FireSoundOnlyOnHit)
                _source.Play(weapon.FireSound);
        }

        private void OnDamaged(DamageInfo _)
        {
            _source.Play(_settings.Pain);
        }
    }
}
