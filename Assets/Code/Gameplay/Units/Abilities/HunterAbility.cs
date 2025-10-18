using Code.Gameplay.Units.Common;

namespace Code.Gameplay.Units.Abilities
{
    public sealed class HunterAbility : IHeroAbilityOnAttack
    {
        public void OnAttack(UnitFacade self, UnitFacade target)
        {
            target.CanRetaliate = false;
        }
    }
}