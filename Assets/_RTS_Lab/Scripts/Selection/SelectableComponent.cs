#nullable enable
using RTSLab.Core.Gameplay;
using RTSLab.Core.Teams;
using UnityEngine;
using VContainer;

namespace RTSLab.Runtime.Selection
{
    /// <summary>
    /// Makes a unit selectable: exposes its <see cref="Team"/> (read from a sibling <see cref="ITeamMember"/>)
    /// and drives its <see cref="SelectionRingView"/> on select/deselect. Registers itself with the
    /// <see cref="ISelectableRegistry"/> while enabled. Injection and OnEnable can arrive in either order
    /// (the unit may be instantiated-then-injected, or injected-then-enabled), so registration is guarded
    /// to run exactly once the first time both the registry is present and the object is active.
    /// </summary>
    public sealed class SelectableComponent : MonoBehaviour, ISelectable
    {
        [SerializeField] private SelectionRingView? ring;

        private ISelectableRegistry? registry;
        private ITeamMember? teamMember;
        private bool registered;
        private bool enabledActive;
        private bool warnedMissingTeam;

        /// <summary>The team this unit belongs to; falls back to <see cref="TeamId.Neutral"/> if none is found.</summary>
        public TeamId Team => this.teamMember?.Team ?? TeamId.Neutral;

        /// <summary>This unit's transform, used for screen projection and command targeting.</summary>
        public Transform Transform => this.transform;

        [Inject]
        public void Construct(ISelectableRegistry registry)
        {
            this.registry = registry;
            this.TryRegister();
        }

        private void Awake()
        {
            this.teamMember = this.GetComponent<ITeamMember>();
            if (this.teamMember == null && !this.warnedMissingTeam)
            {
                this.warnedMissingTeam = true;
                Debug.LogWarning(
                    $"{nameof(SelectableComponent)} on '{this.name}' found no sibling {nameof(ITeamMember)}; defaulting to {nameof(TeamId.Neutral)}.",
                    this);
            }
        }

        private void OnEnable()
        {
            this.enabledActive = true;
            this.TryRegister();
        }

        private void OnDisable()
        {
            this.enabledActive = false;
            if (this.registered && this.registry != null)
            {
                this.registry.Unregister(this);
                this.registered = false;
            }
        }

        /// <summary>Shows the selection ring.</summary>
        public void OnSelected() => this.ring?.SetVisible(true);

        /// <summary>Hides the selection ring.</summary>
        public void OnDeselected() => this.ring?.SetVisible(false);

        private void TryRegister()
        {
            if (this.registered || this.registry == null || !this.enabledActive)
                return;

            this.registry.Register(this);
            this.registered = true;
        }
    }
}
