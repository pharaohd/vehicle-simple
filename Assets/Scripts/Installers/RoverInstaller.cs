using UnityEngine;
using Vehicle.Config;
using Vehicle.Input;
using Vehicle.Rover;
using Vehicle.Spawn;
using Vehicle.UI;
using Zenject;

namespace Vehicle.Installers
{
    public sealed class RoverInstaller : MonoInstaller
    {
        [SerializeField] private GameObject bodyPrefab;
        [SerializeField] private GameObject wheelPrefab;

        public override void InstallBindings()
        {
            Time.fixedDeltaTime = 0.005f;

            Container.Bind<RoverConfig>().AsSingle();

            Container.Bind<KeyboardRoverInput>().AsSingle();
            Container.Bind<GamepadRoverInput>().AsSingle();
            Container.Bind<JoystickRoverInput>()
                .FromInstance(new JoystickRoverInput(invertForward: true))
                .AsSingle();
            Container.Bind<IRoverInput>().FromMethod(ctx =>
                new CompositeRoverInput(new IRoverInput[]
                {
                    ctx.Container.Resolve<GamepadRoverInput>(),
                    ctx.Container.Resolve<JoystickRoverInput>(),
                    ctx.Container.Resolve<KeyboardRoverInput>()
                })
            ).AsSingle();

            Container.Bind<SpawnPoint>()
                .FromComponentInHierarchy().AsSingle();

            Container.Bind<RoverPrefabs>()
                .FromInstance(new RoverPrefabs(bodyPrefab, wheelPrefab))
                .AsSingle();

            Container.Bind<IRoverFactory>().To<RoverFactory>().AsSingle();

            Container.Bind<AppFlowController>()
                .FromComponentInHierarchy().AsSingle();
        }
    }
}
