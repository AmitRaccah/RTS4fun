#nullable enable
namespace RTSLab.Core.Logging
{
    /// <summary>
    /// The single sanctioned runtime logging seam. Domain and gameplay code depend on this,
    /// never on UnityEngine.Debug directly, so logging can be redirected or silenced in one place.
    /// For genuine failures, throw an exception instead of logging an error.
    /// </summary>
    public interface ILogService
    {
        void Info(string message);
        void Warning(string message);
        void Error(string message);
    }
}
