#nullable enable
using System;
using RTSLab.Core.Definitions;
using UnityEngine;

namespace RTSLab.Runtime.Debugging
{
    /// <summary>
    /// Inline settings for the dev-only <see cref="DebugSpawnService"/>, shown directly on the
    /// ProjectLifetimeScope inspector. Leave <see cref="Unit"/> empty to disable spawning entirely.
    /// </summary>
    [Serializable]
    public sealed class DebugSpawnSettings
    {
        [SerializeField] private UnitDefinition? unit;
        [SerializeField] private int teamIndex;
        [SerializeField] private int count = 5;
        [SerializeField] private float spacing = 2f;
        [SerializeField] private Vector3 origin = Vector3.zero;

        public UnitDefinition? Unit => this.unit;
        public int TeamIndex => this.teamIndex;
        public int Count => this.count;
        public float Spacing => this.spacing;
        public Vector3 Origin => this.origin;
    }
}
