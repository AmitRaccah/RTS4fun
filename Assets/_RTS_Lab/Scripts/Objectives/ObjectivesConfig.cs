#nullable enable
using RTSLab.Core.Definitions;
using UnityEngine;

namespace RTSLab.Runtime.Objectives
{
    /// <summary>
    /// Inspector-authored scenario objectives. A non-programmer creates <see cref="ObjectiveDefinition"/>
    /// assets, drops them into <see cref="Objectives"/>, and sets <see cref="PlayerTeamIndex"/> to the team
    /// that must satisfy them. Lives on ProjectLifetimeScope and is registered as an instance.
    /// </summary>
    [System.Serializable]
    public sealed class ObjectivesConfig
    {
        [SerializeField] private ObjectiveDefinition[] objectives = System.Array.Empty<ObjectiveDefinition>();
        [SerializeField] private int playerTeamIndex;

        public ObjectiveDefinition[] Objectives => this.objectives;
        public int PlayerTeamIndex => this.playerTeamIndex;
    }
}
