using Code.Gameplay.Units.Common;
using Code.Infrastructure.Services;
using Code.Infrastructure.Signals;
using Zenject;

namespace Code.Gameplay.Units.Abilities
{
    public sealed class ElectroAbility : IHeroAbilityOnReceiveDamage
    {
        private readonly UnitRegistry _registry;
        private readonly SignalBus _signals;

        public ElectroAbility(UnitRegistry registry, SignalBus signals)
        {
            _registry = registry;
            _signals = signals;
        }

        public void OnReceiveDamage(UnitFacade self, UnitFacade attacker, int damage)
        {
            foreach (var u in _registry.All)
            {
                if (u.Health.Current <= 0) continue;
                u.Health.TakeDamage(1);
                _signals.Fire(new UnitHitSignal(u.UnitUid));
            }
        }
    }
}