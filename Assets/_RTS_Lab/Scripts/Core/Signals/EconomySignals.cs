#nullable enable
using RTSLab.Core.Teams;

namespace RTSLab.Core.Signals
{
    /// <summary>Fired whenever a team's placeholder resource balance changes.</summary>
    public readonly struct ResourcesChangedSignal
    {
        public readonly TeamId Team;
        public readonly int Amount;

        public ResourcesChangedSignal(TeamId team, int amount)
        {
            this.Team = team;
            this.Amount = amount;
        }
    }
}
