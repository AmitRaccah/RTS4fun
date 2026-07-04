#nullable enable
using System;
using System.Collections.Generic;
using RTSLab.Core.Definitions;
using RTSLab.Core.Services;
using RTSLab.Core.Signals;
using RTSLab.Core.Teams;
using UnityEngine.Scripting;
using VContainer.Unity;

namespace RTSLab.Runtime.Resources
{
    /// <summary>
    /// Placeholder per-team economy. There is no gathering: each team's balance is seeded from its
    /// <see cref="TeamDefinition.StartingResources"/> and thereafter changes only through spending or
    /// capture income. Capturing a zone grants the new owner <see cref="CaptureIncome"/>. Every change to
    /// a balance fires a single <see cref="ResourcesChangedSignal"/> so UI reacts without polling.
    /// Subscribes to <see cref="ZoneCapturedSignal"/> in <see cref="Initialize"/> and unsubscribes in
    /// <see cref="Dispose"/>.
    /// </summary>
    public sealed class ResourceService : IResourceService, IInitializable, IDisposable
    {
        /// <summary>Flat resource reward granted to a team when it captures a zone.</summary>
        private const int CaptureIncome = 50;

        private readonly ITeamService teams;
        private readonly SignalBus signalBus;
        private readonly Dictionary<int, int> balances = new();

        [Preserve]
        public ResourceService(ITeamService teams, SignalBus signalBus)
        {
            this.teams = teams;
            this.signalBus = signalBus;
        }

        public void Initialize()
        {
            IReadOnlyList<TeamDefinition> definitions = this.teams.Teams;
            for (int i = 0; i < definitions.Count; i++)
            {
                TeamDefinition definition = definitions[i];
                this.balances[definition.TeamId.Index] = definition.StartingResources;
            }

            this.signalBus.Subscribe<ZoneCapturedSignal>(this.OnZoneCaptured);
        }

        public void Dispose()
        {
            this.signalBus.TryUnsubscribe<ZoneCapturedSignal>(this.OnZoneCaptured);
        }

        /// <summary>Returns the team's current balance (0 if the team was never seeded).</summary>
        public int Get(TeamId team) =>
            this.balances.TryGetValue(team.Index, out int amount) ? amount : 0;

        /// <summary>
        /// Adds <paramref name="amount"/> to the team's balance (clamped so it never drops below 0) and
        /// fires a change signal if the balance actually moved. Non-positive amounts that leave the
        /// balance unchanged are silent.
        /// </summary>
        public void Add(TeamId team, int amount)
        {
            int current = this.Get(team);
            int updated = Math.Max(0, current + amount);
            if (updated == current)
                return;

            this.balances[team.Index] = updated;
            this.signalBus.Fire(new ResourcesChangedSignal(team, updated));
        }

        /// <summary>
        /// Spends <paramref name="amount"/> from the team's balance. Returns false and changes nothing if
        /// the amount is negative or the team cannot afford it; otherwise debits the balance and fires a
        /// change signal.
        /// </summary>
        public bool TrySpend(TeamId team, int amount)
        {
            if (amount < 0)
                return false;

            int current = this.Get(team);
            if (current < amount)
                return false;

            int updated = current - amount;
            this.balances[team.Index] = updated;
            this.signalBus.Fire(new ResourcesChangedSignal(team, updated));
            return true;
        }

        private void OnZoneCaptured(ZoneCapturedSignal signal) =>
            this.Add(signal.NewOwner, CaptureIncome);
    }
}
