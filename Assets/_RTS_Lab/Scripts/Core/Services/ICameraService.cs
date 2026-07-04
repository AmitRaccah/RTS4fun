#nullable enable
using UnityEngine;

namespace RTSLab.Core.Services
{
    /// <summary>The RTS camera, plus the shared "where in the world did the player click" query.</summary>
    public interface ICameraService
    {
        Camera Camera { get; }
        Ray ScreenPointToRay(Vector2 screenPosition);
        bool TryScreenPointToGround(Vector2 screenPosition, out Vector3 worldPoint);
        void SetBounds(Bounds bounds);
    }
}
