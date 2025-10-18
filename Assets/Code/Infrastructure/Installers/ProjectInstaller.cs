using Code.Infrastructure.Services;
using Code.Infrastructure.Signals;
using Zenject;

namespace Code.Infrastructure.Installers
{
    public sealed class ProjectInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            SignalBusInstaller.Install(Container);
            DeclareSignalsGame();
            
            Container.Bind<IInputService>().To<InputService>().AsSingle();
            Container.Bind<UnitRegistry>().AsSingle();
        }

        private void DeclareSignalsGame()
        {
            //Container.DeclareSignal<TurnStartedSignal>();
            Container.DeclareSignal<TurnChangedSignal>();
            Container.DeclareSignal<TurnEndedSignal>();
            Container.DeclareSignal<UnitSelectedSignal>();
            Container.DeclareSignal<UnitDeselectedSignal>();
            Container.DeclareSignal<AttackRequestedSignal>();
            Container.DeclareSignal<AttackCompletedSignal>();
            Container.DeclareSignal<UnitHitSignal>();
            Container.DeclareSignal<UnitDiedSignal>();
        }
    }
}