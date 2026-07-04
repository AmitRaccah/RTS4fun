#nullable enable
using UnityEngine;

namespace RTSLab.Core.Commands
{
    public enum CommandType
    {
        Move,
        Attack,
        Stop,
        Capture,
    }

    /// <summary>
    /// A resolved order handed to a unit's ICommandReceiver. Using a data request (rather than a
    /// concrete command object per action) keeps the command pipeline decoupled: the receiver decides
    /// how to carry out each type. Queue = true means append instead of replace (Shift-click).
    /// </summary>
    public readonly struct CommandRequest
    {
        public readonly CommandType Type;
        public readonly Vector3 Point;
        public readonly Transform? Target;
        public readonly bool Queue;

        public CommandRequest(CommandType type, Vector3 point, Transform? target, bool queue)
        {
            this.Type = type;
            this.Point = point;
            this.Target = target;
            this.Queue = queue;
        }

        public static CommandRequest Move(Vector3 point, bool queue) => new(CommandType.Move, point, null, queue);
        public static CommandRequest Attack(Transform target, bool queue) => new(CommandType.Attack, target.position, target, queue);
        public static CommandRequest Capture(Transform zone, bool queue) => new(CommandType.Capture, zone.position, zone, queue);
        public static CommandRequest StopNow() => new(CommandType.Stop, Vector3.zero, null, false);
    }
}
