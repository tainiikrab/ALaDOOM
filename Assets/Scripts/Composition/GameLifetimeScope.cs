namespace ALaDoom.Composition
{
    using UnityEngine;
    using VContainer;
    using VContainer.Unity;
    using ALaDoom.Input;
    using ALaDoom.Locomotion;

    public class GameLifetimeScope : LifetimeScope
    {
        [SerializeField] private CharacterController _playerController;
        [SerializeField] private Transform _cameraTransform;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<IInputManager>(resolver => resolver.Resolve<PlayerInputManager>(), Lifetime.Singleton);
            builder.RegisterEntryPoint<PlayerInputManager>();
            builder.RegisterEntryPoint<CursorVisibilityController>().WithParameter(true);

            builder.RegisterInstance(_playerController);
            builder.RegisterInstance(_cameraTransform);

            builder.Register<ILocomotionInput, PlayerLocomotionInput>(Lifetime.Singleton);
            builder.RegisterEntryPoint<CharacterLocomotion>().WithParameter(5f);
        }
    }
}