#nullable enable
using RTSLab.Core.Definitions;
using RTSLab.Core.Gameplay;
using RTSLab.Core.Teams;
using UnityEngine;
using VContainer;

namespace RTSLab.Runtime.Combat
{
    /// <summary>
    /// Per-unit attack behaviour. Holds a single target and, each frame, approaches it via the unit's
    /// <see cref="IMovable"/> until within <see cref="Range"/>, then applies damage on cooldown. Target
    /// validity (enemy relation, alive) is re-checked every frame and the target is cleared when invalid.
    /// Configured from a <see cref="UnitDefinition"/>; a no-attack definition leaves the component disabled.
    /// </summary>
    public sealed class UnitAttack : MonoBehaviour, IAttacker
    {
        private float range;
        private int damage;
        private float cooldown;
        private bool attackEnabled;

        private ITeamRelationService relations = null!;
        private IMovable movable = null!;
        private ITeamMember selfMember = null!;

        private Transform? targetTransform;
        private IHealth? targetHealth;
        private ITeamMember? targetMember;

        private float nextAttackTime;

        public float Range => this.range;

        public bool CanAttack => Time.time >= this.nextAttackTime;

        [Inject]
        public void Construct(ITeamRelationService relations)
        {
            this.relations = relations;
        }

        private void Awake()
        {
            this.movable = this.GetComponent<IMovable>();
            this.selfMember = this.GetComponent<ITeamMember>();
        }

        /// <summary>Applies attack stats from the definition; no-ops attack behaviour when <c>HasAttack</c> is false.</summary>
        public void Configure(UnitDefinition def)
        {
            this.range = def.AttackRange;
            this.damage = def.AttackDamage;
            this.cooldown = def.AttackCooldown;
            this.attackEnabled = def.HasAttack;
        }

        /// <summary>Sets (or clears when null) the current attack target, resolving its health/team from the hierarchy.</summary>
        public void SetTarget(Transform? target)
        {
            this.targetTransform = target;

            if (target == null)
            {
                this.targetHealth = null;
                this.targetMember = null;
                return;
            }

            this.targetHealth = target.GetComponentInParent<IHealth>();
            this.targetMember = target.GetComponentInParent<ITeamMember>();
        }

        public void Attack(IHealth target)
        {
            target.ApplyDamage(this.damage, this.selfMember);
            this.nextAttackTime = Time.time + this.cooldown;
        }

        private void Update()
        {
            if (!this.attackEnabled || this.targetTransform == null)
                return;

            if (this.targetHealth == null || this.targetHealth.IsDead)
            {
                this.SetTarget(null);
                return;
            }

            if (this.targetMember == null || !this.relations.AreEnemies(this.selfMember.Team, this.targetMember.Team))
            {
                this.SetTarget(null);
                return;
            }

            float distance = Vector3.Distance(this.transform.position, this.targetTransform.position);
            if (distance <= this.range)
            {
                this.movable.Stop();
                if (this.CanAttack)
                    this.Attack(this.targetHealth);
            }
            else
            {
                this.movable.MoveTo(this.targetTransform.position);
            }
        }
    }
}
