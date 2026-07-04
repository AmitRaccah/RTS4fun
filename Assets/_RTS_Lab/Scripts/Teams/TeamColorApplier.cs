#nullable enable
using RTSLab.Core.Teams;
using UnityEngine;
using VContainer;

namespace RTSLab.Runtime.Teams
{
    /// <summary>
    /// Tints the placeholder renderers to their team color whenever the sibling
    /// <see cref="TeamComponent"/> changes team. Uses a shared static
    /// <see cref="MaterialPropertyBlock"/> so no material is ever instantiated or mutated.
    /// Robust to method injection and <c>OnEnable</c> arriving in any order: the color is (re)applied
    /// as soon as both the service is injected and the component is enabled.
    /// </summary>
    public sealed class TeamColorApplier : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static MaterialPropertyBlock? sharedBlock;

        [SerializeField] private Renderer[] renderers = System.Array.Empty<Renderer>();

        private ITeamService? teamService;
        private TeamComponent? teamComponent;
        private bool subscribed;

        [Inject]
        public void Construct(ITeamService teamService)
        {
            this.teamService = teamService;
            this.TryApplyCurrent();
        }

        private void Awake()
        {
            if (this.renderers == null || this.renderers.Length == 0)
                this.renderers = this.GetComponentsInChildren<Renderer>();

            this.teamComponent = this.GetComponent<TeamComponent>();
        }

        private void OnEnable()
        {
            if (this.teamComponent != null && !this.subscribed)
            {
                this.teamComponent.TeamChanged += this.ApplyColor;
                this.subscribed = true;
            }

            this.TryApplyCurrent();
        }

        private void OnDisable()
        {
            if (this.teamComponent != null && this.subscribed)
            {
                this.teamComponent.TeamChanged -= this.ApplyColor;
                this.subscribed = false;
            }
        }

        /// <summary>
        /// Applies the team color if the service is available; otherwise this is a no-op — the color
        /// is applied once injection completes (see <see cref="Construct"/>).
        /// </summary>
        public void ApplyColor(TeamId team)
        {
            if (this.teamService == null)
                return;

            Color color = this.teamService.GetDefinition(team).Color;

            sharedBlock ??= new MaterialPropertyBlock();

            for (int i = 0; i < this.renderers.Length; i++)
            {
                Renderer renderer = this.renderers[i];
                if (renderer == null)
                    continue;

                renderer.GetPropertyBlock(sharedBlock);
                sharedBlock.SetColor(BaseColorId, color);
                renderer.SetPropertyBlock(sharedBlock);
            }
        }

        private void TryApplyCurrent()
        {
            if (this.teamService == null || this.teamComponent == null)
                return;

            this.ApplyColor(this.teamComponent.Team);
        }
    }
}
