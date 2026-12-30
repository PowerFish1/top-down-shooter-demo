using Powerfish.StateMachineSystem.States.Data;
using Powerfish.CoreSystem.CoreComponents;
using UnityEngine;

namespace Powerfish.EntitySystem.Enemy.Rusher
{
    public class Rusher : Enemy
    {
        #region States
        public Rusher_AttackState AttackState { get; private set; }
        public Rusher_ChaseState ChaseState { get; private set; }
        public Rusher_DeadState DeadState { get; private set; }
        public Rusher_IdleState IdleState { get; private set; }
        #endregion

        #region State Datas
        [SerializeField] public D_ChaseState ChaseData;
        #endregion

        public Transform LockedTargetTransform { get; protected set; }

        protected override void Awake()
        {
            base.Awake();

            AttackState = new Rusher_AttackState(this, StateMachine, AttackData, "attack");
            ChaseState = new Rusher_ChaseState(this, StateMachine, ChaseData, "chase");
            DeadState = new Rusher_DeadState(this, StateMachine, DeadData, "die");
            IdleState = new Rusher_IdleState(this, StateMachine, IdleData, "idle");
        }

        protected override void Start()
        {
            base.Start();

            StateMachine?.Initialize(IdleState);
        }

        /// <summary>
        /// Lock the target to the nearest character
        /// </summary>
        public void LockTargetToNearestCharacter()
        {
            FindClosestCharacter();
            if (ClosestCharacterTransform != null)
            {
                LockedTargetTransform = ClosestCharacterTransform;
            }
        }


        /// <summary>
        /// Override to check if the locked target is within attack range
        /// </summary>
        public override bool CheckIsCharacterInAttackRange()
        {
            if (LockedTargetTransform != null)
            {
                float distance = Vector2.Distance(transform.position, LockedTargetTransform.position);
                return distance <= Stats.AttackRange.CurrentValue;
            }
            else
            {
                return false;
            }
        }


        /// <summary>
        /// Control if the locked target is still valid (not null and active in hierarchy)
        /// </summary>
        public bool IsLockedTargetValid()
        {
            return LockedTargetTransform != null && LockedTargetTransform.gameObject.activeInHierarchy;
        }


        /// <summary>
        /// Get the direction to the locked target
        /// </summary>
        public Vector2 GetDirectionToLockedTarget()
        {
            if (LockedTargetTransform == null) return Vector2.zero;
            return (LockedTargetTransform.position - transform.position).normalized;
        }

        protected override void HandleDeath(Entity entity)
        {
            base.HandleDeath(entity);

            StateMachine.ChangeState(DeadState);
        }

        public override void Initialize()
        {
            base.Initialize();

            // Reset layer from "Dead" back to original enemy layer
            transform.gameObject.layer = LayerMask.NameToLayer("Enemy");

            // Reset locked target
            LockedTargetTransform = null;
            ClosestCharacterTransform = null;
            FindClosestCharacter();
        }
    }
}