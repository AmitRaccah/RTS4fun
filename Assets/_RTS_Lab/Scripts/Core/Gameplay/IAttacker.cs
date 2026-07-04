#nullable enable
namespace RTSLab.Core.Gameplay
{
    /// <summary>Optional attack capability. Target validity (team relation) is checked by the caller.</summary>
    public interface IAttacker
    {
        float Range { get; }
        bool CanAttack { get; }
        void Attack(IHealth target);
    }
}
