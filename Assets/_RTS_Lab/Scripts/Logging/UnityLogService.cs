#nullable enable
using RTSLab.Core.Logging;
using UnityEngine;

namespace RTSLab.Runtime.Logging
{
    /// <summary>
    /// The one place UnityEngine.Debug is called at runtime. Everything else depends on ILogService,
    /// so we could redirect to a file, an on-screen overlay, or a studio logger by swapping this class.
    /// </summary>
    public sealed class UnityLogService : ILogService
    {
        public void Info(string message) => Debug.Log(message);
        public void Warning(string message) => Debug.LogWarning(message);
        public void Error(string message) => Debug.LogError(message);
    }
}
