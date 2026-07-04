#nullable enable
using UnityEngine;

namespace RTSLab.Core.Definitions
{
    /// <summary>What kind of goal an objective tracks.</summary>
    public enum ObjectiveType
    {
        CaptureZones,
        DestroyEnemies,
        SpawnUnits,
        SurviveSeconds,
    }

    /// <summary>
    /// Author-facing goal for a scenario, e.g. "capture 2 zones" or "destroy 5 enemies". The objective
    /// service interprets the type against gameplay signals. Runtime progress lives in the service, not here.
    /// </summary>
    [CreateAssetMenu(menuName = "RTS Lab/Objective Definition", fileName = "Objective")]
    public sealed class ObjectiveDefinition : ScriptableObject
    {
        [SerializeField] private ObjectiveType type = ObjectiveType.CaptureZones;
        [SerializeField] private int targetCount = 1;
        [SerializeField] private float targetSeconds = 60f;
        [SerializeField, TextArea] private string description = string.Empty;

        public ObjectiveType Type => this.type;
        public int TargetCount => this.targetCount;
        public float TargetSeconds => this.targetSeconds;
        public string Description => this.description;
    }
}
