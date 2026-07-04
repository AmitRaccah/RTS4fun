#nullable enable
namespace RTSLab.Core.Teams
{
    /// <summary>Resolves the relation between two teams from the scenario's setup data.</summary>
    public interface ITeamRelationService
    {
        TeamRelation GetRelation(TeamId a, TeamId b);
        bool AreEnemies(TeamId a, TeamId b);
    }
}
