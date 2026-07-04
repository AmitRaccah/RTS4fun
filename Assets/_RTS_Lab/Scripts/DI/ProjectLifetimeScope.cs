#nullable enable
using RTSLab.Core.Configuration;
using RTSLab.Core.Definitions;
using RTSLab.Core.Logging;
using RTSLab.Core.SceneManagement;
using RTSLab.Core.Services;
using RTSLab.Core.Signals;
using RTSLab.Runtime.Camera;
using RTSLab.Runtime.Debugging;
using RTSLab.Runtime.Logging;
using RTSLab.Runtime.Objectives;
using RTSLab.Runtime.Resources;
using RTSLab.Runtime.SceneManagement;
using RTSLab.Runtime.Selection;
using RTSLab.Runtime.Teams;
using RTSLab.Runtime.Units;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace RTSLab.DI
{
    /// <summary>
    /// The root composition point. Lives on a persistent GameObject in 00_Bootstrap and registers every
    /// session-long service. This is the ONLY place that knows the concrete types behind the interfaces —
    /// non-programmers never open it; they place prefabs and fill Inspector fields. Each feature exposes a
    /// static registration helper so the root does not need to know every concrete type individually.
    ///
    /// Week-1/2 note: a single root scope holds the services, and the global camera rig lives in
    /// 00_Bootstrap so <see cref="RegisterComponentInHierarchy"/> can find it. Per-map objects (capture
    /// zones, scene-placed units) are injected by a <c>MapLifetimeScope</c> child in the map scene.
    /// </summary>
    public sealed class ProjectLifetimeScope : LifetimeScope
    {
        [Header("Boot")]
        [SerializeField] private BootConfig bootConfig = null!;

        [Header("Scenario")]
        [SerializeField] private TeamSetupDefinition teamSetup = null!;
        [SerializeField] private ObjectivesConfig objectives = new();

        [Header("Debug (dev only)")]
        [SerializeField] private DebugSpawnSettings debugSpawn = new();

        protected override void Configure(IContainerBuilder builder)
        {
            // --- Session infrastructure (Package 0) ---
            builder.RegisterComponent(this).As<LifetimeScope>();
            builder.RegisterInstance(this.bootConfig);
            builder.Register<SignalBus>(Lifetime.Singleton);
            builder.Register<UnityLogService>(Lifetime.Singleton).As<ILogService>();
            builder.Register<SceneLoaderService>(Lifetime.Singleton).As<ISceneLoader>();

            // --- Feature services (each feature owns its own registration) ---
            TeamsRegistration.Register(builder, this.teamSetup);
            UnitsRegistration.Register(builder);
            InteractionRegistration.Register(builder);
            CaptureResourcesRegistration.Register(builder);
            ObjectivesAiRegistration.Register(builder, this.objectives);

            // --- Global scene components living in 00_Bootstrap ---
            builder.RegisterComponentInHierarchy<RtsCameraController>().As<ICameraService>();

            // --- Entry points ---
            builder.RegisterInstance(this.debugSpawn);
            builder.RegisterEntryPoint<DebugSpawnService>();
            builder.RegisterEntryPoint<Bootstrapper>();
        }
    }
}
