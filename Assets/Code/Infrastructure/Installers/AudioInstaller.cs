using Code.Infrastructure.Audio;
using UnityEngine;
using Zenject;

namespace Code.Infrastructure.Installers
{
    public sealed class AudioInstaller : MonoInstaller
    {
        [SerializeField] private AudioConfig _audioConfig;
        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioSource _soundSource;

        public override void InstallBindings()
        {
            // биндим ссылки на AudioSources
            Container.Bind<AudioSource>().WithId("MusicSource").FromInstance(_musicSource);
            Container.Bind<AudioSource>().WithId("SoundSource").FromInstance(_soundSource);

            // биндим конфиг и менеджер
            Container.BindInstance(_audioConfig).AsSingle();
            Container.BindInterfacesAndSelfTo<AudioManager>().AsSingle().NonLazy();
        }
    }
}