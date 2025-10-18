using System;
using Cysharp.Threading.Tasks;
using Code.Infrastructure.Services;
using Code.Infrastructure.Signals;
using UnityEngine;
using Zenject;

namespace Code.Gameplay.Battle
{
    public sealed class TurnManager : IInitializable, IDisposable
    {
        private readonly SignalBus _signals;
        private readonly UnitRegistry _registry;

        private bool _isPlayerTurn;
        public bool IsPlayerTurn => _isPlayerTurn;

        [Inject]
        public TurnManager(SignalBus signals, UnitRegistry registry)
        {
            _signals = signals;
            _registry = registry;
        }

        public void Initialize()
        {
            _signals.Subscribe<AttackCompletedSignal>(OnAttackCompleted);
            _isPlayerTurn = true;

            Debug.Log("Player turn started");
            PlayStartTurnSoundForCurrentTeam();
            //_signals.Fire(new TurnStartedSignal(true));
        }

        public void Dispose()
        {
            _signals.Unsubscribe<AttackCompletedSignal>(OnAttackCompleted);
        }

        private async void OnAttackCompleted(AttackCompletedSignal signal)
        {
            await UniTask.Delay(400);

            if (_registry.TryGet(signal.AttackerUid, out var attacker))
            {
                if (attacker.IsFrozen)
                {
                    attacker.IsFrozen = false;
                    Debug.Log($"{attacker.name} пропускает ход из-за заморозки!");
                    SwitchTurn();
                    return;
                }
                
                attacker.PlayAbilitySound();
                attacker.TriggerEndTurnAbilities();
            }

            await UniTask.Delay(400);
            SwitchTurn();
        }

        private void SwitchTurn()
        {
            _isPlayerTurn = !_isPlayerTurn;
            PlayStartTurnSoundForCurrentTeam();
            //_signals.Fire(new TurnStartedSignal(_isPlayerTurn));
            Debug.Log($"Turn switched. Now: {(_isPlayerTurn ? "Player" : "Enemy")} turn started.");
        }
        
        private void PlayStartTurnSoundForCurrentTeam()
        {
            foreach (var unit in _registry.All)
            {
                if (unit.IsEnemy != _isPlayerTurn)
                {
                    unit.PlayStartTurnSound();
                }
            }
        }
    }
}
