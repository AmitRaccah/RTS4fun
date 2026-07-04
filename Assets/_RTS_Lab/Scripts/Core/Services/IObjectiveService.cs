#nullable enable
using System.Collections.Generic;
using RTSLab.Core.Objectives;

namespace RTSLab.Core.Services
{
    /// <summary>Tracks the player's objectives for the active scenario and decides win/lose.</summary>
    public interface IObjectiveService
    {
        IReadOnlyList<ObjectiveProgress> Objectives { get; }
    }
}
