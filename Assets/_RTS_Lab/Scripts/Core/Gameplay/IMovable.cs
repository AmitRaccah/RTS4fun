#nullable enable
using UnityEngine;

namespace RTSLab.Core.Gameplay
{
    /// <summary>Movement capability, typically backed by a NavMeshAgent.</summary>
    public interface IMovable
    {
        void MoveTo(Vector3 destination);
        void Stop();
        bool IsMoving { get; }
    }
}
