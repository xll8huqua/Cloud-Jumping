using UnityEngine;

namespace Lab03
{
    [RequireComponent(typeof(Rigidbody))]
    public class CloudNormal : MonoBehaviour
    {
        [Header("Cloud Settings")]
        [SerializeField] private float _fallDelay = 1.5f;
        [SerializeField] private float _fallGravity = 1f;

        private Rigidbody _rb;
        private bool _isTriggered;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.useGravity = false;
            _rb.isKinematic = true;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (_isTriggered)
            {
                return;
            }

            if (collision.gameObject.GetComponent<PlayerMover>() == null)
            {
                return;
            }

            _isTriggered = true;
            Invoke(nameof(StartFalling), _fallDelay);
        }

        private void StartFalling()
        {
            _rb.isKinematic = false;
            _rb.useGravity = true;
            _rb.mass = _fallGravity;
        }
    }
}
