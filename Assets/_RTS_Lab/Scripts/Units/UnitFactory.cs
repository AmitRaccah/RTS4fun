#nullable enable
using System;
using RTSLab.Core.Definitions;
using RTSLab.Core.Logging;
using RTSLab.Core.Services;
using RTSLab.Core.Signals;
using RTSLab.Core.Teams;
using UnityEngine;
using UnityEngine.Scripting;

namespace RTSLab.Runtime.Units
{
    /// <summary>
    /// Creates fully-wired unit instances from a <see cref="UnitDefinition"/> via the pool. The pool
    /// instantiates through the DI resolver, so the instance's <c>[Inject]</c> methods run automatically;
    /// this factory only applies the definition/team and announces the spawn.
    /// </summary>
    public sealed class UnitFactory : IUnitFactory
    {
        private readonly IPoolService pool;
        private readonly SignalBus signalBus;
        private readonly ILogService log;

        [Preserve]
        public UnitFactory(IPoolService pool, SignalBus signalBus, ILogService log)
        {
            this.pool = pool ?? throw new ArgumentNullException(nameof(pool));
            this.signalBus = signalBus ?? throw new ArgumentNullException(nameof(signalBus));
            this.log = log ?? throw new ArgumentNullException(nameof(log));
        }

        public GameObject Create(UnitDefinition definition, TeamId team, Vector3 position)
        {
            if (definition == null)
                throw new ArgumentNullException(nameof(definition));
            if (definition.Prefab == null)
                throw new ArgumentException($"{nameof(UnitDefinition)} '{definition.DisplayName}' has no prefab.", nameof(definition));

            GameObject go = this.pool.Get(definition.Prefab, position, Quaternion.identity);

            UnitAuthoring authoring = go.GetComponent<UnitAuthoring>();
            if (authoring == null)
                this.log.Error($"{nameof(UnitFactory)}: prefab '{definition.Prefab.name}' is missing a {nameof(UnitAuthoring)} component; unit will not be initialized.");
            else
                authoring.Initialize(definition, team);

            this.signalBus.Fire(new UnitSpawnedSignal(go, team));
            return go;
        }
    }
}
