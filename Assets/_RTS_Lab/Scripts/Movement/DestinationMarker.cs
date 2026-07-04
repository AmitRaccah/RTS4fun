#nullable enable
using RTSLab.Core.Services;
using UnityEngine;
using VContainer;

namespace RTSLab.Runtime.Movement
{
    /// <summary>
    /// A short-lived, pooled placeholder that marks where a move order was issued. It releases itself
    /// back to the pool after <see cref="lifetime"/> seconds; if no pool was injected it simply
    /// deactivates so it is safe to use as a plain scene object during prototyping.
    /// </summary>
    public sealed class DestinationMarker : MonoBehaviour
    {
        [SerializeField] private float lifetime = 1f;

        private IPoolService? pool;
        private float spawnTime;

        [Inject]
        public void Construct(IPoolService pool)
        {
            this.pool = pool;
        }

        private void OnEnable()
        {
            this.spawnTime = Time.time;
        }

        private void Update()
        {
            if (Time.time - this.spawnTime < this.lifetime)
                return;

            if (this.pool != null)
                this.pool.Release(this.gameObject);
            else
                this.gameObject.SetActive(false);
        }
    }
}
