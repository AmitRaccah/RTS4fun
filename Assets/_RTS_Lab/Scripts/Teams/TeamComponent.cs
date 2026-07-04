#nullable enable
using System;
using RTSLab.Core.Gameplay;
using RTSLab.Core.Teams;
using UnityEngine;

namespace RTSLab.Runtime.Teams
{
    /// <summary>
    /// Data-only marker that binds a GameObject to a team. Holds nothing but the team index (authored
    /// in the Inspector or assigned by a factory) and raises <see cref="TeamChanged"/> so visuals and
    /// systems can react. No injection — this is the pinned contract other features depend on.
    /// </summary>
    public sealed class TeamComponent : MonoBehaviour, ITeamMember, ITeamAssignable
    {
        [SerializeField] private int teamIndex;

        /// <summary>The team this GameObject currently belongs to.</summary>
        public TeamId Team => new TeamId(this.teamIndex);

        /// <summary>Raised whenever the team changes, carrying the new team.</summary>
        public event Action<TeamId>? TeamChanged;

        public void SetTeam(TeamId team)
        {
            this.teamIndex = team.Index;
            this.TeamChanged?.Invoke(team);
        }
    }
}
