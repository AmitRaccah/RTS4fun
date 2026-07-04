#nullable enable
using RTSLab.Core.Gameplay;
using UnityEngine;
using UnityEngine.AI;

namespace RTSLab.Runtime.Units
{
    /// <summary>
    /// NavMesh-backed movement for a unit. Requires a baked NavMesh in the map; if the agent is not on
    /// the NavMesh, move/stop requests are logged and ignored rather than throwing.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class UnitMovement : MonoBehaviour, IMovable
    {
        private NavMeshAgent agent = null!;

        public bool IsMoving => this.agent.hasPath && this.agent.remainingDistance > this.agent.stoppingDistance;

        private void Awake()
        {
            this.agent = this.GetComponent<NavMeshAgent>();
        }

        public void MoveTo(Vector3 destination)
        {
            if (!this.agent.isOnNavMesh)
            {
                Debug.LogWarning($"{nameof(UnitMovement)} on '{this.name}' is not on a baked NavMesh; ignoring move request.", this);
                return;
            }

            this.agent.isStopped = false;
            this.agent.SetDestination(destination);
        }

        public void Stop()
        {
            if (!this.agent.isOnNavMesh)
                return;

            this.agent.isStopped = true;
            this.agent.ResetPath();
        }

        /// <summary>Sets the agent's movement speed from the unit definition.</summary>
        public void SetSpeed(float speed)
        {
            this.agent.speed = speed;
        }
    }
}
