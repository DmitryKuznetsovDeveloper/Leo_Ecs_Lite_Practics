using System;
using System.Threading;
using Code.Infrastructure.Services;
using Code.Infrastructure.Signals;
using UnityEngine;
using Zenject;

namespace Code.Gameplay.Units.Controllers
{
    public sealed class AttackController : IInitializable, IDisposable
    {
        private readonly UnitRegistry _registry;
        private readonly SignalBus _signals;
        private readonly CancellationTokenSource _cts = new();

        public AttackController(UnitRegistry registry, SignalBus signals)
        {
            _registry = registry;
            _signals = signals;
        }

        public void Initialize()
        {
            _signals.Subscribe<AttackRequestedSignal>(OnAttackRequested);
        }

        public void Dispose()
        {
            _signals.Unsubscribe<AttackRequestedSignal>(OnAttackRequested);
            _cts.Cancel();
            _cts.Dispose();
        }

        private async void OnAttackRequested(AttackRequestedSignal signal)
        {
            if (!_registry.TryGet(signal.AttackerUid, out var attacker))
            {
                return;
            }

            if (!_registry.TryGet(signal.TargetUid, out var target))
            {
                return;
            }
            
            attacker.TriggerAttackAbilities(target);

            if (attacker.RedirectedTarget != null)
            {
                target = attacker.RedirectedTarget;
                attacker.RedirectedTarget = null;
                Debug.Log($"Атака перенаправлена на {target.name}");
            }

            // --- Визуал атаки ---
            attacker.View.OnPunched += HandlePunched;
            await attacker.View.AnimateAttackAsync(target.View);
            attacker.View.OnPunched -= HandlePunched;

            _signals.Fire(new AttackCompletedSignal(signal.AttackerUid, signal.TargetUid));

            void HandlePunched()
            {
                int attackPower = attacker.Config.Attack;
                int retaliatePower = target.Config.Attack;
                
                target.Health.TakeDamage(attackPower);
                _signals.Fire(new UnitHitSignal(target.UnitUid));
                
                if (target.CanRetaliate && retaliatePower > 0 && target.Health.Current > 0)
                {
                    target.TriggerReceiveDamageAbilities(attacker, attackPower);
                    attacker.TriggerReceiveDamageAbilities(target, retaliatePower);

                    attacker.Health.TakeDamage(retaliatePower);
                    _signals.Fire(new UnitHitSignal(attacker.UnitUid));
                }

                target.CanRetaliate = true;
            }
        }
    }
}