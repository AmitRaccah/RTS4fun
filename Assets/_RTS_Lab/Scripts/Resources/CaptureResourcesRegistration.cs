#nullable enable
using RTSLab.Core.Services;
using RTSLab.Runtime.Capture;
using VContainer;
using VContainer.Unity;

namespace RTSLab.Runtime.Resources
{
    /// <summary>
    /// One-call DI wiring for the capture-zone and placeholder-economy feature, invoked by the lead from
    /// PROJECT scope. Registers the capture-zone registry (a plain singleton) and the resource service
    /// (an entry point so its <c>Initialize</c>/<c>Dispose</c> run for signal subscription). Does NOT
    /// register <see cref="CaptureZoneController"/> — that is a scene-placed MonoBehaviour injected per
    /// map (see the map scope), not a container service.
    /// </summary>
    public static class CaptureResourcesRegistration
    {
        /// <summary>Registers CaptureZoneRegistry and ResourceService into the container.</summary>
        public static void Register(IContainerBuilder builder)
        {
            builder.Register<CaptureZoneRegistry>(Lifetime.Singleton).As<ICaptureZoneRegistry>();
            builder.RegisterEntryPoint<ResourceService>(Lifetime.Singleton).As<IResourceService>();
        }
    }
}
