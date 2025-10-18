using Code.Gameplay.Configs.AudioSets;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Code.Infrastructure.Audio
{
    public sealed class HeroAudioPlayer
    {
        private readonly AudioManager _audio;
        private readonly HeroAudioSet _set;
        
        private float _lastPlayTime;
        private const float SoundCooldown = 0.05f;

        public HeroAudioPlayer(AudioManager audio, HeroAudioSet set)
        {
            _audio = audio;
            _set = set;
        }

        public void PlayStartTurn() => PlayRandom(_set.StartTurn);
        public void PlayLowHealth() => PlayRandom(_set.LowHealth);
        public void PlayAbility() => PlayRandom(_set.Ability);
        public void PlayDeath() => PlayRandom(_set.Death);

        private void PlayRandom(AudioClip[] clips)
        {
            if (clips == null || clips.Length == 0)
                return;

            if (Time.unscaledTime - _lastPlayTime < SoundCooldown)
                return;

            _lastPlayTime = Time.unscaledTime;

            var clip = clips[Random.Range(0, clips.Length)];
            _audio.PlaySound(clip);
        }
    }
}