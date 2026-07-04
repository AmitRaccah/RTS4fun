#nullable enable
using RTSLab.Core.Commands;
using RTSLab.Core.Gameplay;
using RTSLab.Runtime.Combat;
using UnityEngine;

namespace RTSLab.Runtime.Units
{
    /// <summary>
    /// A unit's entry point for orders. Translates a <see cref="CommandRequest"/> into movement or an
    /// attack target. When the unit has a <see cref="UnitAttack"/>, an Attack order hands it the target
    /// (approach + fire is driven by that component); otherwise it falls back to approach-only movement.
    /// Move/Capture/Stop clear any active target first. Queueing is a future concern and the request's
    /// <c>Queue</c> flag is ignored.
    /// </summary>
    public sealed class UnitCommandReceiver : MonoBehaviour, ICommandReceiver
    {
        private IMovable movable = null!;
        private UnitAttack? unitAttack;

        private void Awake()
        {
            this.movable = this.GetComponent<IMovable>();
            this.unitAttack = this.GetComponent<UnitAttack>();
        }

        public void Handle(in CommandRequest request)
        {
            switch (request.Type)
            {
                case CommandType.Move:
                case CommandType.Capture:
                    this.unitAttack?.SetTarget(null);
                    this.movable.MoveTo(request.Point);
                    break;

                case CommandType.Attack:
                    if (this.unitAttack != null)
                        this.unitAttack.SetTarget(request.Target);
                    else
                        // No attack capability: approach the target instead.
                        this.movable.MoveTo(request.Target != null ? request.Target.position : request.Point);
                    break;

                case CommandType.Stop:
                    this.unitAttack?.SetTarget(null);
                    this.movable.Stop();
                    break;
            }
        }
    }
}
