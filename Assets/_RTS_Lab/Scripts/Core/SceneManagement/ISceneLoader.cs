#nullable enable
using Cysharp.Threading.Tasks;

namespace RTSLab.Core.SceneManagement
{
    /// <summary>
    /// Additive scene orchestration. Global scenes load once and stay; map scenes load and unload
    /// as the player moves between arenas. Callers never touch UnityEngine.SceneManagement directly.
    /// </summary>
    public interface ISceneLoader
    {
        /// <summary>Load a session-long global scene additively (idempotent).</summary>
        UniTask LoadGlobalAsync(string sceneName);

        /// <summary>Load a map scene additively; its LifetimeScope parents to the project scope.</summary>
        UniTask LoadMapAsync(string sceneName);

        /// <summary>Unload a previously loaded scene (idempotent).</summary>
        UniTask UnloadAsync(string sceneName);

        /// <summary>Load the destination map, then unload the previous one.</summary>
        UniTask TransitionMapAsync(string fromSceneName, string toSceneName);
    }
}
