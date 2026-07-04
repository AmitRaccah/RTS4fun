#nullable enable
using System.Collections.Generic;
using RTSLab.Core.Commands;
using RTSLab.Core.Gameplay;
using RTSLab.Core.Teams;
using UnityEngine;

namespace RTSLab.Core.Signals
{
    /// <summary>Fired whenever the selection set changes.</summary>
    public readonly struct SelectionChangedSignal
    {
        public readonly IReadOnlyList<ISelectable> Selected;
        public SelectionChangedSignal(IReadOnlyList<ISelectable> selected) => this.Selected = selected;
    }

    /// <summary>Fired when an order is issued to the current selection.</summary>
    public readonly struct CommandIssuedSignal
    {
        public readonly CommandType Type;
        public readonly Vector3 Point;
        public CommandIssuedSignal(CommandType type, Vector3 point)
        {
            this.Type = type;
            this.Point = point;
        }
    }

    /// <summary>Fired by the factory when a unit is spawned.</summary>
    public readonly struct UnitSpawnedSignal
    {
        public readonly GameObject Unit;
        public readonly TeamId Team;
        public UnitSpawnedSignal(GameObject unit, TeamId team)
        {
            this.Unit = unit;
            this.Team = team;
        }
    }

    /// <summary>Fired when a unit takes damage.</summary>
    public readonly struct UnitDamagedSignal
    {
        public readonly GameObject Unit;
        public readonly int Amount;
        public UnitDamagedSignal(GameObject unit, int amount)
        {
            this.Unit = unit;
            this.Amount = amount;
        }
    }

    /// <summary>Fired when a unit dies, before it is released to the pool.</summary>
    public readonly struct UnitDiedSignal
    {
        public readonly GameObject Unit;
        public readonly TeamId Team;
        public UnitDiedSignal(GameObject unit, TeamId team)
        {
            this.Unit = unit;
            this.Team = team;
        }
    }
}
