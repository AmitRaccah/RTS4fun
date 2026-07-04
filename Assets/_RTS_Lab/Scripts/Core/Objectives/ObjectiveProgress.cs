#nullable enable
using RTSLab.Core.Definitions;

namespace RTSLab.Core.Objectives
{
    /// <summary>Immutable snapshot of one objective's live progress, for UI and queries.</summary>
    public readonly struct ObjectiveProgress
    {
        public readonly ObjectiveDefinition Definition;
        public readonly int Current;
        public readonly int Target;
        public readonly bool Completed;

        public ObjectiveProgress(ObjectiveDefinition definition, int current, int target, bool completed)
        {
            this.Definition = definition;
            this.Current = current;
            this.Target = target;
            this.Completed = completed;
        }
    }
}
