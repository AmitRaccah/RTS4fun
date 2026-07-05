#nullable enable
using RTSLab.Runtime.Capture;
using RTSLab.Runtime.Units;
using VContainer;
using VContainer.Unity;

namespace RTSLab.DI
{
    /// <summary>
    /// Per-map child scope — add one to each map scene. It parents to the ProjectLifetimeScope
    /// automatically (the scene loader wraps map loads in <c>EnqueueParent</c>), and once built it injects
    /// the scene-placed objects that depend on services — capture zones and any hand-placed units — so
    /// their <c>[Inject]</c> methods run. Factory-spawned units do NOT need this (the pool injects them at
    /// creation). Keeping injection per-map means a map's objects get their dependencies with no
    /// cross-scene Inspector reference.
    /// </summary>
    public sealed class MapLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterBuildCallback(this.InjectScenePlacedObjects);
        }

        private void InjectScenePlacedObjects(IObjectResolver resolver)
        {
            var scene = this.gameObject.scene;
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var zone in root.GetComponentsInChildren<CaptureZoneController>(includeInactive: true))
                    resolver.InjectGameObject(zone.gameObject);

                foreach (var unit in root.GetComponentsInChildren<UnitController>(includeInactive: true))
                    resolver.InjectGameObject(unit.gameObject);
            }
        }
    }
}
