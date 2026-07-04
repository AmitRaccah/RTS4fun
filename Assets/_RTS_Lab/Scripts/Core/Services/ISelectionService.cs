#nullable enable
using System.Collections.Generic;
using RTSLab.Core.Gameplay;
using UnityEngine;

namespace RTSLab.Core.Services
{
    /// <summary>Holds the current selection and enforces the "only controllable-team units" rule.</summary>
    public interface ISelectionService
    {
        IReadOnlyList<ISelectable> Selected { get; }
        void SelectSingle(ISelectable? selectable, bool additive);
        void SelectInScreenRect(Rect screenRect, bool additive);
        void Clear();
    }
}
