#nullable enable
using RTSLab.Core.Teams;
using UnityEngine;

namespace RTSLab.Core.Definitions
{
    /// <summary>
    /// Design data for one team. Author-facing: create via Assets → Create → RTS Lab → Team Definition.
    /// Never mutated at runtime — live values (resources, ownership) live in services, not here.
    /// </summary>
    [CreateAssetMenu(menuName = "RTS Lab/Team Definition", fileName = "TeamDefinition")]
    public sealed class TeamDefinition : ScriptableObject
    {
        [SerializeField] private int teamIndex;
        [SerializeField] private string displayName = "Team";
        [SerializeField] private Color color = Color.white;
        [SerializeField] private bool isPlayerControlled;
        [SerializeField] private int startingResources;
        [SerializeField] private Sprite? icon;

        public TeamId TeamId => new(this.teamIndex);
        public string DisplayName => this.displayName;
        public Color Color => this.color;
        public bool IsPlayerControlled => this.isPlayerControlled;
        public int StartingResources => this.startingResources;
        public Sprite? Icon => this.icon;
    }
}
