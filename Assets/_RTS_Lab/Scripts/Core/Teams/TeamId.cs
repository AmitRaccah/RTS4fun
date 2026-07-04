#nullable enable
using System;

namespace RTSLab.Core.Teams
{
    /// <summary>
    /// Identifies a team by index. A value type so it is cheap to pass and compare. The prototype
    /// uses four teams (Player, EnemyA, EnemyB, Neutral) but nothing here is limited to four —
    /// the count is driven by the TeamSetupDefinition, not by this struct.
    /// </summary>
    public readonly struct TeamId : IEquatable<TeamId>
    {
        public readonly int Index;

        public TeamId(int index) => this.Index = index;

        public static readonly TeamId Player = new(0);
        public static readonly TeamId EnemyA = new(1);
        public static readonly TeamId EnemyB = new(2);
        public static readonly TeamId Neutral = new(3);

        public bool Equals(TeamId other) => this.Index == other.Index;
        public override bool Equals(object? obj) => obj is TeamId other && this.Equals(other);
        public override int GetHashCode() => this.Index;
        public override string ToString() => $"Team{this.Index}";

        public static bool operator ==(TeamId a, TeamId b) => a.Index == b.Index;
        public static bool operator !=(TeamId a, TeamId b) => a.Index != b.Index;
    }
}
