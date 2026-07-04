#nullable enable
using RTSLab.Core.Teams;
using UnityEngine;

namespace RTSLab.Core.Gameplay
{
    /// <summary>A capturable point on the map. Queried by AI (targets) and objectives (progress).</summary>
    public interface ICaptureZone
    {
        TeamId Owner { get; }
        Transform Transform { get; }
    }
}
