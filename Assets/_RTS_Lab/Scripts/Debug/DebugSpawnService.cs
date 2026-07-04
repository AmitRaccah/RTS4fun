#nullable enable
using System;
using RTSLab.Core.Logging;
using RTSLab.Core.Services;
using RTSLab.Core.Signals;
using RTSLab.Core.Teams;
using UnityEngine;
using UnityEngine.Scripting;
using VContainer.Unity;

namespace RTSLab.Runtime.Debugging
{
    /// <summary>
    /// Dev-only: once the first map finishes loading, spawns a row of player-team units through the
    /// factory so selection and movement can be exercised before UI, AI, or map authoring exist.
    /// Because units are created through the factory (which instantiates via the DI resolver), their
    /// components are dependency-injected automatically. Clear the unit in the scope's settings to disable.
    /// </summary>
    public sealed class DebugSpawnService : IInitializable, IDisposable
    {
        private readonly IUnitFactory factory;
        private readonly SignalBus signalBus;
        private readonly DebugSpawnSettings settings;
        private readonly ILogService log;

        [Preserve]
        public DebugSpawnService(IUnitFactory factory, SignalBus signalBus, DebugSpawnSettings settings, ILogService log)
        {
            this.factory = factory;
            this.signalBus = signalBus;
            this.settings = settings;
            this.log = log;
        }

        public void Initialize() => this.signalBus.Subscribe<MapLoadedSignal>(this.OnMapLoaded);

        public void Dispose() => this.signalBus.TryUnsubscribe<MapLoadedSignal>(this.OnMapLoaded);

        private void OnMapLoaded(MapLoadedSignal signal)
        {
            if (this.settings.Unit == null)
                return;

            var team = new TeamId(this.settings.TeamIndex);
            for (int i = 0; i < this.settings.Count; i++)
            {
                Vector3 position = this.settings.Origin + new Vector3(i * this.settings.Spacing, 0f, 0f);
                this.factory.Create(this.settings.Unit, team, position);
            }

            this.log.Info($"{nameof(DebugSpawnService)}: spawned {this.settings.Count} unit(s) for team {this.settings.TeamIndex} on '{signal.SceneName}'.");
        }
    }
}
