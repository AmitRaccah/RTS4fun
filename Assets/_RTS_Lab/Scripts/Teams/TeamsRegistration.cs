#nullable enable
using RTSLab.Core.Definitions;
using RTSLab.Core.Teams;
using VContainer;

namespace RTSLab.Runtime.Teams
{
    /// <summary>
    /// Wires the team services into a VContainer scope. The lead calls this from
    /// ProjectLifetimeScope with the active scenario's <see cref="TeamSetupDefinition"/>; keeping the
    /// registrations here means the composition root does not need to know the concrete team types.
    /// </summary>
    public static class TeamsRegistration
    {
        public static void Register(IContainerBuilder builder, TeamSetupDefinition setup)
        {
            builder.RegisterInstance(setup);
            builder.Register<TeamService>(Lifetime.Singleton).As<ITeamService>();
            builder.Register<TeamRelationService>(Lifetime.Singleton).As<ITeamRelationService>();
        }
    }
}
