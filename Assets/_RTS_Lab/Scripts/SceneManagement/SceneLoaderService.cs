#nullable enable
using Cysharp.Threading.Tasks;
using RTSLab.Core.Logging;
using RTSLab.Core.SceneManagement;
using RTSLab.Core.Signals;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;
using VContainer.Unity;

namespace RTSLab.Runtime.SceneManagement
{
    /// <summary>
    /// Implements additive load/unload and map transitions. Map scenes are loaded inside an
    /// EnqueueParent scope so their in-scene LifetimeScope parents to the project scope — that is how
    /// a map's services see global services without any cross-scene Inspector reference.
    /// </summary>
    public sealed class SceneLoaderService : ISceneLoader
    {
        private readonly SignalBus signalBus;
        private readonly ILogService log;
        private readonly LifetimeScope rootScope;

        [Preserve]
        public SceneLoaderService(SignalBus signalBus, ILogService log, LifetimeScope rootScope)
        {
            this.signalBus = signalBus;
            this.log = log;
            this.rootScope = rootScope;
        }

        public async UniTask LoadGlobalAsync(string sceneName)
        {
            if (IsLoaded(sceneName))
                return;
            await SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive).ToUniTask();
        }

        public async UniTask LoadMapAsync(string sceneName)
        {
            this.signalBus.Fire(new MapLoadStartedSignal(sceneName));
            using (LifetimeScope.EnqueueParent(this.rootScope))
            {
                await SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive).ToUniTask();
            }
            this.signalBus.Fire(new MapLoadedSignal(sceneName));
        }

        public async UniTask UnloadAsync(string sceneName)
        {
            if (!IsLoaded(sceneName))
                return;
            await SceneManager.UnloadSceneAsync(sceneName).ToUniTask();
        }

        public async UniTask TransitionMapAsync(string fromSceneName, string toSceneName)
        {
            await this.LoadMapAsync(toSceneName);
            if (!string.IsNullOrEmpty(fromSceneName))
                await this.UnloadAsync(fromSceneName);
        }

        private static bool IsLoaded(string sceneName) => SceneManager.GetSceneByName(sceneName).isLoaded;
    }
}
