
using UnityEngine;

namespace Lab03
{
    [RequireComponent(typeof(Rigidbody))]
    public class FlyingMonster : MonoBehaviour, IDamageable
    {
        [Header("Monster Settings")]
        [SerializeField] private int _maxHealth = 1;
        [SerializeField] private float _moveSpeed = 2f;

        [Header("Movement Range")]
        [SerializeField] private float _minX = -5f;
        [SerializeField] private float _maxX = 5f;

        [Header("Attack Player")]
        [SerializeField] private int _contactDamage = 1;
        [SerializeField] private float _damageCooldown = 1f;

        private Rigidbody _rb;
        private int _currentHealth;
        private float _direction = 1f;
        private float _nextDamageTime;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _currentHealth = _maxHealth;

            _rb.useGravity = false;
            _rb.isKinematic = true;
        }

        private void FixedUpdate()
        {
            Vector3 position = _rb.position;

            position.x += _direction * _moveSpeed * Time.fixedDeltaTime;

            if (position.x >= _maxX)
            {
                position.x = _maxX;
                _direction = -1f;
            }
            else if (position.x <= _minX)
            {
                position.x = _minX;
                _direction = 1f;
            }

            _rb.MovePosition(position);
        }

        private void OnCollisionStay(Collision collision)
        {
            PlayerStats playerStats =
                collision.gameObject.GetComponentInParent<PlayerStats>();

            if (playerStats == null) return;

            if (Time.time < _nextDamageTime) return;

            playerStats.TakeDamage(_contactDamage);

            _nextDamageTime = Time.time + _damageCooldown;

            Debug.Log("Player bị quái vật tấn công!");
        }

        public void TakeDamage(int damage)
        {
            _currentHealth -= damage;

            if (_currentHealth <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
