using UnityEngine;

namespace SimulationCourse
{
    public sealed class AeroSurface : MonoBehaviour
    {
        [SerializeField] private Rigidbody _body;

        [Header("Геометрия")]
        [SerializeField, Min(0f)] private float _area = 8f;         

        [Header("Профиль")]
        [SerializeField] private float _liftSlope = 5f;            
        [SerializeField] private float _zeroLiftAoa = -3f;
        [SerializeField] private float _stallAoa = 15f;              
        [SerializeField] private float _cd0 = 0.03f;
        [SerializeField] private float _inducedFactor = 0.06f;

        [Header("Рули")]
        [Tooltip("На сколько градусов эквивалентно меняется угол атаки при отклонении руля на 1.")]
        [SerializeField] private float _controlAuthority;

        private float _deflection;

        public float Deflection
        {
            get => _deflection;
            set => _deflection = Mathf.Clamp(value, -1f, 1f);
        }

        public float StallDepth { get; private set; }

        private void FixedUpdate()
        {
            Vector3 position = transform.position;
            Vector3 velocity = _body.GetPointVelocity(position);
            float speed = velocity.magnitude;
            if (speed < 0.5f)
            {
                StallDepth = 0f;
                return;
            }

            Vector3 flowDir = velocity / speed;
            Vector3 liftAxis = Vector3.Cross(flowDir, transform.right);
            if (liftAxis.sqrMagnitude < 1e-6f)
            {
                StallDepth = 0f;
                return;
            }
            liftAxis.Normalize();

            float aoa = AeroMath.AngleOfAttack(transform.InverseTransformDirection(velocity));
            float alpha = aoa + _deflection * _controlAuthority * Mathf.Deg2Rad - _zeroLiftAoa * Mathf.Deg2Rad;

            float cl = AeroMath.LiftCoefficient(alpha, _liftSlope, _stallAoa * Mathf.Deg2Rad, out float stallDepth);
            float cd = AeroMath.DragCoefficient(_cd0, _inducedFactor, cl, alpha, stallDepth);
            StallDepth = stallDepth;

            float qS = AeroMath.DynamicPressure(speed) * _area;
            Vector3 force = liftAxis * (qS * cl) - flowDir * (qS * cd);
            _body.AddForceAtPosition(force, position, ForceMode.Force);
        }
    }
}
