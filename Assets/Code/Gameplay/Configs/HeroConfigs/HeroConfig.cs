using System.Collections.Generic;
using Code.Gameplay.Configs.AudioSets;
using Code.Gameplay.Configs.HeroAbilities;
using UnityEngine;

namespace Code.Gameplay.Configs.HeroConfigs
{
    [CreateAssetMenu(menuName = "Configs/Hero Config")]
    public sealed class HeroConfig : ScriptableObject
    {
        [Header("Base Stats")]
        [SerializeField] private string _heroName;
        [SerializeField] private Sprite _icon;
        [SerializeField] private int _health = 20;
        [SerializeField] private int _attack = 5;

        [Header("Behavior")]
        [SerializeField] private List<HeroAbilityConfig> _abilityConfigs;
        [SerializeField] private HeroAudioSet _audioSet;

        [Header("Team Settings")]
        [SerializeField] private bool _isEnemy;

        public string HeroName => _heroName;
        public Sprite Icon => _icon;
        public int Health => _health;
        public int Attack => _attack;
        public bool IsEnemy => _isEnemy;
        public IReadOnlyList<HeroAbilityConfig> AbilityConfigs => _abilityConfigs;
        public HeroAudioSet AudioSet => _audioSet;
    }
}