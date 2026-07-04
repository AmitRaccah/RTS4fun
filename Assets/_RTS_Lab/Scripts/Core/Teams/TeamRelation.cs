#nullable enable
namespace RTSLab.Core.Teams
{
    /// <summary>How one team regards another. Drives selection, targeting, and capture rules.</summary>
    public enum TeamRelation
    {
        Self,
        Ally,
        Enemy,
        Neutral,
    }
}
