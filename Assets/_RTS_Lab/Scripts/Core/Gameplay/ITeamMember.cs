#nullable enable
using RTSLab.Core.Teams;

namespace RTSLab.Core.Gameplay
{
    /// <summary>Anything that belongs to a team (units, buildings, capture zones).</summary>
    public interface ITeamMember
    {
        TeamId Team { get; }
    }
}
