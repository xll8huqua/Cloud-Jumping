
using UnityEngine;

namespace Lab03
{
    public class DistanceScoreTracker : MonoBehaviour
    {
        [Header("Score Settings")]
        [SerializeField] private float _heightPerScore = 1f;
        [SerializeField] private int _scorePerHeight = 10;

        private PlayerStats _playerStats;
        private float _startHeight;
        private float _nextScoreHeight;

        private void Awake()
        {
            _playerStats = GetComponent<PlayerStats>();

            _startHeight = transform.position.y;
            _nextScoreHeight = _startHeight + _heightPerScore;
        }

        private void Update()
        {
            if (_playerStats == null) return;

            while (transform.position.y >= _nextScoreHeight)
            {
                _playerStats.AddDistanceScore(_scorePerHeight);

                _nextScoreHeight += _heightPerScore;
            }
        }
    }
}
