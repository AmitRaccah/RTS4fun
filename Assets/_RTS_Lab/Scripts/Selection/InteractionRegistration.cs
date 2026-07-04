#nullable enable
using RTSLab.Core.Services;
using RTSLab.Runtime.Input;
using VContainer;
using VContainer.Unity;

namespace RTSLab.Runtime.Selection
{
    /// <summary>
    /// One-call DI wiring for the input/selection feature set, invoked by the lead from PROJECT scope.
    /// Registers the input service (ticked entry point), the selection service (also the selectable
    /// registry) and the player input controller (subscription entry point). Does NOT register the
    /// camera — <c>RtsCameraController</c> is a scene component registered per-scene via
    /// RegisterComponentInHierarchy.
    /// </summary>
    public static class InteractionRegistration
    {
        /// <summary>Registers InputService, SelectionService and PlayerInputController into the container.</summary>
        public static void Register(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<InputService>(Lifetime.Singleton).As<IInputService>();

            builder.Register<SelectionService>(Lifetime.Singleton)
                .As<ISelectionService>()
                .As<ISelectableRegistry>();

            builder.RegisterEntryPoint<PlayerInputController>();
        }
    }
}
