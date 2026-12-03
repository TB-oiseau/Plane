using UnityEngine;

namespace SimulationCourse
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PlaneHud : MonoBehaviour
    {
        [SerializeField] private PlaneController _controller;
        [SerializeField] private PlaneEngine _engine;
        [SerializeField] private AeroSurface[] _wings;

        private const float RefreshPeriod = 0.1f;

        private Rigidbody _body;
        private Vector3 _previousVelocity;
        private float _gForce = 1f;
        private float _nextRefresh;
        private readonly GUIContent _content = new GUIContent();
        private GUIStyle _style;

        public float GForce => _gForce;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _previousVelocity = _body.linearVelocity;
        }

        private void FixedUpdate()
        {
            Vector3 velocity = _body.linearVelocity;
            Vector3 acceleration = (velocity - _previousVelocity) / Time.fixedDeltaTime;
            _previousVelocity = velocity;

            float raw = Vector3.Dot(acceleration - Physics.gravity, transform.up) / -Physics.gravity.y;
            _gForce = Mathf.Lerp(_gForce, raw, 0.2f);
        }

        private void Update()
        {
            if (Time.unscaledTime < _nextRefresh) return;
            _nextRefresh = Time.unscaledTime + RefreshPeriod;
            _content.text = BuildText();
        }

        private string BuildText()
        {
            Vector3 v = _body.linearVelocity;
            float speed = v.magnitude;
            float aoa = speed < 0.5f ? 0f : AeroMath.AngleOfAttack(transform.InverseTransformDirection(v)) * Mathf.Rad2Deg;
            float pitch = Mathf.Asin(Mathf.Clamp(transform.forward.y, -1f, 1f)) * Mathf.Rad2Deg;
            float roll = Mathf.Atan2(-transform.right.y, transform.up.y) * Mathf.Rad2Deg;

            bool stalled = false;
            if (_wings != null)
            {
                foreach (AeroSurface wing in _wings)
                {
                    if (wing != null) stalled |= wing.StallDepth > 0f;
                }
            }

            stalled &= speed > 5f;

            float throttle = _controller != null ? _controller.ThrottleLevel * 100f : 0f;
            float thrustKn = _engine != null ? _engine.Thrust / 1000f : 0f;

            return
                $"Скорость: {speed:0.0} м/с ({speed * 3.6f:0} км/ч)   Высота: {transform.position.y:0} м\n" +
                $"Угол атаки: {aoa:0.0} °   Вертикальная: {v.y:0.0} м/с\n" +
                $"Газ: {throttle:0} %   Тяга: {thrustKn:0.00} кН\n" +
                $"Крен: {roll:0} °   Тангаж: {pitch:0} °   Курс: {transform.eulerAngles.y:0} °\n" +
                $"Перегрузка: {_gForce:0.0} g" +
                (stalled ? "   <b><color=red>СВАЛИВАНИЕ</color></b>" : "");
        }

        private void OnGUI()
        {
            if (string.IsNullOrEmpty(_content.text)) return;

            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.box)
                {
                    alignment = TextAnchor.UpperLeft,
                    richText = true,
                    normal = { textColor = Color.white }
                };
            }

            _style.fontSize = Mathf.Max(14, Screen.height / 45);
            _style.padding = new RectOffset(12, 12, 8, 8);

            Vector2 size = _style.CalcSize(_content);
            GUI.Box(new Rect(10, 10, size.x, size.y), _content, _style);
        }
    }
}
