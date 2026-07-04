#nullable enable
using RTSLab.Core.Commands;

namespace RTSLab.Core.Gameplay
{
    /// <summary>A unit's entry point for orders. The same path is used by the player and by the AI.</summary>
    public interface ICommandReceiver
    {
        void Handle(in CommandRequest request);
    }
}
