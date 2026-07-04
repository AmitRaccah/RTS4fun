#nullable enable
using RTSLab.Core.Definitions;

namespace RTSLab.Core.Signals
{
    /// <summary>Outcome of a scenario.</summary>
    public enum GameResult
    {
        Won,
        Lost,
    }

    /// <summary>Fired when a single objective's progress changes.</summary>
    public readonly struct ObjectiveProgressSignal
    {
        public readonly ObjectiveDefinition Objective;
        public readonly int Current;
        public readonly int Target;
        public readonly bool Completed;

        public ObjectiveProgressSignal(ObjectiveDefinition objective, int current, int target, bool completed)
        {
            this.Objective = objective;
            this.Current = current;
            this.Target = target;
            this.Completed = completed;
        }
    }

    /// <summary>Fired once the scenario is decided.</summary>
    public readonly struct GameEndedSignal
    {
        public readonly GameResult Result;
        public GameEndedSignal(GameResult result) => this.Result = result;
    }
}
