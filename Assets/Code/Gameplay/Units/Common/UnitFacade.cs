using System.Collections.Generic;
using Code.Gameplay.Configs.HeroAbilities;
using Code.Gameplay.Configs.HeroConfigs;
using Code.Gameplay.Units.Abilities;
using Code.Infrastructure.Audio;
using Code.Infrastructure.Services;
using UnityEngine;
using Zenject;

namespace Code.Gameplay.Units.Common
{
    public sealed class UnitFacade : MonoBehaviour
    {
        public UnitFacade RedirectedTarget { get; set; }
        public bool CanRetaliate { get; set; } = true;
        public bool IsFrozen { get; set; } = false;
        public int UnitUid { get; private set; }
        public bool IsEnemy => _config.IsEnemy;
        public HeroAudioPlayer HeroAudioPlayer => _audio;
        public UnitHealth Health => _health;
        public UnitView View => _view;
        public HeroConfig Config => _config;

        [SerializeField] private HeroConfig _config;

        private UnitRegistry _registry;
        private UnitHealth _health;
        private UnitView _view;
        private HeroAudioPlayer _audio;
        private readonly List<IHeroAbility> _abilities = new();

        [Inject]
        private void Construct(UnitRegistry registry, AudioManager audioManager, SignalBus signalBus, IAbilityFactory abilityFactory)
        {
            _registry = registry;
            _health = GetComponent<UnitHealth>();
            _view = GetComponent<UnitView>();

            UnitUid = _registry.Register(this);

            _health.Init(_config.Health);
            _view.SetIcon(_config.Icon);
            _view.SetStats(_config.Health, _config.Attack);
            _view.SetSelectedInstant(false);

            _audio = new HeroAudioPlayer(audioManager, _config.AudioSet);
            _health.OnHealthChanged += OnHealthChanged;

            if (_config.AbilityConfigs == null)
            {
                return;
            }
            
            foreach (var cfg in _config.AbilityConfigs)
            {
                var ability = cfg.CreateAbility(abilityFactory);
                if (ability != null)
                    _abilities.Add(ability);
            }
        }

        private void OnHealthChanged(int current)
        {
            _view.SetStats(current, _config.Attack);

            switch (current)
            {
                case > 0 when current <= _config.Health * 0.2f:
                    _audio.PlayLowHealth();
                    break;
                case <= 0:
                    _audio.PlayDeath();
                    break;
            }
        }

        public void TriggerEndTurnAbilities()
        {
            foreach (var ability in _abilities)
            {
                if (ability is IHeroAbilityOnTurnEnd onTurnEnd)
                    onTurnEnd.OnTurnEnd(this);
            }
        }

        public void TriggerAttackAbilities(UnitFacade target)
        {
            foreach (var ability in _abilities)
            {
                if (ability is IHeroAbilityOnAttack onAttack)
                    onAttack.OnAttack(this, target);
            }
        }

        public void TriggerReceiveDamageAbilities(UnitFacade attacker, int damage)
        {
            foreach (var ability in _abilities)
            {
                if (ability is IHeroAbilityOnReceiveDamage onDamage)
                    onDamage.OnReceiveDamage(this, attacker, damage);
            }
        }
        
        public void PlayAbilitySound()
        {
            _audio.PlayAbility();
        }

        public void PlayStartTurnSound()
        {
            _audio.PlayStartTurn();
        }

        private void OnDestroy()
        {
            _registry.Unregister(UnitUid);
            _health.OnHealthChanged -= OnHealthChanged;
        }
    }
}
