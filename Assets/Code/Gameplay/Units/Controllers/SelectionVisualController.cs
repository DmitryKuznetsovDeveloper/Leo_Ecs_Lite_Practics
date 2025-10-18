using System;
using Code.Infrastructure.Services;
using Code.Infrastructure.Signals;
using Zenject;


namespace Code.Gameplay.Units.Controllers
{
    public sealed class SelectionVisualController : IInitializable, IDisposable
    {
        private readonly UnitRegistry _registry;
        private readonly SignalBus _signals;
        
        public SelectionVisualController(UnitRegistry registry, SignalBus signals)
        {
            _registry = registry;
            _signals = signals;
        }

        public void Initialize()
        {
            _signals.Subscribe<UnitSelectedSignal>(OnSelected);
            _signals.Subscribe<UnitDeselectedSignal>(OnDeselected);
        }
        
        public void Dispose()
        {
            _signals.Unsubscribe<UnitSelectedSignal>(OnSelected);
            _signals.Unsubscribe<UnitDeselectedSignal>(OnDeselected);
        }
        
        private void OnSelected(UnitSelectedSignal s)
        {
            if (_registry.TryGet(s.UnitUid, out var unit))
            {
                unit.View.SetSelected(true);
            }
        }
        
        private void OnDeselected(UnitDeselectedSignal s)
        {
            if (_registry.TryGet(s.UnitUid, out var unit))
            {
                unit.View.SetSelected(false);
            }
        }
    }
}