#nullable enable
using UnityEngine;

namespace RTSLab.Core.Services
{
    /// <summary>
    /// Turns a context click into concrete orders for the current selection: classifies what was
    /// clicked (ground / enemy / capture zone) via team relations, then dispatches to each unit.
    /// </summary>
    public interface ICommandService
    {
        void IssueContextCommand(Vector2 screenPosition, bool queue);
    }
}
