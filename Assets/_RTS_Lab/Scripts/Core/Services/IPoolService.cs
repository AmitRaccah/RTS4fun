#nullable enable
using UnityEngine;

namespace RTSLab.Core.Services
{
    /// <summary>Reuses transient GameObjects (VFX, markers, projectiles) instead of Instantiate/Destroy.</summary>
    public interface IPoolService
    {
        GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation);
        void Release(GameObject instance);
        void Prewarm(GameObject prefab, int count);
    }
}
