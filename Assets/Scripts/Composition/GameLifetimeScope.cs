using ALaDoom.HUD;
using ALaDoom.Input;
using ALaDoom.Items;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace ALaDoom.Composition
{
public class GameLifetimeScope : LifetimeScope
    {
        [SerializeField] private Player.Player _player;
        [SerializeField] private WeaponBobUI _weaponBob;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<Inventory>(Lifetime.Singleton).As<IInventory>();
            builder.RegisterEntryPoint<PlayerInputManager>();
            builder.RegisterEntryPoint<CursorVisibilityController>().WithParameter(true);
            builder.RegisterComponent(_player);
            builder.RegisterComponent(_weaponBob);
        }
    }
} 