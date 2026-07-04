#nullable enable
using RTSLab.Core.Teams;

namespace RTSLab.Core.Services
{
    /// <summary>Placeholder per-team economy. No gathering — balances start from the team definition and
    /// change via capture income or spending. Emits ResourcesChangedSignal on every change.</summary>
    public interface IResourceService
    {
        int Get(TeamId team);
        void Add(TeamId team, int amount);
        bool TrySpend(TeamId team, int amount);
    }
}
