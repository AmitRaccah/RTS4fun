#nullable enable
using System.Collections.Generic;
using RTSLab.Core.Gameplay;

namespace RTSLab.Runtime.Selection
{
    /// <summary>
    /// Runtime-side directory of every live <see cref="ISelectable"/>. Selectables register themselves on
    /// enable and unregister on disable so box-selection can enumerate candidates without scene scans.
    /// </summary>
    public interface ISelectableRegistry
    {
        void Register(ISelectable selectable);
        void Unregister(ISelectable selectable);
        IReadOnlyList<ISelectable> All { get; }
    }
}
