using UnityEngine;

namespace Code.Gameplay.Configs.AudioSets
{
    [CreateAssetMenu(menuName = "Configs/Audio/Hero Audio Set")]
    public sealed class HeroAudioSet : ScriptableObject
    {
        [Header("Hero Voice Clips")]
        public AudioClip[] StartTurn;
        public AudioClip[] LowHealth;
        public AudioClip[] Ability;
        public AudioClip[] Death;
    }
}