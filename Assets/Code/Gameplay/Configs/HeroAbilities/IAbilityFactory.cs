using Code.Gameplay.Units.Abilities;

namespace Code.Gameplay.Configs.HeroAbilities
{
    public interface IAbilityFactory
    {
        IHeroAbility Create(AbilityType type);
    }
}