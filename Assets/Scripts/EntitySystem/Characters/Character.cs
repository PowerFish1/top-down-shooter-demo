using Powerfish.CoreSystem;
using Powerfish.CoreSystem.CoreComponents;
using Powerfish.EntitySystem.Character.Data;
using Powerfish.StateMachineSystem;
using Powerfish.StateMachineSystem.States.Data;
using Powerfish.WeaponSystem;
using Powerfish.LevelManagement;
using UnityEngine;

namespace Powerfish.EntitySystem.Character
{
    public class Character : Entity
    {
        #region States
        public Character_AttackState AttackState { get; private set; }
        public Character_DeadState DeadState { get; private set; }
        public Character_IdleState IdleState { get; private set; }
        #endregion

        #region State Datas 
        [field: SerializeField] public D_AttackState AttackStateData { get; private set; }
        [field: SerializeField] public D_DeadState DeadStateData { get; private set; }
        [field: SerializeField] public D_IdleState IdleStateData { get; private set; }
        #endregion

        public new D_Character EntityData
        {
            get => base.EntityData as D_Character;
            protected set => base.EntityData = value;
        }

        public Weapon Weapon { get; private set; }

        public Transform NearestEnemyTarget { get; private set; }

        protected override void Awake()
        {
            base.Awake();

            Weapon = GetComponentInChildren<Weapon>();
            Weapon.SetCore(Core);

            AttackState = new Character_AttackState(this, StateMachine, AttackStateData, "attack");
            DeadState = new Character_DeadState(this, StateMachine, DeadStateData, "die");
            IdleState = new Character_IdleState(this, StateMachine, IdleStateData, "idle");
        }

        /// <summary>
        /// Nearest enemy detection within range
        /// </summary>
        public void FindNearestEnemy()
        {
            Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(transform.position, EntityData.DetectionRange, EntityData.EnemyLayer);

            float closestDistance = float.MaxValue;
            Transform closestEnemy = null;

            foreach (var enemyCollider in enemiesInRange)
            {
                // Skip inactive enemies (object pooling compatibility)
                if (!enemyCollider.gameObject.activeInHierarchy)
                    continue;

                if (enemyCollider.CompareTag("Enemy"))
                {
                    float distance = Vector2.Distance(transform.position, enemyCollider.transform.position);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestEnemy = enemyCollider.transform;
                    }
                }
            }

            NearestEnemyTarget = closestEnemy;
        }


        // ReadyState -> AttackState
        public bool IsEnemyInAttackRange()
        {
            if (NearestEnemyTarget == null || !NearestEnemyTarget.gameObject.activeInHierarchy)
                return false;

            float distance = Vector2.Distance(transform.position, NearestEnemyTarget.position);

            // Use AttackRange stat instead of EntityData.AttackRange
            float attackRange = Stats?.GetStatValue(StatType.AttackRange) ?? 1f;
            return distance <= attackRange;
        }



        // Get current attack range from stats
        public float GetAttackRange()
        {
            return Stats?.GetStatValue(StatType.AttackRange) ?? 1f;
        }


        // Nearest enemy direction for player
        public Vector2 GetDirectionToNearestEnemy()
        {
            if (NearestEnemyTarget == null || !NearestEnemyTarget.gameObject.activeInHierarchy)
                return Vector2.zero;

            return (NearestEnemyTarget.position - transform.position).normalized;
        }

        // Rotate character to face nearest enemy in range
        public void RotateTowardsNearestEnemy()
        {
            if (NearestEnemyTarget == null || !NearestEnemyTarget.gameObject.activeInHierarchy || EntityData == null)
                return;

            Vector2 directionToEnemy = GetDirectionToNearestEnemy();
            RotateTowardsDirection(directionToEnemy);
        }

        protected override void HandleDeath(Entity entity)
        {
            base.HandleDeath(entity);

            StateMachine.ChangeState(DeadState);

            // Notify LevelManager about character death
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnCharacterDeath();
            }
        }

        public override void Initialize()
        {
            base.Initialize();

            Stats.ResetAllStats();

            // Reset layer from "Dead" back to original enemy layer
            gameObject.layer = LayerMask.NameToLayer("Character");

            // Initialize state machine back to idle state
            StateMachine?.Initialize(IdleState);

            NearestEnemyTarget = null;
        }

        protected override void OnDrawGizmosSelected()
        {
            base.OnDrawGizmosSelected();

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, EntityData.DetectionRange);

            Gizmos.color = Color.red;
            // Use attack range from stats system for gizmo drawing
            float attackRange = Application.isPlaying ? GetAttackRange() :
                (EntityData?.GetStat(StatType.AttackRange)?.InitialValue ?? 1f);
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}