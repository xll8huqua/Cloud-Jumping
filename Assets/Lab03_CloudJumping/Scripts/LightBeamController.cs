using UnityEngine;

namespace Lab03
{
    [RequireComponent(typeof(Rigidbody))]
    public class LightBeamController : MonoBehaviour
    {
        [Header("Beam Settings")]
        [SerializeField] private float _beamRange = 15f;
        [SerializeField] private float _cloudOffset = 0.15f;

        [Header("References")]
        [SerializeField] private LayerMask _cloudMask;
        [SerializeField] private LineRenderer _lineRenderer;

        private Rigidbody _rb;
        private Collider _playerCollider;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _playerCollider = GetComponent<Collider>();

            if (_lineRenderer != null)
            {
                _lineRenderer.enabled = false;
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                ActivateBeam();
            }
        }

        private void ActivateBeam()
        {
            Vector3 origin = transform.position;

            Ray ray = new Ray(origin, Vector3.up);

            if (Physics.Raycast(
                ray,
                out RaycastHit hit,
                _beamRange))
            {
                int hitLayer = 1 << hit.collider.gameObject.layer;

                if ((_cloudMask.value & hitLayer) == 0)
                {
                    return;
                }

                float playerHeight = _playerCollider != null
                    ? _playerCollider.bounds.extents.y
                    : 0.5f;

                Vector3 destination = new Vector3(
                    transform.position.x,
                    hit.collider.bounds.max.y +
                    playerHeight +
                    _cloudOffset,
                    transform.position.z
                );

                ShowBeam(origin, hit.point);

                _rb.position = destination;
                _rb.linearVelocity = Vector3.zero;
            }
        }

        private void ShowBeam(Vector3 start, Vector3 end)
        {
            if (_lineRenderer == null)
            {
                return;
            }

            _lineRenderer.positionCount = 2;
            _lineRenderer.SetPosition(0, start);
            _lineRenderer.SetPosition(1, end);

            _lineRenderer.enabled = true;

            CancelInvoke(nameof(HideBeam));
            Invoke(nameof(HideBeam), 0.2f);
        }

        private void HideBeam()
        {
            if (_lineRenderer != null)
            {
                _lineRenderer.enabled = false;
            }
        }
    }
}
