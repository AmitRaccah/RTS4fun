#nullable enable
using System.Collections.Generic;
using RTSLab.Core.Definitions;
using RTSLab.Core.Teams;

namespace RTSLab.Runtime.Teams
{
    /// <summary>
    /// The single source of truth for how two teams relate. A pure function so it can be unit tested
    /// without Unity: a team is <see cref="TeamRelation.Self"/> to itself and
    /// <see cref="TeamRelation.Enemy"/> to everyone else, unless an override (matched in either
    /// direction) says otherwise.
    /// </summary>
    public static class TeamRelationRules
    {
        /// <summary>
        /// Resolves the relation from <paramref name="a"/> toward <paramref name="b"/>. Overrides are
        /// symmetric: an override for (teamA, teamB) also applies to (teamB, teamA).
        /// </summary>
        public static TeamRelation Resolve(TeamId a, TeamId b, IReadOnlyList<RelationOverride> overrides)
        {
            if (a.Index == b.Index)
                return TeamRelation.Self;

            if (overrides != null)
            {
                for (int i = 0; i < overrides.Count; i++)
                {
                    RelationOverride o = overrides[i];
                    bool forward = o.teamA == a.Index && o.teamB == b.Index;
                    bool reverse = o.teamA == b.Index && o.teamB == a.Index;
                    if (forward || reverse)
                        return o.relation;
                }
            }

            return TeamRelation.Enemy;
        }
    }
}
