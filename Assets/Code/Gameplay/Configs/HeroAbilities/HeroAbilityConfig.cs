using Code.Gameplay.Units.Abilities;

namespace Code.Gameplay.Configs.HeroAbilities
{
    [System.Serializable]
    public class HeroAbilityConfig
    {
        public AbilityType Type;

        public IHeroAbility CreateAbility(IAbilityFactory factory)
        {
            return factory.Create(Type);
        }
    }
}