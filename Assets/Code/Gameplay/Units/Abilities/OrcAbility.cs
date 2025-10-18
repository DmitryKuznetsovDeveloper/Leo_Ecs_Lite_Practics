using System.Linq;
using Code.Gameplay.Units.Common;
using Code.Infrastructure.Services;
using UnityEngine;
using Zenject;

namespace Code.Gameplay.Units.Abilities
{
    public sealed class OrcAbility : IHeroAbilityOnAttack
    {
        private readonly UnitRegistry _registry;

        [Inject]
        public OrcAbility(UnitRegistry registry)
        {
            _registry = registry;
        }

        public void OnAttack(UnitFacade self, UnitFacade target)
        {
            if (Random.value >= 0.5f)
            {
                return;
            }

            var enemies = _registry.All
                .Where(u => u.IsEnemy != self.IsEnemy && u != target && u.Health.Current > 0)
                .ToList();

            if (enemies.Count == 0)
                return;
            
            var newTarget = enemies[Random.Range(0, enemies.Count)];
            Debug.Log($"Орк {self.name} в ярости! Меняет цель: {target.name} → {newTarget.name}");
            self.RedirectedTarget = newTarget;
        }
    }
}