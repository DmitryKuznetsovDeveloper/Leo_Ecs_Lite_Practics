using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Code.Infrastructure.Audio
{
    public sealed class AudioManager
    {
        private readonly AudioSource _musicSource;
        private readonly AudioSource _soundSourcePrototype;
        private readonly AudioConfig _config;
        
        private readonly List<AudioSource> _sfxPool = new();
        private int _nextSfxIndex = 0;
        
        private const int SfxPoolSize = 10;
        private const float SameClipCooldown = 0.05f; 
        private readonly Dictionary<AudioClip, float> _lastPlayedTime = new();

        [Inject]
        public AudioManager(
            [Inject(Id = "MusicSource")] AudioSource musicSource,
            [Inject(Id = "SoundSource")] AudioSource soundSource,
            AudioConfig config,
            DiContainer container)
        {
            _musicSource = musicSource;
            _soundSourcePrototype = soundSource;
            _config = config;

            InitVolumes();
            
            _sfxPool.Add(_soundSourcePrototype);
            for (int i = 1; i < SfxPoolSize; i++)
            {
                var go = new GameObject($"SFX_AudioSource_{i}");
                go.transform.SetParent(_soundSourcePrototype.transform.parent, false);
                var src = go.AddComponent<AudioSource>();
                CopyAudioSourceSettings(_soundSourcePrototype, src);
                _sfxPool.Add(src);
            }
        }

        private void InitVolumes()
        {
            _musicSource.volume = _config.MusicVolume;
            _soundSourcePrototype.volume = _config.SoundVolume;
        }

        private static void CopyAudioSourceSettings(AudioSource from, AudioSource to)
        {
            to.playOnAwake = false;
            to.spatialBlend = from.spatialBlend;
            to.outputAudioMixerGroup = from.outputAudioMixerGroup;
            to.priority = from.priority;
            to.rolloffMode = from.rolloffMode;
            to.minDistance = from.minDistance;
            to.maxDistance = from.maxDistance;
            to.dopplerLevel = from.dopplerLevel;
            to.reverbZoneMix = from.reverbZoneMix;
            to.spread = from.spread;
            to.loop = false;
            to.volume = from.volume;
            to.pitch = 1f;
        }

        private AudioSource GetNextSfxSource()
        {
            var src = _sfxPool[_nextSfxIndex];
            _nextSfxIndex = (_nextSfxIndex + 1) % _sfxPool.Count;
            return src;
        }

        public void PlaySound(AudioClip clip)
        {
            if (clip == null)
            {
                return;
            }
            
            var now = Time.unscaledTime;
            if (_lastPlayedTime.TryGetValue(clip, out float t) && (now - t) < SameClipCooldown)
                return;

            _lastPlayedTime[clip] = now;

            var src = GetNextSfxSource();
            
            src.pitch = 1f + Random.Range(-0.03f, 0.03f);
            src.PlayOneShot(clip);
        }

        public void PlayMusic(AudioClip clip, bool loop = true)
        {
            if (clip == null) return;

            _musicSource.clip = clip;
            _musicSource.loop = loop;
            _musicSource.Play();
        }

        public void StopMusic() => _musicSource.Stop();

        public void SetMusicVolume(float volume)
        {
            _musicSource.volume = Mathf.Clamp01(volume);
        }

        public void SetSoundVolume(float volume)
        {
            foreach (var s in _sfxPool)
                s.volume = Mathf.Clamp01(volume);
        }
    }
}
