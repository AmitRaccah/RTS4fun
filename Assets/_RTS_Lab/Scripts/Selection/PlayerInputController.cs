#nullable enable
using System;
using RTSLab.Core.Gameplay;
using RTSLab.Core.Logging;
using RTSLab.Core.Services;
using UnityEngine;
using UnityEngine.Scripting;
using VContainer.Unity;

namespace RTSLab.Runtime.Selection
{
    /// <summary>
    /// The glue between raw input intents and gameplay: subscribes to <see cref="IInputService"/> and
    /// translates each event into selection or command calls. Left-click raycasts for a unit and selects
    /// it (or clears on empty ground); box-select selects within the rect; right-click issues a context
    /// command; Escape clears. A plain entry point — subscribes in Initialize, unsubscribes in Dispose.
    /// </summary>
    public sealed class PlayerInputController : IInitializable, IDisposable
    {
        private readonly IInputService input;
        private readonly ISelectionService selection;
        private readonly ICommandService command;
        private readonly ICameraService camera;
        private readonly ILogService log;

        [Preserve]
        public PlayerInputController(
            IInputService input,
            ISelectionService selection,
            ICommandService command,
            ICameraService camera,
            ILogService log)
        {
            this.input = input;
            this.selection = selection;
            this.command = command;
            this.camera = camera;
            this.log = log;
        }

        public void Initialize()
        {
            this.input.SelectClicked += this.OnSelectClicked;
            this.input.BoxSelected += this.OnBoxSelected;
            this.input.ContextClicked += this.OnContextClicked;
            this.input.ClearRequested += this.OnClearRequested;
        }

        public void Dispose()
        {
            this.input.SelectClicked -= this.OnSelectClicked;
            this.input.BoxSelected -= this.OnBoxSelected;
            this.input.ContextClicked -= this.OnContextClicked;
            this.input.ClearRequested -= this.OnClearRequested;
        }

        private void OnSelectClicked(Vector2 screenPosition)
        {
            var ray = this.camera.ScreenPointToRay(screenPosition);
            if (Physics.Raycast(ray, out var hit))
            {
                var selectable = hit.collider.GetComponentInParent<ISelectable>();
                this.selection.SelectSingle(selectable, false);
            }
            else
            {
                this.selection.SelectSingle(null, false);
            }
        }

        private void OnBoxSelected(Rect screenRect) => this.selection.SelectInScreenRect(screenRect, false);

        private void OnContextClicked(Vector2 screenPosition, bool queue) =>
            this.command.IssueContextCommand(screenPosition, queue);

        private void OnClearRequested() => this.selection.Clear();
    }
}
