using System;
using System.Collections.Generic;
using Code.Gameplay.Units.Abilities;
using Zenject;

namespace Code.Gameplay.Configs.HeroAbilities
{
    public sealed class AbilityFactory : IAbilityFactory
    {
        private readonly DiContainer _container;
        private readonly Dictionary<AbilityType, Type> _map;

        public AbilityFactory(DiContainer container)
        {
            _container = container;

            _map = new Dictionary<AbilityType, Type>
            {
                { AbilityType.Devourer, typeof(DevourerAbility) },
                { AbilityType.Meditator, typeof(MeditatorAbility) },
                { AbilityType.Vampire, typeof(VampireAbility) },
                { AbilityType.IceMage, typeof(IceMageAbility) },
                { AbilityType.Electro, typeof(ElectroAbility) },
                { AbilityType.Paladin, typeof(PaladinAbility) },
                { AbilityType.Hunter, typeof(HunterAbility) },
                { AbilityType.Orc, typeof(OrcAbility) },
            };
        }

        public IHeroAbility Create(AbilityType type)
        {
            if (!_map.TryGetValue(type, out var abilityType))
            {
                throw new ArgumentOutOfRangeException(nameof(type), $"Unknown ability type: {type}");
            }
            
            return (IHeroAbility)_container.Instantiate(abilityType);
        }
    }
}