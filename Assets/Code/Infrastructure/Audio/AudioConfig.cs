using UnityEngine;

namespace Code.Infrastructure.Audio
{
    [CreateAssetMenu(menuName = "Configs/AudioConfig")]
    public sealed class AudioConfig : ScriptableObject
    {
        [Header("Volumes")]
        [Range(0f, 1f)] public float MusicVolume = 0.3f;
        [Range(0f, 1f)] public float SoundVolume = 1f;

        [Header("Clips")]
        public AudioClip BackgroundMusic;
    }
}