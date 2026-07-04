#nullable enable
using System;
using UnityEngine;

namespace RTSLab.Core.Services
{
    /// <summary>
    /// Translates raw devices into high-level intents. Gameplay subscribes to these events instead of
    /// reading Input directly, so the control scheme can change in one place.
    /// </summary>
    public interface IInputService
    {
        /// <summary>Left click at a screen position (single select).</summary>
        event Action<Vector2> SelectClicked;

        /// <summary>Left-drag released, giving the screen-space selection rectangle.</summary>
        event Action<Rect> BoxSelected;

        /// <summary>Right click at a screen position; bool = queue (Shift held).</summary>
        event Action<Vector2, bool> ContextClicked;

        /// <summary>Escape pressed — clear the current selection.</summary>
        event Action ClearRequested;

        /// <summary>WASD/arrow pan direction for this frame (-1..1 per axis).</summary>
        Vector2 PanAxis { get; }

        /// <summary>Scroll-wheel zoom delta for this frame.</summary>
        float ZoomDelta { get; }
    }
}
