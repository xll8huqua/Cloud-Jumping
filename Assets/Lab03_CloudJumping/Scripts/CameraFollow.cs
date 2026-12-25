using UnityEngine;

namespace Lab03
{
    public class CameraFollow : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform _target;

        [Header("Camera Settings")]
        [SerializeField] private Vector3 _offset =
            new Vector3(0f, 3f, -10f);

        [SerializeField] private float _smoothSpeed = 5f;

        [SerializeField] private float _lookAhead = 0f;

        private void LateUpdate()
        {
            if (_target == null)
            {
                return;
            }

            Vector3 targetPosition =
                _target.position + _offset;

            targetPosition.x += _lookAhead;

            transform.position = Vector3.Lerp(
                transform.position,
                targetPosition,
                _smoothSpeed * Time.deltaTime
            );
        }
    }
}
