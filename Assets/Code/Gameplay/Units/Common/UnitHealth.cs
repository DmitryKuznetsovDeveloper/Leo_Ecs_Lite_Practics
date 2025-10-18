using UnityEngine;

namespace Code.Gameplay.Units.Common
{
    public sealed class UnitHealth : MonoBehaviour
    {
        public int Current => _currentHp;
        public int Max => _maxHp;

        public event System.Action<int> OnHealthChanged;

        private int _currentHp;
        private int _maxHp;

        public void Init(int maxHealth)
        {
            _maxHp = maxHealth;
            _currentHp = _maxHp;
            OnHealthChanged?.Invoke(_currentHp);
        }

        public void TakeDamage(int value)
        {
            _currentHp = Mathf.Max(0, _currentHp - value);
            OnHealthChanged?.Invoke(_currentHp);
            
            if (_currentHp <= 0)
            {
                Destroy(gameObject);
            }
        }

        public void Heal(int value)
        {
            if (value <= 0)
            {
                return;
            }

            _currentHp = Mathf.Min(_maxHp, _currentHp + value);
            OnHealthChanged?.Invoke(_currentHp);
        }
    }
}