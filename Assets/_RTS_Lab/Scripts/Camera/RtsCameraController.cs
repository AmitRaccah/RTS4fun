#nullable enable
using RTSLab.Core.Logging;
using RTSLab.Core.Services;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace RTSLab.Runtime.Camera
{
    /// <summary>
    /// Drives the RTS camera rig: WASD/arrow + edge panning, scroll-wheel zoom, optional world-bounds
    /// clamping and smoothed motion. Also serves as the shared <see cref="ICameraService"/> so gameplay
    /// can raycast the ground and query the active <see cref="UnityEngine.Camera"/> without knowing about
    /// the rig. Lives on an empty parent GameObject whose child holds the actual Camera; this component
    /// moves the parent (the rig), while zoom adjusts the child camera.
    /// </summary>
    public sealed class RtsCameraController : MonoBehaviour, ICameraService
    {
        [Header("Camera")]
        [SerializeField] private UnityEngine.Camera cam = null!;

        [Header("Pan")]
        [SerializeField] private float panSpeed = 20f;
        [SerializeField] private bool edgePanEnabled = true;
        [SerializeField] private float edgePanBorder = 12f;

        [Header("Zoom")]
        [SerializeField] private float zoomSpeed = 4f;
        [SerializeField] private float zoomMin = 8f;
        [SerializeField] private float zoomMax = 40f;

        [Header("Smoothing")]
        [SerializeField] private float smoothTime = 0.12f;

        private static readonly Plane GroundPlane = new(Vector3.up, Vector3.zero);

        private IInputService input = null!;
        private ILogService log = null!;

        private Vector3 targetPosition;
        private Vector3 moveVelocity = Vector3.zero;
        private bool hasBounds;
        private Bounds bounds;

        /// <summary>The active camera used for all screen/world projection.</summary>
        public UnityEngine.Camera Camera => this.cam;

        [Inject]
        public void Construct(IInputService input, ILogService log)
        {
            this.input = input;
            this.log = log;
        }

        private void Awake()
        {
            if (this.cam == null)
            {
                this.cam = this.GetComponentInChildren<UnityEngine.Camera>();
                if (this.cam == null)
                    Debug.LogError($"{nameof(RtsCameraController)}: no {nameof(this.cam)} assigned and none found in children.", this);
            }

            this.targetPosition = this.transform.position;
        }

        private void Update()
        {
            if (this.input == null)
                return;

            var dt = Time.deltaTime;
            this.ApplyPan(dt);
            this.ApplyZoom(dt);
            this.ApplyBoundsClamp();

            this.transform.position = Vector3.SmoothDamp(
                this.transform.position, this.targetPosition, ref this.moveVelocity, this.smoothTime);
        }

        private void ApplyPan(float dt)
        {
            var axis = this.input.PanAxis;

            if (this.edgePanEnabled)
                axis += this.EdgePanAxis();

            if (axis.sqrMagnitude > 1f)
                axis = axis.normalized;

            if (axis.sqrMagnitude <= Mathf.Epsilon)
                return;

            // Pan on the world XZ plane relative to the rig's yaw so rotating the rig still pans correctly.
            var forward = this.transform.forward;
            forward.y = 0f;
            forward = forward.sqrMagnitude > Mathf.Epsilon ? forward.normalized : Vector3.forward;

            var right = this.transform.right;
            right.y = 0f;
            right = right.sqrMagnitude > Mathf.Epsilon ? right.normalized : Vector3.right;

            var move = (right * axis.x + forward * axis.y) * (this.panSpeed * dt);
            this.targetPosition += move;
        }

        private Vector2 EdgePanAxis()
        {
            var mouse = Mouse.current;
            if (mouse == null)
                return Vector2.zero;

            var pos = mouse.position.ReadValue();

            // Ignore when the cursor sits outside the game view to avoid runaway panning on focus loss.
            if (pos.x < 0f || pos.y < 0f || pos.x > Screen.width || pos.y > Screen.height)
                return Vector2.zero;

            var axis = Vector2.zero;
            if (pos.x <= this.edgePanBorder) axis.x -= 1f;
            else if (pos.x >= Screen.width - this.edgePanBorder) axis.x += 1f;

            if (pos.y <= this.edgePanBorder) axis.y -= 1f;
            else if (pos.y >= Screen.height - this.edgePanBorder) axis.y += 1f;

            return axis;
        }

        private void ApplyZoom(float dt)
        {
            var delta = this.input.ZoomDelta;
            if (Mathf.Approximately(delta, 0f))
                return;

            if (this.cam == null)
                return;

            if (this.cam.orthographic)
            {
                var size = this.cam.orthographicSize - delta * this.zoomSpeed * dt;
                this.cam.orthographicSize = Mathf.Clamp(size, this.zoomMin, this.zoomMax);
            }
            else
            {
                // Perspective rig: zoom by dollying the child camera along its local forward, clamping
                // the resulting height (local Y offset from the rig) between zoomMin/zoomMax.
                var local = this.cam.transform.localPosition;
                local += this.cam.transform.localRotation * Vector3.forward * (delta * this.zoomSpeed * dt);
                local.y = Mathf.Clamp(local.y, this.zoomMin, this.zoomMax);
                this.cam.transform.localPosition = local;
            }
        }

        private void ApplyBoundsClamp()
        {
            if (!this.hasBounds)
                return;

            var p = this.targetPosition;
            p.x = Mathf.Clamp(p.x, this.bounds.min.x, this.bounds.max.x);
            p.z = Mathf.Clamp(p.z, this.bounds.min.z, this.bounds.max.z);
            this.targetPosition = p;
        }

        /// <summary>Screen ray from the active camera (screen origin bottom-left).</summary>
        public Ray ScreenPointToRay(Vector2 screenPosition) => this.cam.ScreenPointToRay(screenPosition);

        /// <summary>
        /// Projects a screen point onto the y=0 ground plane (placeholder terrain height). Returns false
        /// when the ray is parallel to or points away from the plane.
        /// </summary>
        public bool TryScreenPointToGround(Vector2 screenPosition, out Vector3 worldPoint)
        {
            var ray = this.cam.ScreenPointToRay(screenPosition);
            if (GroundPlane.Raycast(ray, out var enter))
            {
                worldPoint = ray.GetPoint(enter);
                return true;
            }

            worldPoint = Vector3.zero;
            return false;
        }

        /// <summary>Constrains rig panning to the given world bounds (XZ). Call with map extents on load.</summary>
        public void SetBounds(Bounds bounds)
        {
            this.bounds = bounds;
            this.hasBounds = true;
        }
    }
}
