using Code.Gameplay.Units.Common;

namespace Code.Gameplay.Units.Abilities
{
    public interface IHeroAbility
    {
    }

    public interface IHeroAbilityOnTurnStart : IHeroAbility
    {
        void OnTurnStart(UnitFacade self);
    }

    public interface IHeroAbilityOnTurnEnd : IHeroAbility
    {
        void OnTurnEnd(UnitFacade self);
    }

    public interface IHeroAbilityOnAttack : IHeroAbility
    {
        void OnAttack(UnitFacade self, UnitFacade target);
    }

    public interface IHeroAbilityOnReceiveDamage : IHeroAbility
    {
        void OnReceiveDamage(UnitFacade self, UnitFacade attacker, int damage);
    }
}