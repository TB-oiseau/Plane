using UnityEngine;

namespace SimulationCourse
{
    public sealed class PlaneChaseCamera : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Vector3 _offset = new Vector3(0f, 3f, -13f);
        [SerializeField] private Vector3 _lookAhead = new Vector3(0f, 1f, 10f);
        [SerializeField, Min(0.1f)] private float _positionSharpness = 6f;
        [SerializeField, Min(0.1f)] private float _rotationSharpness = 6f;

        private void Start() => Snap();

        private void LateUpdate()
        {
            if (_target == null) return;

            Quaternion yaw = Quaternion.Euler(0f, _target.eulerAngles.y, 0f);
            Vector3 desiredPos = _target.position + yaw * _offset;
            Vector3 lookPoint = _target.position + yaw * _lookAhead;
            Quaternion desiredRot = Quaternion.LookRotation(lookPoint - desiredPos, Vector3.up);

            float tp = 1f - Mathf.Exp(-_positionSharpness * Time.deltaTime);
            float tr = 1f - Mathf.Exp(-_rotationSharpness * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desiredPos, tp);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, tr);
        }

        private void Snap()
        {
            if (_target == null) return;
            Quaternion yaw = Quaternion.Euler(0f, _target.eulerAngles.y, 0f);
            transform.position = _target.position + yaw * _offset;
            transform.rotation = Quaternion.LookRotation(_target.position + yaw * _lookAhead - transform.position, Vector3.up);
        }
    }
}
