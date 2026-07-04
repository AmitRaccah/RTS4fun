#nullable enable
using System;
using RTSLab.Core.Definitions;
using RTSLab.Core.Teams;
using UnityEngine.Scripting;

namespace RTSLab.Runtime.Teams
{
    /// <summary>
    /// Resolves the relation between two teams from the scenario's setup data. Delegates the actual
    /// rule to <see cref="TeamRelationRules"/> so the logic stays pure and unit testable.
    /// </summary>
    public sealed class TeamRelationService : ITeamRelationService
    {
        private readonly TeamSetupDefinition setup;

        [Preserve]
        public TeamRelationService(TeamSetupDefinition setup)
        {
            this.setup = setup ?? throw new ArgumentNullException(nameof(setup));
        }

        public TeamRelation GetRelation(TeamId a, TeamId b) => TeamRelationRules.Resolve(a, b, this.setup.Overrides);

        public bool AreEnemies(TeamId a, TeamId b) => this.GetRelation(a, b) == TeamRelation.Enemy;
    }
}
