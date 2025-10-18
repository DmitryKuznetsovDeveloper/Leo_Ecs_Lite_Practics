using System;
using System.Threading;
using Code.Infrastructure.Services;
using Code.Infrastructure.Signals;
using Cysharp.Threading.Tasks;
using Zenject;

namespace Code.Gameplay.Units.Controllers
{
    public sealed class HitReactionController : IInitializable, IDisposable
    {
        private readonly UnitRegistry _registry;
        private readonly SignalBus _signals;
        private readonly CancellationTokenSource _cts = new();

        public HitReactionController(UnitRegistry registry, SignalBus signals)
        {
            _registry = registry;
            _signals = signals;
        }

        public void Initialize()
        {
            _signals.Subscribe<UnitHitSignal>(OnUnitHit);
        }

        public void Dispose()
        {
            _signals.Unsubscribe<UnitHitSignal>(OnUnitHit);
            _cts.Cancel();
            _cts.Dispose();
        }

        private void OnUnitHit(UnitHitSignal signal)
        {
            if (!_registry.TryGet(signal.TargetUid, out var target))
                return;

            target.HeroAudioPlayer.PlayLowHealth();

            target.View.PlayHitReactionAsync(_cts.Token).Forget();
        }

    }
}