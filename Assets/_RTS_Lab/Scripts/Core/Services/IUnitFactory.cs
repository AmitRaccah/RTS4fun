#nullable enable
using RTSLab.Core.Definitions;
using RTSLab.Core.Teams;
using UnityEngine;

namespace RTSLab.Core.Services
{
    /// <summary>Creates fully-wired, team-colored unit instances from a definition (via DI + pooling).</summary>
    public interface IUnitFactory
    {
        GameObject Create(UnitDefinition definition, TeamId team, Vector3 position);
    }
}
