using Code.Gameplay.Battle;
using Code.Gameplay.Configs.HeroAbilities;
using Code.Gameplay.Units.Abilities;
using Code.Gameplay.Units.Controllers;
using Code.Gameplay.Units.Presentation;
using Zenject;

namespace Code.Infrastructure.Installers
{
    public sealed class BattleSceneInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<SelectionController>().AsSingle();
            Container.BindInterfacesAndSelfTo<SelectionVisualController>().AsSingle();
            Container.BindInterfacesAndSelfTo<AttackController>().AsSingle();
            Container.BindInterfacesTo<HitReactionController>().AsSingle();
            Container.BindInterfacesAndSelfTo<TurnManager>().AsSingle();

            BindAbilitys();
        }

        private void BindAbilitys()
        {
            Container.Bind<DevourerAbility>().AsTransient();
            Container.Bind<MeditatorAbility>().AsTransient();
            Container.Bind<VampireAbility>().AsTransient();
            Container.Bind<IceMageAbility>().AsTransient();
            Container.Bind<ElectroAbility>().AsTransient();
            Container.Bind<PaladinAbility>().AsTransient();
            Container.Bind<HunterAbility>().AsTransient();
            Container.Bind<OrcAbility>().AsTransient();
            Container.Bind<IAbilityFactory>().To<AbilityFactory>().AsSingle();
        }
    }
}