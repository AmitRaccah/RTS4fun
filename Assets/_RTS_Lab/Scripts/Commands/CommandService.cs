#nullable enable
using System;
using RTSLab.Core.Commands;
using RTSLab.Core.Gameplay;
using RTSLab.Core.Logging;
using RTSLab.Core.Services;
using RTSLab.Core.Signals;
using RTSLab.Core.Teams;
using UnityEngine;
using UnityEngine.Scripting;

namespace RTSLab.Runtime.Commands
{
    /// <summary>
    /// Turns a context click into orders for the current selection: raycasts the click, classifies the
    /// hit (enemy unit vs. ground) via team relations, builds a single <see cref="CommandRequest"/>, and
    /// dispatches it to every selected unit's <see cref="ICommandReceiver"/>.
    /// </summary>
    public sealed class CommandService : ICommandService
    {
        private readonly ISelectionService selection;
        private readonly ICameraService camera;
        private readonly ITeamRelationService relations;
        private readonly SignalBus signalBus;
        private readonly ILogService log;

        [Preserve]
        public CommandService(
            ISelectionService selection,
            ICameraService camera,
            ITeamRelationService relations,
            SignalBus signalBus,
            ILogService log)
        {
            this.selection = selection ?? throw new ArgumentNullException(nameof(selection));
            this.camera = camera ?? throw new ArgumentNullException(nameof(camera));
            this.relations = relations ?? throw new ArgumentNullException(nameof(relations));
            this.signalBus = signalBus ?? throw new ArgumentNullException(nameof(signalBus));
            this.log = log ?? throw new ArgumentNullException(nameof(log));
        }

        public void IssueContextCommand(Vector2 screenPosition, bool queue)
        {
            var selected = this.selection.Selected;
            if (selected.Count == 0)
                return;

            TeamId controllingTeam = selected[0].Team;

            if (!this.TryBuildRequest(screenPosition, controllingTeam, queue, out CommandRequest request))
                return;

            for (int i = 0; i < selected.Count; i++)
            {
                ISelectable sel = selected[i];
                sel.Transform.GetComponent<ICommandReceiver>()?.Handle(in request);
            }

            this.signalBus.Fire(new CommandIssuedSignal(request.Type, request.Point));
        }

        private bool TryBuildRequest(Vector2 screenPosition, TeamId controllingTeam, bool queue, out CommandRequest request)
        {
            Ray ray = this.camera.ScreenPointToRay(screenPosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                ITeamMember? member = hit.collider.GetComponentInParent<ITeamMember>();
                if (member != null && this.relations.AreEnemies(controllingTeam, member.Team))
                {
                    Transform memberTransform = (member as Component) != null
                        ? ((Component)member).transform
                        : hit.collider.transform;
                    request = CommandRequest.Attack(memberTransform, queue);
                    return true;
                }
            }

            // Anything that is not an enemy under the cursor resolves to a ground move.
            if (this.camera.TryScreenPointToGround(screenPosition, out Vector3 ground))
            {
                request = CommandRequest.Move(ground, queue);
                return true;
            }

            request = default;
            return false;
        }
    }
}
