#nullable enable
using RTSLab.Core.Services;
using RTSLab.Runtime.Commands;
using RTSLab.Runtime.Pooling;
using VContainer;

namespace RTSLab.Runtime.Units
{
    /// <summary>
    /// Registers the units/movement/commands/pooling services into the project (root) scope. Called by
    /// the lead from <c>ProjectLifetimeScope.Configure</c>. All entries are session-long singletons.
    /// </summary>
    public static class UnitsRegistration
    {
        public static void Register(IContainerBuilder builder)
        {
            builder.Register<PoolService>(Lifetime.Singleton).As<IPoolService>();
            builder.Register<UnitFactory>(Lifetime.Singleton).As<IUnitFactory>();
            builder.Register<CommandService>(Lifetime.Singleton).As<ICommandService>();
        }
    }
}
