using Code.Gameplay.Units.Common;

namespace Code.Gameplay.Units.Abilities
{
    public sealed class PaladinAbility : IHeroAbilityOnReceiveDamage
    {
        private bool _hasShield = true;

        public void OnReceiveDamage(UnitFacade self, UnitFacade attacker, int damage)
        {
            if (!_hasShield)
            {
                return;
            }

            _hasShield = false;
            self.Health.Heal(damage);
        }
    }
}