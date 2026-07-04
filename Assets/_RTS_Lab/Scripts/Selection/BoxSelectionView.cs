#nullable enable
using UnityEngine;
using UnityEngine.InputSystem;

namespace RTSLab.Runtime.Selection
{
    /// <summary>
    /// Draws the drag-selection rectangle while the left mouse button is held. Purely visual and
    /// self-contained (no DI): it reads <see cref="Mouse.current"/> directly and renders in OnGUI.
    /// Note the coordinate flip — <see cref="Mouse"/> position is bottom-left origin (y up), while IMGUI
    /// is top-left origin (y down), so the box is built in GUI space via Screen.height - mouseY.
    /// </summary>
    public sealed class BoxSelectionView : MonoBehaviour
    {
        [SerializeField] private Color fillColor = new(0.3f, 0.6f, 1f, 0.15f);
        [SerializeField] private Color borderColor = new(0.3f, 0.6f, 1f, 0.8f);
        [SerializeField] private float borderThickness = 1f;
        [SerializeField] private float dragThreshold = 8f;

        private Texture2D? whiteTexture;
        private Vector2 startGuiPos;
        private bool dragging;

        private void OnDisable() => this.dragging = false;

        private void OnDestroy()
        {
            if (this.whiteTexture != null)
                Destroy(this.whiteTexture);
        }

        private void Update()
        {
            var mouse = Mouse.current;
            if (mouse == null)
            {
                this.dragging = false;
                return;
            }

            if (mouse.leftButton.wasPressedThisFrame)
            {
                this.startGuiPos = ToGuiPoint(mouse.position.ReadValue());
                this.dragging = true;
            }
            else if (!mouse.leftButton.isPressed)
            {
                this.dragging = false;
            }
        }

        private void OnGUI()
        {
            if (!this.dragging)
                return;

            var mouse = Mouse.current;
            if (mouse == null)
                return;

            var currentGui = ToGuiPoint(mouse.position.ReadValue());

            // Suppress the box until the drag clears the click threshold, matching InputService semantics.
            if (Vector2.Distance(this.startGuiPos, currentGui) < this.dragThreshold)
                return;

            var rect = RectFromCorners(this.startGuiPos, currentGui);
            var tex = this.WhiteTexture();

            // Fill.
            GUI.color = this.fillColor;
            GUI.DrawTexture(rect, tex);

            // Border (four edges).
            GUI.color = this.borderColor;
            var t = this.borderThickness;
            GUI.DrawTexture(new Rect(rect.xMin, rect.yMin, rect.width, t), tex);                 // top
            GUI.DrawTexture(new Rect(rect.xMin, rect.yMax - t, rect.width, t), tex);              // bottom
            GUI.DrawTexture(new Rect(rect.xMin, rect.yMin, t, rect.height), tex);                 // left
            GUI.DrawTexture(new Rect(rect.xMax - t, rect.yMin, t, rect.height), tex);             // right

            GUI.color = Color.white;
        }

        private Texture2D WhiteTexture()
        {
            if (this.whiteTexture == null)
            {
                this.whiteTexture = new Texture2D(1, 1);
                this.whiteTexture.SetPixel(0, 0, Color.white);
                this.whiteTexture.Apply();
            }

            return this.whiteTexture;
        }

        private static Vector2 ToGuiPoint(Vector2 mousePosition) =>
            new(mousePosition.x, Screen.height - mousePosition.y);

        private static Rect RectFromCorners(Vector2 a, Vector2 b)
        {
            var min = Vector2.Min(a, b);
            var max = Vector2.Max(a, b);
            return new Rect(min.x, min.y, max.x - min.x, max.y - min.y);
        }
    }
}
