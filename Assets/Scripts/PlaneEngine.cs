using UnityEngine;

namespace SimulationCourse
{
    public sealed class PlaneEngine : MonoBehaviour
    {
        [SerializeField] private Rigidbody _body;
        [SerializeField, Min(0f)] private float _maxThrust = 3500f;     
        [SerializeField, Min(1f)] private float _zeroThrustSpeed = 80f; 
        [SerializeField, Min(0f)] private float _response = 2f;         

        private float _smoothedThrottle;

        public float Throttle { get; set; }

        public float Thrust { get; private set; }

        private void FixedUpdate()
        {
            _smoothedThrottle = Mathf.MoveTowards(_smoothedThrottle, Mathf.Clamp01(Throttle), _response * Time.fixedDeltaTime);

            float forwardSpeed = Mathf.Max(0f, Vector3.Dot(_body.linearVelocity, transform.forward));
            Thrust = _maxThrust * _smoothedThrottle * Mathf.Clamp01(1f - forwardSpeed / _zeroThrustSpeed);
            _body.AddForceAtPosition(transform.forward * Thrust, transform.position, ForceMode.Force);
        }
    }
}
