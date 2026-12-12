using UnityEngine;

namespace TableTop.Unity.Presentation.Cameras
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class BoardOrbitCamera : MonoBehaviour
    {
        [Header("Initial View")]

        [SerializeField, Range(25f, 75f)]
        private float _initialPitch = 45f;

        [SerializeField]
        private float _initialYaw = 0f;

        [SerializeField, Min(1f)]
        private float _framingPadding = 1.2f;

        [Header("Zoom Limits")]

        [SerializeField, Range(0.1f, 1f)]
        private float _minimumZoomFactor = 0.35f;

        [SerializeField, Min(1f)]
        private float _maximumZoomFactor = 2.5f;

        [Header("Pan Limits")]

        [SerializeField, Min(0f)]
        private float _panMargin = 1f;

        private const float MinimumPitch = 25f;
        private const float MaximumPitch = 75f;

        private Camera _camera;

        private Bounds _boardBounds;
        private Vector3 _pivot;

        private float _pitch;
        private float _yaw;

        private float _zoomFactor = 1f;
        private float _lastAspect;

        public bool IsInitialized { get; private set; }

        public Vector3 Pivot => _pivot;

        public float Pitch => _pitch;

        public float Yaw => _yaw;

        public float ZoomFactor => _zoomFactor;

        public void Frame(Bounds worldBounds)
        {
            _camera = GetComponent<Camera>();

            _camera.orthographic = true;

            _boardBounds = worldBounds;

            IsInitialized = true;

            ResetView();
        }

        public void ResetView()
        {
            if (!IsInitialized)
                return;

            _pivot = _boardBounds.center;

            _pitch = Mathf.Clamp(
                _initialPitch,
                MinimumPitch,
                MaximumPitch);

            _yaw = Mathf.Repeat(_initialYaw, 360f);

            _zoomFactor = 1f;

            ApplyView();
        }

        public void Orbit(
            float yawDelta,
            float pitchDelta)
        {
            if (!IsInitialized)
                return;

            _yaw = Mathf.Repeat(
                _yaw + yawDelta,
                360f);

            _pitch = Mathf.Clamp(
                _pitch + pitchDelta,
                MinimumPitch,
                MaximumPitch);

            ApplyView();
        }

        public void Zoom(float amount)
        {
            if (!IsInitialized)
                return;

            _zoomFactor = Mathf.Clamp(
                _zoomFactor * Mathf.Exp(-amount),
                _minimumZoomFactor,
                _maximumZoomFactor);

            ApplyView();
        }

        public void Pan(
            Vector2 previousScreenPosition,
            Vector2 currentScreenPosition)
        {
            if (!IsInitialized)
                return;

            var plane = new Plane(
                Vector3.up,
                _pivot);

            var previousRay = _camera.ScreenPointToRay(
                previousScreenPosition);

            var currentRay = _camera.ScreenPointToRay(
                currentScreenPosition);

            if (!plane.Raycast(
                    previousRay, out var previousDistance) ||
                !plane.Raycast(
                    currentRay, out var currentDistance))
            {
                return;
            }

            var previousPoint =
                previousRay.GetPoint(previousDistance);

            var currentPoint =
                currentRay.GetPoint(currentDistance);

            var movement = previousPoint - currentPoint;

            _pivot += movement;

            ClampPivot();

            ApplyView();
        }

        private void ClampPivot()
        {
            var min = _boardBounds.min;
            var max = _boardBounds.max;

            _pivot.x = Mathf.Clamp(
                _pivot.x,
                min.x - _panMargin,
                max.x + _panMargin);

            _pivot.z = Mathf.Clamp(
                _pivot.z,
                min.z - _panMargin,
                max.z + _panMargin);

            _pivot.y = _boardBounds.center.y;
        }

        private void ApplyView()
        {
            var rotation = Quaternion.Euler(
                _pitch,
                _yaw,
                0f);

            var aspect = Mathf.Max(
                0.01f,
                _camera.aspect);

            var fittedSize =
                OrthographicFraming.CalculateSize(
                    _boardBounds,
                    rotation,
                    aspect,
                    _framingPadding);

            _camera.orthographicSize =
                fittedSize * _zoomFactor;

            var boardRadius =
                _boardBounds.extents.magnitude;

            var pivotOffset = Vector3.Distance(
                _pivot, _boardBounds.center);

            var distance = Mathf.Max(
                10f,
                boardRadius + pivotOffset + 5f);

            var position =
                _pivot +
                rotation * Vector3.back * distance;

            transform.SetPositionAndRotation(
                position,
                rotation);

            _camera.farClipPlane = Mathf.Max(
                _camera.farClipPlane,
                distance + boardRadius + pivotOffset + 10f);

            _lastAspect = aspect;
        }

        public void SetView(
            Vector3 pivot,
            float pitch,
            float yaw,
            float zoomFactor)
        {
            if (!IsInitialized)
                return;

            _pivot = pivot;
            _pitch = Mathf.Clamp(pitch, MinimumPitch, MaximumPitch);
            _yaw = Mathf.Repeat(yaw, 360f);

            _zoomFactor = Mathf.Clamp(
                zoomFactor,
                _minimumZoomFactor,
                _maximumZoomFactor);

            ClampPivot();
            ApplyView();
        }

        private void LateUpdate()
        {
            if (!IsInitialized)
                return;

            var aspect = Mathf.Max(
                0.01f,
                _camera.aspect);

            if (!Mathf.Approximately(
                    aspect,
                    _lastAspect))
            {
                ApplyView();
            }
        }
    }
}