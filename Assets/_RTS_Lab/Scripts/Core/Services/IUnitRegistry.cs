#nullable enable
using System.Collections.Generic;
using RTSLab.Core.Teams;
using UnityEngine;

namespace RTSLab.Core.Services
{
    /// <summary>Tracks live units by team (maintained from spawn/death signals) for AI and queries.</summary>
    public interface IUnitRegistry
    {
        IReadOnlyList<GameObject> All { get; }
        IReadOnlyList<GameObject> UnitsOf(TeamId team);
    }
}
