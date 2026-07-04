#nullable enable
using RTSLab.Core.Teams;
using UnityEngine;

namespace RTSLab.Core.Gameplay
{
    /// <summary>Something the player can select. Selection rules use Team; visuals react to Select/Deselect.</summary>
    public interface ISelectable
    {
        TeamId Team { get; }
        Transform Transform { get; }
        void OnSelected();
        void OnDeselected();
    }
}
