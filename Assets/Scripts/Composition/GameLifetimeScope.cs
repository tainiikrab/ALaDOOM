using ALaDoom.Combat;
using ALaDoom.Effects;
using ALaDoom.HUD;
using ALaDoom.Input;
using ALaDoom.Weapons;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace ALaDoom.Composition
{
public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] private Player.Player _player;
    [SerializeField] private WeaponBobUI _weaponBob;
    [SerializeField] private WeaponViewmodelUI _weaponViewmodel;
    [SerializeField] private AmmoHudUI _ammoHud;
    [SerializeField] private FaceAnimatorUI _face;
    [SerializeField] private HealthHudUI _healthHud;
    [SerializeField] private GameOverUI _gameOver;
    [SerializeField] private VictoryUI _victory;
    [SerializeField] private HurtVignetteUI _hurtVignette;
    [SerializeField] private ImpactEffectSettings _impactEffects = new();

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterInstance(_player.Arsenal).As<IArsenal>();
        builder.Register<PooledImpactEffects>(Lifetime.Singleton).As<IImpactEffects>().WithParameter(_impactEffects);
        builder.RegisterEntryPoint<PlayerInputManager>().As<IInputManager>();
        // builder.RegisterEntryPoint<CursorVisibilityController>().WithParameter(true);
        builder.RegisterComponentInHierarchy<CursorVisibilityController>();
        builder.RegisterComponent(_player);
        builder.RegisterComponent(_weaponBob);
        builder.RegisterComponent(_weaponViewmodel).As<IWeaponViewmodel>();
        builder.RegisterComponent(_ammoHud);
        builder.RegisterComponent(_face);
        builder.RegisterComponent(_healthHud);
        builder.RegisterComponent(_gameOver);
        builder.RegisterComponent(_victory);
        builder.RegisterComponent(_hurtVignette);
    }
}
}