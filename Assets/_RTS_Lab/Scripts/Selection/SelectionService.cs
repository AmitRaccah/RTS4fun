#nullable enable
using System.Collections.Generic;
using RTSLab.Core.Gameplay;
using RTSLab.Core.Logging;
using RTSLab.Core.Services;
using RTSLab.Core.Signals;
using RTSLab.Core.Teams;
using UnityEngine;
using UnityEngine.Scripting;

namespace RTSLab.Runtime.Selection
{
    /// <summary>
    /// Holds the current selection and enforces the "only player-controlled units are selectable" rule.
    /// Doubles as the <see cref="ISelectableRegistry"/> so it can enumerate live selectables for
    /// box-selection. Every mutation fires a single <see cref="SelectionChangedSignal"/> so UI/other
    /// systems react without polling.
    /// </summary>
    public sealed class SelectionService : ISelectionService, ISelectableRegistry
    {
        private readonly ITeamService teams;
        private readonly ICameraService camera;
        private readonly SignalBus signalBus;
        private readonly ILogService log;

        private readonly List<ISelectable> selected = new();
        private readonly List<ISelectable> registry = new();

        /// <summary>Read-only view of the current selection.</summary>
        public IReadOnlyList<ISelectable> Selected => this.selected;

        /// <summary>Read-only view of every registered selectable.</summary>
        public IReadOnlyList<ISelectable> All => this.registry;

        [Preserve]
        public SelectionService(ITeamService teams, ICameraService camera, SignalBus signalBus, ILogService log)
        {
            this.teams = teams;
            this.camera = camera;
            this.signalBus = signalBus;
            this.log = log;
        }

        /// <summary>
        /// Selects a single selectable. When <paramref name="additive"/> is false the previous selection
        /// is cleared first. Only player-controlled selectables are added; a null argument therefore acts
        /// as a deselect-all when non-additive.
        /// </summary>
        public void SelectSingle(ISelectable? selectable, bool additive)
        {
            if (!additive)
                this.DeselectAll();

            if (selectable != null && this.teams.IsPlayerControlled(selectable.Team) && !this.selected.Contains(selectable))
            {
                this.selected.Add(selectable);
                selectable.OnSelected();
            }

            this.FireChanged();
        }

        /// <summary>
        /// Selects every player-controlled selectable whose world position projects into the given
        /// screen-space rectangle. When <paramref name="additive"/> is false the previous selection is
        /// cleared first. Fires a single change signal regardless of how many are matched.
        /// </summary>
        public void SelectInScreenRect(Rect screenRect, bool additive)
        {
            if (!additive)
                this.DeselectAll();

            var cam = this.camera.Camera;
            if (cam == null)
            {
                this.log.Warning($"{nameof(SelectionService)}: no camera available for {nameof(this.SelectInScreenRect)}.");
                this.FireChanged();
                return;
            }

            for (var i = 0; i < this.registry.Count; i++)
            {
                var s = this.registry[i];
                if (!this.teams.IsPlayerControlled(s.Team))
                    continue;

                // WorldToScreenPoint: origin bottom-left, z = distance in front of camera (skip z < 0 = behind).
                var screen = cam.WorldToScreenPoint(s.Transform.position);
                if (screen.z < 0f)
                    continue;

                if (screenRect.Contains(new Vector2(screen.x, screen.y)) && !this.selected.Contains(s))
                {
                    this.selected.Add(s);
                    s.OnSelected();
                }
            }

            this.FireChanged();
        }

        /// <summary>Clears the entire selection and fires the change signal.</summary>
        public void Clear()
        {
            this.DeselectAll();
            this.FireChanged();
        }

        /// <summary>Adds a selectable to the live registry (idempotent).</summary>
        public void Register(ISelectable selectable)
        {
            if (selectable != null && !this.registry.Contains(selectable))
                this.registry.Add(selectable);
        }

        /// <summary>
        /// Removes a selectable from the registry and, if it was selected, from the current selection
        /// (firing a change signal in that case so views drop the now-gone unit).
        /// </summary>
        public void Unregister(ISelectable selectable)
        {
            if (selectable == null)
                return;

            this.registry.Remove(selectable);

            if (this.selected.Remove(selectable))
                this.FireChanged();
        }

        private void DeselectAll()
        {
            for (var i = 0; i < this.selected.Count; i++)
                this.selected[i].OnDeselected();
            this.selected.Clear();
        }

        private void FireChanged()
        {
            // Fire a snapshot copy so subscribers can't mutate our backing list via the read-only view.
            var snapshot = new List<ISelectable>(this.selected);
            this.signalBus.Fire(new SelectionChangedSignal(snapshot));
        }
    }
}
