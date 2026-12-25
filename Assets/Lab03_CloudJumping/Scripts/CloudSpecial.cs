using UnityEngine;

namespace Lab03
{
    public class CloudSpecial : MonoBehaviour
    {
        [Header("Reward")]
        [SerializeField] private GameObject _rewardPrefab;
        [SerializeField] private Transform _rewardPoint;

        private bool _hasSpawnedReward;

        private void OnCollisionEnter(Collision collision)
        {
            if (_hasSpawnedReward)
            {
                return;
            }

            if (collision.gameObject.GetComponent<PlayerMover>() == null)
            {
                return;
            }

            _hasSpawnedReward = true;

            if (_rewardPrefab != null && _rewardPoint != null)
            {
                Instantiate(
                    _rewardPrefab,
                    _rewardPoint.position,
                    Quaternion.identity
                );
            }
        }
    }
}
