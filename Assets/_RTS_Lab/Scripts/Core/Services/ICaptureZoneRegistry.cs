#nullable enable
using System.Collections.Generic;
using RTSLab.Core.Gameplay;

namespace RTSLab.Core.Services
{
    /// <summary>Tracks the live capture zones so systems can enumerate them without scene searches.</summary>
    public interface ICaptureZoneRegistry
    {
        IReadOnlyList<ICaptureZone> All { get; }
        void Register(ICaptureZone zone);
        void Unregister(ICaptureZone zone);
    }
}
