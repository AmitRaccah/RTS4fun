#nullable enable
using RTSLab.Core.Gameplay;
using RTSLab.Core.Signals;
using UnityEngine;
using VContainer;

namespace RTSLab.Runtime.Units
{
    /// <summary>
    /// Runtime health for a unit instance. Raises <see cref="UnitDamagedSignal"/> on damage and drives
    /// death through <see cref="UnitController.Kill"/>. Health resets on enable so pooled reuse starts full.
    /// </summary>
    public sealed class HealthComponent : MonoBehaviour, IHealth
    {
        [SerializeField] private int maxHealth = 100;

        private SignalBus signalBus = null!;
        private UnitController? controller;
        private int current;

        public int Current => this.current;
        public int Max => this.maxHealth;
        public bool IsDead => this.current <= 0;

        [Inject]
        public void Construct(SignalBus signalBus)
        {
            this.signalBus = signalBus;
        }

        /// <summary>Sets the maximum health and refills current. Called by authoring from the definition.</summary>
        public void SetMax(int max)
        {
            this.maxHealth = Mathf.Max(1, max);
            this.current = this.maxHealth;
        }

        public void ApplyDamage(int amount, ITeamMember? source)
        {
            if (this.IsDead || amount <= 0)
                return;

            this.current = Mathf.Max(0, this.current - amount);
            this.signalBus.Fire(new UnitDamagedSignal(this.gameObject, amount));

            if (this.current == 0)
            {
                if (this.controller == null)
                    this.controller = this.GetComponent<UnitController>();

                this.controller?.Kill();
            }
        }

        private void OnEnable()
        {
            // Restore to full so a recycled instance behaves like a fresh spawn.
            this.current = this.maxHealth;
        }
    }
}
