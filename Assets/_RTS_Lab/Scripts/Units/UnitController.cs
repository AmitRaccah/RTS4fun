#nullable enable
using RTSLab.Core.Gameplay;
using RTSLab.Core.Services;
using RTSLab.Core.Signals;
using RTSLab.Core.Teams;
using UnityEngine;
using VContainer;

namespace RTSLab.Runtime.Units
{
    /// <summary>
    /// Thin per-unit coordinator. Owns only the death path: it announces the unit's death and returns
    /// the instance to the pool. All other behaviour lives on dedicated components.
    /// </summary>
    public sealed class UnitController : MonoBehaviour
    {
        private ITeamMember teamMember = null!;
        private IPoolService pool = null!;
        private SignalBus signalBus = null!;

        [Inject]
        public void Construct(IPoolService pool, SignalBus signalBus)
        {
            this.pool = pool;
            this.signalBus = signalBus;
        }

        private void Awake()
        {
            this.teamMember = this.GetComponent<ITeamMember>();
        }

        /// <summary>Announces death and releases the unit back to the pool for reuse.</summary>
        public void Kill()
        {
            TeamId team = this.teamMember != null ? this.teamMember.Team : TeamId.Neutral;
            this.signalBus.Fire(new UnitDiedSignal(this.gameObject, team));
            this.pool.Release(this.gameObject);
        }

        /// <summary>
        /// Fires the spawn signal so the unit registry, objectives and AI start tracking this unit. Called
        /// by scene-placed units after they self-initialize; factory-spawned units are announced by the
        /// factory (which already knows their team).
        /// </summary>
        public void Announce()
        {
            TeamId team = this.teamMember != null ? this.teamMember.Team : TeamId.Neutral;
            this.signalBus.Fire(new UnitSpawnedSignal(this.gameObject, team));
        }
    }
}
