using UnityEngine;

namespace Lab03
{
    public class RewardCollector : MonoBehaviour
    {
        [Header("Reward Values")]
        [SerializeField] private int _coinValue = 10;
        [SerializeField] private int _energyValue = 20;
        [SerializeField] private int _heartValue = 1;

        public int Coins { get; private set; }
        public int Energy { get; private set; }
        public int Hearts { get; private set; }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("CoinReward"))
            {
                Coins += _coinValue;
                Debug.Log("Coins: " + Coins);
                Destroy(other.gameObject);
            }
            else if (other.CompareTag("EnergyReward"))
            {
                Energy += _energyValue;
                Debug.Log("Energy: " + Energy);
                Destroy(other.gameObject);
            }
            else if (other.CompareTag("HeartReward"))
            {
                Hearts += _heartValue;
                Debug.Log("Hearts: " + Hearts);
                Destroy(other.gameObject);
            }
        }
    }
}
