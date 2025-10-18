using Code.Gameplay.Units.Common;

namespace Code.Gameplay.Units.Abilities
{
    public sealed class IceMageAbility : IHeroAbilityOnAttack
    {
        public void OnAttack(UnitFacade self, UnitFacade target)
        {
            target.IsFrozen = true;
        }
    }
}