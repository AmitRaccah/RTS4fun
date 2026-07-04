#nullable enable
using UnityEngine;

namespace RTSLab.Runtime.Selection
{
    /// <summary>
    /// Toggles a unit's selection ring (a placeholder child GameObject). Kept as its own component so the
    /// visual can be swapped without touching selection logic. Hidden on Start.
    /// </summary>
    public sealed class SelectionRingView : MonoBehaviour
    {
        [SerializeField] private GameObject ringObject = null!;

        private void Start() => this.SetVisible(false);

        /// <summary>Shows or hides the ring. No-op if the ring object was not assigned.</summary>
        public void SetVisible(bool visible)
        {
            if (this.ringObject != null)
                this.ringObject.SetActive(visible);
        }
    }
}
