#nullable enable
using UnityEngine;

namespace RTSLab.Core.Definitions
{
    /// <summary>
    /// Design data for a kind of unit. Author-facing. The prefab it points to is a placeholder
    /// primitive (capsule/cylinder). Runtime state (current health, current command) lives on the
    /// spawned instance's components, never on this asset.
    /// </summary>
    [CreateAssetMenu(menuName = "RTS Lab/Unit Definition", fileName = "UnitDefinition")]
    public sealed class UnitDefinition : ScriptableObject
    {
        [SerializeField] private string displayName = "Unit";
        [SerializeField] private GameObject? prefab;
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private float moveSpeed = 3.5f;

        [Header("Attack (optional)")]
        [SerializeField] private bool hasAttack;
        [SerializeField] private float attackRange = 2f;
        [SerializeField] private int attackDamage = 10;
        [SerializeField] private float attackCooldown = 1f;

        [Header("Economy (placeholder)")]
        [SerializeField] private int cost;

        public string DisplayName => this.displayName;
        public GameObject? Prefab => this.prefab;
        public int MaxHealth => this.maxHealth;
        public float MoveSpeed => this.moveSpeed;
        public bool HasAttack => this.hasAttack;
        public float AttackRange => this.attackRange;
        public int AttackDamage => this.attackDamage;
        public float AttackCooldown => this.attackCooldown;
        public int Cost => this.cost;
    }
}
