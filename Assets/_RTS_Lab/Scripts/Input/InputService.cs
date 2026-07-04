#nullable enable
using System;
using RTSLab.Core.Services;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting;
using VContainer.Unity;

namespace RTSLab.Runtime.Input
{
    /// <summary>
    /// Reads the low-level New Input System devices each frame and republishes them as high-level RTS
    /// intents (single-select, box-select, context command, clear) plus continuous pan/zoom values.
    /// Gameplay subscribes to <see cref="IInputService"/> and never touches devices directly, so the
    /// control scheme can be changed in this one place. Ticked by VContainer as an entry point.
    /// </summary>
    public sealed class InputService : IInputService, ITickable
    {
        /// <summary>Pixel distance below which a left press/release counts as a click, not a box drag.</summary>
        private const float DragThreshold = 8f;

        private Vector2 dragStartScreenPos;
        private bool dragging;

        /// <inheritdoc />
        public event Action<Vector2>? SelectClicked;

        /// <inheritdoc />
        public event Action<Rect>? BoxSelected;

        /// <inheritdoc />
        public event Action<Vector2, bool>? ContextClicked;

        /// <inheritdoc />
        public event Action? ClearRequested;

        /// <inheritdoc />
        public Vector2 PanAxis { get; private set; }

        /// <inheritdoc />
        public float ZoomDelta { get; private set; }

        [Preserve]
        public InputService()
        {
        }

        void ITickable.Tick()
        {
            var mouse = Mouse.current;
            var keyboard = Keyboard.current;

            this.PanAxis = ReadPanAxis(keyboard);
            this.ZoomDelta = mouse != null ? mouse.scroll.ReadValue().y : 0f;

            this.HandleSelection(mouse);
            this.HandleContext(mouse, keyboard);
            this.HandleClear(keyboard);
        }

        private void HandleSelection(Mouse? mouse)
        {
            if (mouse == null)
            {
                this.dragging = false;
                return;
            }

            var current = mouse.position.ReadValue();

            if (mouse.leftButton.wasPressedThisFrame)
            {
                this.dragStartScreenPos = current;
                this.dragging = true;
            }

            if (mouse.leftButton.wasReleasedThisFrame && this.dragging)
            {
                this.dragging = false;
                if (Vector2.Distance(this.dragStartScreenPos, current) < DragThreshold)
                    this.SelectClicked?.Invoke(current);
                else
                    this.BoxSelected?.Invoke(RectFromCorners(this.dragStartScreenPos, current));
            }
        }

        private void HandleContext(Mouse? mouse, Keyboard? keyboard)
        {
            if (mouse == null)
                return;

            if (mouse.rightButton.wasPressedThisFrame)
            {
                var shiftHeld = keyboard != null &&
                                (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed);
                this.ContextClicked?.Invoke(mouse.position.ReadValue(), shiftHeld);
            }
        }

        private void HandleClear(Keyboard? keyboard)
        {
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                this.ClearRequested?.Invoke();
        }

        private static Vector2 ReadPanAxis(Keyboard? keyboard)
        {
            if (keyboard == null)
                return Vector2.zero;

            var x = 0f;
            var y = 0f;

            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) y -= 1f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) y += 1f;

            return new Vector2(x, y);
        }

        /// <summary>Builds a normalized screen-space Rect (positive width/height) from two corner points.</summary>
        private static Rect RectFromCorners(Vector2 a, Vector2 b)
        {
            var min = Vector2.Min(a, b);
            var max = Vector2.Max(a, b);
            return new Rect(min.x, min.y, max.x - min.x, max.y - min.y);
        }
    }
}
