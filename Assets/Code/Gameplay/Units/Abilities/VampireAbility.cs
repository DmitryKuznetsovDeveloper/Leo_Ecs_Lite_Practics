using Code.Gameplay.Units.Common;
using UnityEngine;

namespace Code.Gameplay.Units.Abilities
{
    public sealed class VampireAbility : IHeroAbilityOnTurnEnd
    {
        public void OnTurnEnd(UnitFacade self)
        {
            if (Random.value < 0.5f)
            {
                self.Health.Heal(self.Config.Attack);
            }
        }
    }
}