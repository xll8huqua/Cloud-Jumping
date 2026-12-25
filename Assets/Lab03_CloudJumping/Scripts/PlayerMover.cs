using UnityEngine;

namespace Lab03
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMover : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 6f;
        [SerializeField] private float _acceleration = 25f;
        [SerializeField] private float _deceleration = 20f;
        [SerializeField] private float _slipperyDeceleration = 0.5f;
        [SerializeField] private float _jumpForce = 8f;

        [Header("Ground Check")]
        [SerializeField] private LayerMask _cloudMask;
        [SerializeField] private float _groundNormalThreshold = 0.5f;

        [Header("Visual")]
        [SerializeField] private Transform _visual;

        private Rigidbody _rb;
        private float _horizontalInput;
        private bool _isGrounded;
        private bool _isOnSlipperyCloud;

        public bool IsGrounded => _isGrounded;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();

            _rb.constraints =
                RigidbodyConstraints.FreezePositionZ |
                RigidbodyConstraints.FreezeRotation;

            _rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void Update()
        {
            _horizontalInput = Input.GetAxisRaw("Horizontal");

            if (Input.GetKeyDown(KeyCode.Space) && _isGrounded)
            {
                Jump();
            }

            UpdateFacing();
        }

        private void FixedUpdate()
        {
            Vector3 velocity = _rb.linearVelocity;

            float targetSpeed = _horizontalInput * _moveSpeed;

            float currentDeceleration = _isOnSlipperyCloud
                ? _slipperyDeceleration
                : _deceleration;

            float rate = Mathf.Abs(_horizontalInput) > 0.01f
                ? _acceleration
                : currentDeceleration;

            velocity.x = Mathf.MoveTowards(
                velocity.x,
                targetSpeed,
                rate * Time.fixedDeltaTime
            );

            _rb.linearVelocity = velocity;
        }

        private void Jump()
        {
            _isGrounded = false;
            _isOnSlipperyCloud = false;

            Vector3 velocity = _rb.linearVelocity;
            velocity.y = 0f;
            _rb.linearVelocity = velocity;

            _rb.AddForce(
                Vector3.up * _jumpForce,
                ForceMode.Impulse
            );
        }

        private void UpdateFacing()
        {
            if (_visual == null ||
                Mathf.Abs(_horizontalInput) < 0.01f)
            {
                return;
            }

            Vector3 scale = _visual.localScale;

            scale.x = Mathf.Abs(scale.x) *
                      Mathf.Sign(_horizontalInput);

            _visual.localScale = scale;
        }

        private void OnCollisionStay(Collision collision)
        {
            int cloudLayer = 1 << collision.gameObject.layer;

            if ((_cloudMask.value & cloudLayer) == 0)
            {
                return;
            }

            foreach (ContactPoint contact in collision.contacts)
            {
                if (contact.normal.y >= _groundNormalThreshold)
                {
                    _isGrounded = true;

                    PhysicsMaterial material =
                        collision.collider.sharedMaterial;

                    _isOnSlipperyCloud =
                        material != null &&
                        material.staticFriction <= 0.05f;

                    return;
                }
            }
        }

        private void OnCollisionExit(Collision collision)
        {
            int cloudLayer = 1 << collision.gameObject.layer;

            if ((_cloudMask.value & cloudLayer) != 0)
            {
                _isGrounded = false;
                _isOnSlipperyCloud = false;
            }
        }
    }
}
