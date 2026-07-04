#nullable enable
namespace RTSLab.Core.Gameplay
{
    /// <summary>Damageable health. Implementations raise damage/death signals; callers just apply damage.</summary>
    public interface IHealth
    {
        int Current { get; }
        int Max { get; }
        bool IsDead { get; }
        void ApplyDamage(int amount, ITeamMember? source);
    }
}
