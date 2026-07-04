#nullable enable
using RTSLab.Core.Services;
using RTSLab.Runtime.AI;
using VContainer;
using VContainer.Unity;

namespace RTSLab.Runtime.Objectives
{
    /// <summary>
    /// Wires the objective tracker, unit registry, and scripted AI into a VContainer scope. The lead calls
    /// this from ProjectLifetimeScope with the scenario's <see cref="ObjectivesConfig"/>; keeping the
    /// registrations here means the composition root never names these concrete types. Each service is an
    /// entry point so VContainer drives its Initialize/Tick/Dispose lifecycle.
    /// </summary>
    public static class ObjectivesAiRegistration
    {
        public static void Register(IContainerBuilder builder, ObjectivesConfig config)
        {
            builder.RegisterInstance(config);
            builder.RegisterEntryPoint<UnitRegistry>(Lifetime.Singleton).As<IUnitRegistry>();
            builder.RegisterEntryPoint<ObjectiveService>(Lifetime.Singleton).As<IObjectiveService>();
            builder.RegisterEntryPoint<AiDirector>(Lifetime.Singleton);
        }
    }
}
