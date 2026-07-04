#nullable enable
using System;
using System.Collections.Generic;
using RTSLab.Core.Commands;
using RTSLab.Core.Definitions;
using RTSLab.Core.Gameplay;
using RTSLab.Core.Logging;
using RTSLab.Core.Services;
using RTSLab.Core.Teams;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace RTSLab.Runtime.AI
{
    /// <summary>
    /// A deliberately simple scripted opponent. On a throttled interval it walks every non-player team's
    /// units and, for each, either attacks the nearest enemy in range or (when idle) moves to capture the
    /// nearest zone it does not already own. Orders go through the same <see cref="ICommandReceiver"/>
    /// pipeline the player uses, so there is no camera or input dependency and it runs headless. No pathing
    /// or combat logic lives here — it only issues world-space commands.
    /// </summary>
    public sealed class AiDirector : ITickable
    {
        private const float ReissueInterval = 1.5f;
        private const float AttackSeekRange = 8f;

        private readonly ITeamService teams;
        private readonly ITeamRelationService relations;
        private readonly IUnitRegistry units;
        private readonly ICaptureZoneRegistry zones;
        private readonly ILogService log;

        private float sinceLastPass;

        [UnityEngine.Scripting.Preserve]
        public AiDirector(
            ITeamService teams,
            ITeamRelationService relations,
            IUnitRegistry units,
            ICaptureZoneRegistry zones,
            ILogService log)
        {
            this.teams = teams ?? throw new ArgumentNullException(nameof(teams));
            this.relations = relations ?? throw new ArgumentNullException(nameof(relations));
            this.units = units ?? throw new ArgumentNullException(nameof(units));
            this.zones = zones ?? throw new ArgumentNullException(nameof(zones));
            this.log = log ?? throw new ArgumentNullException(nameof(log));
        }

        void ITickable.Tick()
        {
            this.sinceLastPass += Time.deltaTime;
            if (this.sinceLastPass < ReissueInterval)
                return;

            this.sinceLastPass = 0f;

            IReadOnlyList<TeamDefinition> allTeams = this.teams.Teams;
            for (int t = 0; t < allTeams.Count; t++)
            {
                TeamDefinition team = allTeams[t];
                if (team == null)
                    continue;

                TeamId teamId = team.TeamId;
                if (this.teams.IsPlayerControlled(teamId))
                    continue;

                this.CommandTeam(teamId);
            }
        }

        private void CommandTeam(TeamId teamId)
        {
            IReadOnlyList<GameObject> owned = this.units.UnitsOf(teamId);
            for (int i = 0; i < owned.Count; i++)
            {
                GameObject unit = owned[i];
                if (unit == null || !unit.activeInHierarchy)
                    continue;

                ICommandReceiver? receiver = unit.GetComponent<ICommandReceiver>();
                if (receiver == null)
                    continue;

                Transform? enemy = this.FindNearestEnemy(teamId, unit.transform.position);
                if (enemy != null)
                {
                    receiver.Handle(CommandRequest.Attack(enemy, false));
                    continue;
                }

                IMovable? movable = unit.GetComponent<IMovable>();
                if (movable != null && movable.IsMoving)
                    continue;

                Transform? zone = this.FindNearestCaptureTarget(teamId, unit.transform.position);
                if (zone != null)
                    receiver.Handle(CommandRequest.Capture(zone, false));
            }
        }

        private Transform? FindNearestEnemy(TeamId teamId, Vector3 from)
        {
            Transform? nearest = null;
            float bestSqr = AttackSeekRange * AttackSeekRange;

            IReadOnlyList<GameObject> candidates = this.units.All;
            for (int i = 0; i < candidates.Count; i++)
            {
                GameObject candidate = candidates[i];
                if (candidate == null || !candidate.activeInHierarchy)
                    continue;

                ITeamMember? member = candidate.GetComponent<ITeamMember>();
                if (member == null || !this.relations.AreEnemies(teamId, member.Team))
                    continue;

                float sqr = (candidate.transform.position - from).sqrMagnitude;
                if (sqr <= bestSqr)
                {
                    bestSqr = sqr;
                    nearest = candidate.transform;
                }
            }

            return nearest;
        }

        private Transform? FindNearestCaptureTarget(TeamId teamId, Vector3 from)
        {
            Transform? nearest = null;
            float bestSqr = float.MaxValue;

            IReadOnlyList<ICaptureZone> candidates = this.zones.All;
            for (int i = 0; i < candidates.Count; i++)
            {
                ICaptureZone zone = candidates[i];
                if (zone == null || zone.Owner == teamId)
                    continue;

                Transform? transform = zone.Transform;
                if (transform == null)
                    continue;

                float sqr = (transform.position - from).sqrMagnitude;
                if (sqr < bestSqr)
                {
                    bestSqr = sqr;
                    nearest = transform;
                }
            }

            return nearest;
        }
    }
}
