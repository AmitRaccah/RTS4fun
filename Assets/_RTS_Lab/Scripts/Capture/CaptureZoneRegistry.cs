#nullable enable
using System.Collections.Generic;
using RTSLab.Core.Gameplay;
using RTSLab.Core.Services;
using UnityEngine.Scripting;

namespace RTSLab.Runtime.Capture
{
    /// <summary>
    /// Runtime directory of every live <see cref="ICaptureZone"/>. Zones register themselves on enable and
    /// unregister on disable so AI targeting and objectives can enumerate them without scene scans.
    /// Register/Unregister are idempotent; <see cref="All"/> is a read-only view over the backing list.
    /// </summary>
    public sealed class CaptureZoneRegistry : ICaptureZoneRegistry
    {
        private readonly List<ICaptureZone> zones = new();

        /// <summary>Read-only view of every registered capture zone.</summary>
        public IReadOnlyList<ICaptureZone> All => this.zones;

        [Preserve]
        public CaptureZoneRegistry()
        {
        }

        /// <summary>Adds a zone to the registry (idempotent; ignores null and duplicates).</summary>
        public void Register(ICaptureZone zone)
        {
            if (zone != null && !this.zones.Contains(zone))
                this.zones.Add(zone);
        }

        /// <summary>Removes a zone from the registry (idempotent; ignores null).</summary>
        public void Unregister(ICaptureZone zone)
        {
            if (zone != null)
                this.zones.Remove(zone);
        }
    }
}
