#nullable enable
using RTSLab.Core.Definitions;
using RTSLab.Core.Gameplay;
using RTSLab.Core.Teams;
using RTSLab.Runtime.Combat;
using UnityEngine;

namespace RTSLab.Runtime.Units
{
    /// <summary>
    /// Applies a <see cref="UnitDefinition"/> and team to a unit instance. The factory calls
    /// <see cref="Initialize"/> before Start runs (setting a guard flag); scene-placed units fall back
    /// to the inspector-assigned definition and team index in <c>Start</c>.
    /// </summary>
    public sealed class UnitAuthoring : MonoBehaviour
    {
        [SerializeField] private UnitDefinition? definition;
        [SerializeField] private int teamIndex;

        private bool externallyInitialized;

        /// <summary>Configures health, movement speed and team from the definition. Idempotent-safe to call once.</summary>
        public void Initialize(UnitDefinition def, TeamId team)
        {
            this.externallyInitialized = true;

            this.GetComponent<HealthComponent>()?.SetMax(def.MaxHealth);
            this.GetComponent<UnitMovement>()?.SetSpeed(def.MoveSpeed);
            this.GetComponent<ITeamAssignable>()?.SetTeam(team);
            this.GetComponent<UnitAttack>()?.Configure(def);
        }

        private void Start()
        {
            // Scene-placed path: the factory did not run, so apply the inspector-authored definition and
            // announce the unit (factory-spawned units are announced by the factory instead).
            if (!this.externallyInitialized && this.definition != null)
            {
                this.Initialize(this.definition, new TeamId(this.teamIndex));
                this.GetComponent<UnitController>()?.Announce();
            }
        }
    }
}
