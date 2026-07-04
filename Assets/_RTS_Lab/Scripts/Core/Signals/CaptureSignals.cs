#nullable enable
using RTSLab.Core.Teams;
using UnityEngine;

namespace RTSLab.Core.Signals
{
    /// <summary>Fired as a capture zone's progress changes toward a new owner (0..1).</summary>
    public readonly struct ZoneCaptureProgressSignal
    {
        public readonly Transform Zone;
        public readonly TeamId CapturingTeam;
        public readonly float Progress;

        public ZoneCaptureProgressSignal(Transform zone, TeamId capturingTeam, float progress)
        {
            this.Zone = zone;
            this.CapturingTeam = capturingTeam;
            this.Progress = progress;
        }
    }

    /// <summary>Fired the moment a capture zone changes ownership.</summary>
    public readonly struct ZoneCapturedSignal
    {
        public readonly Transform Zone;
        public readonly TeamId NewOwner;
        public readonly TeamId PreviousOwner;

        public ZoneCapturedSignal(Transform zone, TeamId newOwner, TeamId previousOwner)
        {
            this.Zone = zone;
            this.NewOwner = newOwner;
            this.PreviousOwner = previousOwner;
        }
    }
}
