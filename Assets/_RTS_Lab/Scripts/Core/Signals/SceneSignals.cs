#nullable enable
namespace RTSLab.Core.Signals
{
    /// <summary>Fired the moment a map begins loading, before the scene is added.</summary>
    public readonly struct MapLoadStartedSignal
    {
        public readonly string SceneName;
        public MapLoadStartedSignal(string sceneName) => this.SceneName = sceneName;
    }

    /// <summary>Fired once a map scene is fully loaded and its scope has parented.</summary>
    public readonly struct MapLoadedSignal
    {
        public readonly string SceneName;
        public MapLoadedSignal(string sceneName) => this.SceneName = sceneName;
    }
}
