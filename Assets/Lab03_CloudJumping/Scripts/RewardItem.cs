using UnityEngine;

namespace Lab03
{
    public class RewardItem : MonoBehaviour, ICollectable
    {
        public enum RewardType
        {
            Coin,
            Energy,
            Heart
        }

        [Header("Reward Settings")]
        [SerializeField] private RewardType _rewardType;
        [SerializeField] private int _amount = 10;

        private bool _isCollected;

        public void Collect(PlayerStats playerStats)
        {
            if (_isCollected || playerStats == null)
            {
                return;
            }

            _isCollected = true;

            switch (_rewardType)
            {
                case RewardType.Coin:
                    playerStats.AddCoins(_amount);
                    break;

                case RewardType.Energy:
                    playerStats.AddEnergy(_amount);
                    break;

                case RewardType.Heart:
                    playerStats.AddHealth(_amount);
                    break;
            }

            Destroy(gameObject);
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerStats playerStats =
                other.GetComponentInParent<PlayerStats>();

            if (playerStats != null)
            {
                Collect(playerStats);
            }
        }
    }
}
