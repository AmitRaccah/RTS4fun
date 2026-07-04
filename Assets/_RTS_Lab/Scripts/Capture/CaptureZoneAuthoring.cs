#nullable enable
using UnityEngine;

namespace RTSLab.Runtime.Capture
{
    /// <summary>
    /// Author-facing data for a capture zone: which team owns it at map start, how large its trigger is,
    /// and how many seconds of uncontested presence a single team needs to flip it. Data-only — no
    /// injection and no behaviour; <see cref="CaptureZoneController"/> reads these values in Awake.
    /// Non-programmers fill these fields in the Inspector on the capture-zone prefab.
    /// </summary>
    public sealed class CaptureZoneAuthoring : MonoBehaviour
    {
        [SerializeField] private int owningTeamIndex;
        [SerializeField] private float radius = 4f;
        [SerializeField] private float captureSeconds = 3f;

        /// <summary>Index of the team that owns this zone when the map loads.</summary>
        public int OwningTeamIndex => this.owningTeamIndex;

        /// <summary>Radius of the zone's spherical trigger, in world units.</summary>
        public float Radius => this.radius;

        /// <summary>Seconds of uncontested single-team presence required to capture the zone.</summary>
        public float CaptureSeconds => this.captureSeconds;
    }
}
