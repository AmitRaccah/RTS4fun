#nullable enable
using Cysharp.Threading.Tasks;
using RTSLab.Core.Configuration;
using RTSLab.Core.Logging;
using RTSLab.Core.SceneManagement;
using UnityEngine.Scripting;
using VContainer.Unity;

namespace RTSLab.DI
{
    /// <summary>
    /// Runs once after the project container is built: loads the global scenes, then the first map.
    /// This is the whole boot flow — deliberately tiny. New global scenes or a different starting map
    /// are configured on the BootConfig asset, not here.
    /// </summary>
    public sealed class Bootstrapper : IStartable
    {
        private readonly ISceneLoader sceneLoader;
        private readonly ILogService log;
        private readonly BootConfig bootConfig;

        [Preserve]
        public Bootstrapper(ISceneLoader sceneLoader, ILogService log, BootConfig bootConfig)
        {
            this.sceneLoader = sceneLoader;
            this.log = log;
            this.bootConfig = bootConfig;
        }

        void IStartable.Start() => this.BootAsync().Forget();

        private async UniTaskVoid BootAsync()
        {
            this.log.Info("Bootstrapping: loading global scenes.");
            foreach (var scene in this.bootConfig.GlobalScenes)
                await this.sceneLoader.LoadGlobalAsync(scene);

            if (!string.IsNullOrEmpty(this.bootConfig.FirstMapScene))
            {
                this.log.Info($"Bootstrapping: loading first map '{this.bootConfig.FirstMapScene}'.");
                await this.sceneLoader.LoadMapAsync(this.bootConfig.FirstMapScene);
            }

            this.log.Info("Bootstrapping complete.");
        }
    }
}
