using System;
using Code.Gameplay.Battle;
using Code.Infrastructure.Services;
using Code.Infrastructure.Signals;
using Zenject;

namespace Code.Gameplay.Units.Controllers
{
    public sealed class SelectionController : IInitializable, IDisposable
    {
        private readonly IInputService _input;
        private readonly UnitRegistry _registry;
        private readonly SignalBus _signals;
        private readonly TurnManager _turns;

        private int? _currentSelected;

        public SelectionController(IInputService input, UnitRegistry registry, SignalBus signals, TurnManager turns)
        {
            _input = input;
            _registry = registry;
            _signals = signals;
            _turns = turns;
        }

        public void Initialize()
        {
            _input.OnUnitClicked += OnUnitClicked;
        }

        public void Dispose()
        {
            _input.OnUnitClicked -= OnUnitClicked;
        }

        private void OnUnitClicked(int uid)
        {
            if (!_registry.TryGet(uid, out var clicked))
                return;

            bool isCurrentTeamUnit = clicked.IsEnemy != _turns.IsPlayerTurn;

            if (isCurrentTeamUnit)
            {
                if (_currentSelected is int prev)
                    _signals.Fire(new UnitDeselectedSignal(prev));

                _currentSelected = uid;
                _signals.Fire(new UnitSelectedSignal(uid));
                
                clicked.HeroAudioPlayer.PlayStartTurn();
            }
            else if (_currentSelected is int attackerUid)
            {
                _signals.Fire(new AttackRequestedSignal(attackerUid, uid));
                _signals.Fire(new UnitDeselectedSignal(attackerUid));
                _currentSelected = null;
            }
        }
    }
}