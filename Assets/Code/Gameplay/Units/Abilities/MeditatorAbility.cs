using Code.Gameplay.Units.Common;
using Code.Infrastructure.Services;
using Code.Infrastructure.Signals;
using System.Linq;
using UnityEngine;
using Zenject;

namespace Code.Gameplay.Units.Abilities
{
    public sealed class MeditatorAbility : IHeroAbilityOnTurnEnd
    {
        private readonly UnitRegistry _registry;
        private readonly SignalBus _signals;

        public MeditatorAbility(UnitRegistry registry, SignalBus signals)
        {
            _registry = registry;
            _signals = signals;
        }

        public void OnTurnEnd(UnitFacade self)
        {
            if (self.IsEnemy)
            {
                return;
            }

            var allies = _registry.All
                .Where(u => u.IsEnemy == self.IsEnemy && u.Health.Current > 0)
                .ToList();

            if (allies.Count == 0)
            {
                return;
            }

            var randomAlly = allies[Random.Range(0, allies.Count)];
            randomAlly.Health.Heal(1);
            _signals.Fire(new UnitHitSignal(randomAlly.UnitUid));
        }
    }
}