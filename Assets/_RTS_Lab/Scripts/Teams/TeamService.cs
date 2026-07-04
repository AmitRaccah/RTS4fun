#nullable enable
using System;
using System.Collections.Generic;
using RTSLab.Core.Definitions;
using RTSLab.Core.Teams;
using UnityEngine.Scripting;

namespace RTSLab.Runtime.Teams
{
    /// <summary>
    /// Read-only access to the teams configured for the active scenario. Backed by the scenario's
    /// <see cref="TeamSetupDefinition"/>, indexed once at construction for O(1) lookups.
    /// </summary>
    public sealed class TeamService : ITeamService
    {
        private readonly TeamSetupDefinition setup;
        private readonly Dictionary<int, TeamDefinition> definitionsByIndex;

        [Preserve]
        public TeamService(TeamSetupDefinition setup)
        {
            this.setup = setup ?? throw new ArgumentNullException(nameof(setup));
            this.definitionsByIndex = new Dictionary<int, TeamDefinition>();

            IReadOnlyList<TeamDefinition> teams = setup.Teams;
            for (int i = 0; i < teams.Count; i++)
            {
                TeamDefinition definition = teams[i];
                if (definition == null)
                    throw new ArgumentException($"{nameof(setup)} contains a null {nameof(TeamDefinition)} at index {i}.", nameof(setup));

                this.definitionsByIndex[definition.TeamId.Index] = definition;
            }
        }

        public IReadOnlyList<TeamDefinition> Teams => this.setup.Teams;

        public TeamDefinition GetDefinition(TeamId team)
        {
            if (this.definitionsByIndex.TryGetValue(team.Index, out TeamDefinition definition))
                return definition;

            throw new KeyNotFoundException($"No {nameof(TeamDefinition)} is configured for {nameof(team)} '{team}'.");
        }

        public bool IsPlayerControlled(TeamId team) => this.GetDefinition(team).IsPlayerControlled;
    }
}
