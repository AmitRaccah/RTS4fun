#nullable enable
using System;
using System.Collections.Generic;
using RTSLab.Core.Logging;
using RTSLab.Core.Services;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace RTSLab.Runtime.Pooling
{
    /// <summary>
    /// Reuses transient GameObjects instead of Instantiate/Destroy. Instances are created through the
    /// DI resolver's <c>Instantiate</c> so their <c>[Inject]</c> methods run once at creation; recycled
    /// instances keep their injected state.
    /// </summary>
    public sealed class PoolService : IPoolService
    {
        private readonly IObjectResolver resolver;
        private readonly ILogService log;
        private readonly Dictionary<GameObject, Stack<GameObject>> pools = new();
        private readonly Dictionary<GameObject, GameObject> instanceToPrefab = new();

        [UnityEngine.Scripting.Preserve]
        public PoolService(IObjectResolver resolver, ILogService log)
        {
            this.resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
            this.log = log ?? throw new ArgumentNullException(nameof(log));
        }

        public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
        {
            if (prefab == null)
                throw new ArgumentNullException(nameof(prefab));

            Stack<GameObject> stack = this.GetStack(prefab);
            while (stack.Count > 0)
            {
                GameObject pooled = stack.Pop();
                // A pooled instance may have been destroyed externally (e.g. scene unload).
                if (pooled == null)
                    continue;

                Transform pooledTransform = pooled.transform;
                pooledTransform.SetPositionAndRotation(position, rotation);
                pooled.SetActive(true);
                return pooled;
            }

            GameObject instance = this.resolver.Instantiate(prefab, position, rotation);
            this.instanceToPrefab[instance] = prefab;
            return instance;
        }

        public void Release(GameObject instance)
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance));

            if (!this.instanceToPrefab.TryGetValue(instance, out GameObject prefab))
            {
                this.log.Warning($"{nameof(PoolService)}: released an instance '{instance.name}' that was not created by this pool; destroying it.");
                UnityEngine.Object.Destroy(instance);
                return;
            }

            instance.SetActive(false);
            this.GetStack(prefab).Push(instance);
        }

        public void Prewarm(GameObject prefab, int count)
        {
            if (prefab == null)
                throw new ArgumentNullException(nameof(prefab));

            Stack<GameObject> stack = this.GetStack(prefab);
            for (int i = 0; i < count; i++)
            {
                GameObject instance = this.resolver.Instantiate(prefab, Vector3.zero, Quaternion.identity);
                this.instanceToPrefab[instance] = prefab;
                instance.SetActive(false);
                stack.Push(instance);
            }
        }

        private Stack<GameObject> GetStack(GameObject prefab)
        {
            if (!this.pools.TryGetValue(prefab, out Stack<GameObject> stack))
            {
                stack = new Stack<GameObject>();
                this.pools[prefab] = stack;
            }

            return stack;
        }
    }
}
