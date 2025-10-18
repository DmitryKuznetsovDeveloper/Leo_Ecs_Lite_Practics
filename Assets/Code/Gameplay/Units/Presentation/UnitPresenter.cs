using System;
using System.Threading;
using Code.Gameplay.Units.Common;
using Zenject;

namespace Code.Gameplay.Units.Presentation
{
    public sealed class UnitPresenter : IInitializable, IDisposable
    {
        private readonly UnitHealth _health;
        private readonly UnitView _view;
        private readonly CancellationTokenSource _cts = new();

        public UnitPresenter(UnitHealth health, UnitView view)
        {
            _health = health;
            _view = view;
        }

        public void Initialize()
        {
            _health.OnHealthChanged += OnHealthChanged;
            _view.SetSelectedInstant(false);
            _view.SetHealth(_health.Current);
        }

        public void Dispose()
        {
            _health.OnHealthChanged -= OnHealthChanged;
            _cts.Cancel();
            _cts.Dispose();
        }

        private void OnHealthChanged(int current)
        {
            _view.SetHealth(current);
        }
    }
}