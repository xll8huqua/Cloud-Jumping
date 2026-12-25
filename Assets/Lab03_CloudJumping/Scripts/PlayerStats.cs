using UnityEngine;
using System;

namespace Lab03
{
    public class PlayerStats : MonoBehaviour, IDamageable
    {
        [Header("Health")]
        [SerializeField] private int _maxHealth = 5;

        [Header("Energy")]
        [SerializeField] private int _maxEnergy = 100;

        private int _currentHealth;
        private int _currentEnergy;
        private int _coins;
        private int _score;

        public int CurrentHealth => _currentHealth;
        public int MaxHealth => _maxHealth;
        public int CurrentEnergy => _currentEnergy;
        public int MaxEnergy => _maxEnergy;
        public int Coins => _coins;
        public int Score => _score;

        public Action onStatsChanged;

        private void Awake()
        {
            _currentHealth = _maxHealth;
            _currentEnergy = _maxEnergy;
            onStatsChanged?.Invoke();
        }

        public void TakeDamage(int damage)
        {
            _currentHealth = Mathf.Max(
                0,
                _currentHealth - damage
            );

            onStatsChanged?.Invoke();

            if (_currentHealth <= 0)
            {
                Debug.Log("Player Game Over!");
            }
        }

        public void AddHealth(int amount)
        {
            _currentHealth = Mathf.Min(
                _maxHealth,
                _currentHealth + amount
            );

            onStatsChanged?.Invoke();
        }

        public void AddEnergy(int amount)
        {
            _currentEnergy = Mathf.Min(
                _maxEnergy,
                _currentEnergy + amount
            );

            onStatsChanged?.Invoke();
        }

        public bool UseEnergy(int amount)
        {
            if (_currentEnergy < amount)
            {
                return false;
            }

            _currentEnergy -= amount;
            onStatsChanged?.Invoke();

            return true;
        }

        public void AddCoins(int amount)
        {
            _coins += amount;
            _score += amount;

            onStatsChanged?.Invoke();
        }

        public void AddDistanceScore(int amount)
        {
            _score += amount;
            onStatsChanged?.Invoke();
        }
    }
}
