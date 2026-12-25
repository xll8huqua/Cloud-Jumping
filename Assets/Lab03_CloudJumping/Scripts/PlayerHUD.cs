
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Lab03
{
    public class PlayerHUD : MonoBehaviour
    {
        [Header("Player Reference")]
        [SerializeField] private PlayerStats _playerStats;

        [Header("Health UI")]
        [SerializeField] private Slider _healthSlider;
        [SerializeField] private TMP_Text _healthText;

        [Header("Energy UI")]
        [SerializeField] private Slider _energySlider;
        [SerializeField] private TMP_Text _energyText;

        [Header("Score UI")]
        [SerializeField] private TMP_Text _scoreText;
        [SerializeField] private TMP_Text _coinText;

        private void OnEnable()
        {
            if (_playerStats != null)
                _playerStats.onStatsChanged += UpdateHUD;
        }

        private void Start()
        {
            UpdateHUD();
        }

        private void OnDisable()
        {
            if (_playerStats != null)
                _playerStats.onStatsChanged -= UpdateHUD;
        }

        private void UpdateHUD()
        {
            if (_playerStats == null) return;

            if (_healthSlider != null)
            {
                _healthSlider.maxValue = _playerStats.MaxHealth;
                _healthSlider.value = _playerStats.CurrentHealth;
            }

            if (_healthText != null)
            {
                _healthText.text =
                    "HEALTH: " +
                    _playerStats.CurrentHealth + "/" +
                    _playerStats.MaxHealth;
            }

            if (_energySlider != null)
            {
                _energySlider.maxValue = _playerStats.MaxEnergy;
                _energySlider.value = _playerStats.CurrentEnergy;
            }

            if (_energyText != null)
            {
                _energyText.text =
                    "ENERGY: " +
                    _playerStats.CurrentEnergy + "/" +
                    _playerStats.MaxEnergy;
            }

            if (_scoreText != null)
                _scoreText.text = "SCORE: " + _playerStats.Score;

            if (_coinText != null)
                _coinText.text = "COINS: " + _playerStats.Coins;
        }
    }
}
