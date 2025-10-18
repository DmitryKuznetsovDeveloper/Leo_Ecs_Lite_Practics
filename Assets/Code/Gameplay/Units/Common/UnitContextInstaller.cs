using Code.Gameplay.Units.Presentation;
using Zenject;

namespace Code.Gameplay.Units.Common
{
    public sealed class UnitContextInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<UnitFacade>().FromComponentOnRoot().AsSingle();
            Container.Bind<UnitHealth>().FromComponentOnRoot().AsSingle();
            Container.Bind<UnitView>().FromComponentOnRoot().AsSingle();
            Container.Bind<UnitSelectButton>().FromComponentOnRoot().AsSingle();
            Container.BindInterfacesAndSelfTo<UnitPresenter>().AsSingle();
        }
    }
}