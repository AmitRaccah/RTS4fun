#nullable enable
using System.Collections.Generic;
using RTSLab.Core.Definitions;

namespace RTSLab.Core.Teams
{
    /// <summary>Read-only access to the teams configured for the active scenario.</summary>
    public interface ITeamService
    {
        IReadOnlyList<TeamDefinition> Teams { get; }
        TeamDefinition GetDefinition(TeamId team);
        bool IsPlayerControlled(TeamId team);
    }
}
