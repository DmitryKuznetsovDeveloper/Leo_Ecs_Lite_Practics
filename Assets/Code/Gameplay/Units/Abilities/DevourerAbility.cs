using System.Linq;
using Code.Gameplay.Units.Common;
using Code.Infrastructure.Services;
using Code.Infrastructure.Signals;
using UnityEngine;
using Zenject;

namespace Code.Gameplay.Units.Abilities
{
    public sealed class DevourerAbility : IHeroAbilityOnTurnEnd
    {
        private readonly UnitRegistry _registry;
        private readonly SignalBus _signals;

        public DevourerAbility(UnitRegistry registry, SignalBus signals)
        {
            _registry = registry;
            _signals = signals;
        }
        
        public void OnTurnEnd(UnitFacade self)
        {
            var enemies = _registry.All
                .Where(u => u.IsEnemy != self.IsEnemy)
                .ToList();

            if (enemies.Count == 0)
            {
                return;
            }
            
            var target = enemies[Random.Range(0, enemies.Count)];
            
            target.Health.TakeDamage(3);
            _signals.Fire(new UnitHitSignal(target.UnitUid));
        }
    }
}