
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lab03
{
    public class GameOverManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerStats _playerStats;
        [SerializeField] private Transform _player;
        [SerializeField] private GameObject _gameOverPanel;
        [SerializeField] private Button _replayButton;

        [Header("Fall Detection")]
        [SerializeField] private float _fallDistance = 10f;

        private float _highestY;
        private bool _isGameOver;

        private void Start()
        {
            _highestY = _player.position.y;

            _gameOverPanel.SetActive(false);

            _replayButton.onClick.AddListener(RestartGame);
        }

        private void Update()
        {
            if (_isGameOver) return;

            if (_playerStats.CurrentHealth <= 0)
            {
                ShowGameOver();
                return;
            }

            if (_player.position.y > _highestY)
            {
                _highestY = _player.position.y;
            }

            if (_player.position.y < _highestY - _fallDistance)
            {
                ShowGameOver();
            }
        }

        private void ShowGameOver()
        {
            if (_isGameOver) return;

            _isGameOver = true;

            _gameOverPanel.SetActive(true);

            Time.timeScale = 0f;

            Debug.Log("GAME OVER!");
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }

        private void OnDestroy()
        {
            if (_replayButton != null)
            {
                _replayButton.onClick.RemoveListener(RestartGame);
            }
        }
    }
}
