#nullable enable
using RTSLab.Core.Teams;

namespace RTSLab.Core.Gameplay
{
    /// <summary>
    /// Lets a factory or authoring step assign a team to an instance after it is created, without
    /// depending on the concrete team component. Implementers should apply any team-dependent visuals
    /// (e.g. color) in response to being assigned.
    /// </summary>
    public interface ITeamAssignable
    {
        void SetTeam(TeamId team);
    }
}
