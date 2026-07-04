#nullable enable
using System;
using System.Collections.Generic;
using RTSLab.Core.Teams;
using UnityEngine;

namespace RTSLab.Core.Definitions
{
    /// <summary>One explicit relation override between two teams (both directions treated the same).</summary>
    [Serializable]
    public struct RelationOverride
    {
        public int teamA;
        public int teamB;
        public TeamRelation relation;
    }

    /// <summary>
    /// The roster + relation data for a scenario. Default rule (applied by the relation service):
    /// a team is Self to itself and Enemy to everyone else, unless an override says otherwise
    /// (e.g. mark the neutral team Neutral toward all). Nothing is hardcoded to a fixed team index.
    /// </summary>
    [CreateAssetMenu(menuName = "RTS Lab/Team Setup", fileName = "TeamSetup")]
    public sealed class TeamSetupDefinition : ScriptableObject
    {
        [SerializeField] private TeamDefinition[] teams = Array.Empty<TeamDefinition>();
        [SerializeField] private RelationOverride[] overrides = Array.Empty<RelationOverride>();

        public IReadOnlyList<TeamDefinition> Teams => this.teams;
        public IReadOnlyList<RelationOverride> Overrides => this.overrides;
    }
}
