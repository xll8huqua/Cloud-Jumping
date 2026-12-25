
using UnityEngine;

namespace Lab03
{
    public class PlayerAttack : MonoBehaviour
    {
        [Header("Attack Settings")]
        [SerializeField] private int _damage = 1;
        [SerializeField] private float _attackRange = 1.5f;
        [SerializeField] private float _attackRadius = 0.8f;
        [SerializeField] private float _attackCooldown = 0.5f;

        [Header("References")]
        [SerializeField] private Transform _attackPoint;
        [SerializeField] private LayerMask _monsterMask;

        private float _nextAttackTime;
        private float _facingDirection = 1f;

        private void Update()
        {
            float input = Input.GetAxisRaw("Horizontal");

            if (input > 0.01f)
                _facingDirection = 1f;
            else if (input < -0.01f)
                _facingDirection = -1f;

            if (Input.GetKeyDown(KeyCode.J))
            {
                Attack();
            }
        }

        private Vector3 GetAttackPosition()
        {
            if (_attackPoint != null)
            {
                Vector3 localPosition = _attackPoint.localPosition;

                localPosition.x =
                    Mathf.Abs(localPosition.x) * _facingDirection;

                return transform.TransformPoint(localPosition);
            }

            return transform.position +
                Vector3.right * _facingDirection * _attackRange;
        }

        private void Attack()
        {
            if (Time.time < _nextAttackTime)
                return;

            _nextAttackTime = Time.time + _attackCooldown;

            Vector3 attackPosition = GetAttackPosition();

            Collider[] hits = Physics.OverlapSphere(
                attackPosition,
                _attackRadius,
                _monsterMask
            );

            Debug.Log("Attack! Số collider tìm thấy: " + hits.Length);

            foreach (Collider hit in hits)
            {
                IDamageable damageable =
                    hit.GetComponentInParent<IDamageable>();

                if (damageable != null)
                {
                    damageable.TakeDamage(_damage);
                    Debug.Log("Đã đánh trúng: " + hit.name);
                }
                else
                {
                    Debug.LogWarning(
                        "Collider không tìm thấy IDamageable: " + hit.name
                    );
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 attackPosition = Application.isPlaying
                ? GetAttackPosition()
                : (_attackPoint != null
                    ? _attackPoint.position
                    : transform.position + Vector3.right * _attackRange);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPosition, _attackRadius);
        }
    }
}
