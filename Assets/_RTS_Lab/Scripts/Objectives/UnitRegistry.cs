#nullable enable
using System;
using System.Collections.Generic;
using RTSLab.Core.Services;
using RTSLab.Core.Signals;
using RTSLab.Core.Teams;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace RTSLab.Runtime.Objectives
{
    /// <summary>
    /// Tracks the live units on each team, maintained purely from spawn/death signals so no system has to
    /// scan the scene. Keeps a per-team-index list plus a flat list of every unit; both are exposed as
    /// read-only views. Consumed by the AI (targets) and objective/UI queries.
    /// </summary>
    public sealed class UnitRegistry : IUnitRegistry, IInitializable, IDisposable
    {
        private static readonly IReadOnlyList<GameObject> Empty = Array.Empty<GameObject>();

        private readonly SignalBus signalBus;
        private readonly Dictionary<int, List<GameObject>> unitsByTeam = new();
        private readonly List<GameObject> all = new();

        [UnityEngine.Scripting.Preserve]
        public UnitRegistry(SignalBus signalBus)
        {
            this.signalBus = signalBus ?? throw new ArgumentNullException(nameof(signalBus));
        }

        public IReadOnlyList<GameObject> All => this.all;

        public IReadOnlyList<GameObject> UnitsOf(TeamId team)
        {
            return this.unitsByTeam.TryGetValue(team.Index, out List<GameObject> units) ? units : Empty;
        }

        public void Initialize()
        {
            this.signalBus.Subscribe<UnitSpawnedSignal>(this.OnUnitSpawned);
            this.signalBus.Subscribe<UnitDiedSignal>(this.OnUnitDied);
        }

        public void Dispose()
        {
            this.signalBus.TryUnsubscribe<UnitSpawnedSignal>(this.OnUnitSpawned);
            this.signalBus.TryUnsubscribe<UnitDiedSignal>(this.OnUnitDied);
        }

        private void OnUnitSpawned(UnitSpawnedSignal signal)
        {
            GameObject unit = signal.Unit;
            if (unit == null)
                return;

            List<GameObject> teamUnits = this.GetOrCreateTeamList(signal.Team.Index);
            if (teamUnits.Contains(unit))
                return;

            teamUnits.Add(unit);
            this.all.Add(unit);
        }

        private void OnUnitDied(UnitDiedSignal signal)
        {
            GameObject unit = signal.Unit;
            if (unit == null)
                return;

            if (this.unitsByTeam.TryGetValue(signal.Team.Index, out List<GameObject> teamUnits))
                teamUnits.Remove(unit);

            this.all.Remove(unit);
        }

        private List<GameObject> GetOrCreateTeamList(int teamIndex)
        {
            if (this.unitsByTeam.TryGetValue(teamIndex, out List<GameObject> units))
                return units;

            units = new List<GameObject>();
            this.unitsByTeam[teamIndex] = units;
            return units;
        }
    }
}
