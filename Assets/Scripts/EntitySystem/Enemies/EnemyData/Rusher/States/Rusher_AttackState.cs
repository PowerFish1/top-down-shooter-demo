using Powerfish.CombatSystem;
using Powerfish.CoreSystem.CoreComponents;
using Powerfish.EntitySystem.Enemy.States;
using Powerfish.StateMachineSystem;
using Powerfish.StateMachineSystem.States.Data;
using UnityEngine;

namespace Powerfish.EntitySystem.Enemy.Rusher
{
    public class Rusher_AttackState : EnemyAttackState
    {
        private bool isLockedTargetValid;
        private Vector2 directionToLockedTarget;

        private Rusher rusher;

        public Rusher_AttackState(Rusher rusher, StateMachine stateMachine, D_AttackState stateData, string animBoolName) : base(rusher, stateMachine, stateData, animBoolName)
        {
            this.rusher = rusher;
        }

        public override void Enter()
        {
            base.Enter();

            rusher.Animator.speed = rusher.Stats.AttackSpeed.CurrentValue;
        }

        public override void Exit()
        {
            base.Exit();

            rusher.Animator.speed = 1f;
        }

        public override void DoChecks()
        {
            base.DoChecks();

            isLockedTargetValid = rusher.IsLockedTargetValid();
            if (isLockedTargetValid)
            {
                directionToLockedTarget = rusher.GetDirectionToLockedTarget();
            }
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            // Only return to idle if the target player is dead or no longer exists
            if (isAnimationFinished || !isLockedTargetValid)
            {
                stateMachine.ChangeState(rusher.IdleState);
            }
        }

        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();

            rusher.Movement.SetVelocity(Vector2.zero);

            // Rotate towards closest player during attack
            if (rusher.LockedTargetTransform != null)
            {
                rusher.RotateTowardsDirection(directionToLockedTarget);
            }
        }

        // Attack logic using stat system
        public override void TriggerAttack()
        {
            base.TriggerAttack();
            Vector3 calculatedAttackPosition = rusher.transform.position + (Vector3)(rusher.Movement.FacingDirection * rusher.Stats.AttackRange.CurrentValue);

            // Get targets in attack radius at the calculated attack position
            Collider2D[] detectedObjects = Physics2D.OverlapCircleAll(calculatedAttackPosition, stateData.AttackRadius, rusher.EntityData.CharacterLayerMask);

            foreach (Collider2D collider in detectedObjects)
            {
                // Deal damage using stat system
                IDamageable damageable = collider.GetComponentInChildren<IDamageable>();
                if (damageable != null)
                {
                    // Get armor penetration if the stat exists, otherwise use 0
                    float armorPen = rusher.Stats.HasStat(StatType.ArmorPenetration)
                        ? rusher.Stats.ArmorPenetration.CurrentValue
                        : 0f;

                    damageable.Damage(new DamageData(rusher.Stats.Damage.CurrentValue, armorPen, rusher.gameObject));
                }

                // Apply knockback using stat system
                IKnockbackable knockbackable = collider.GetComponentInChildren<IKnockbackable>();
                if (knockbackable != null && rusher.Stats.HasStat(StatType.Knockback))
                {
                    knockbackable.Knockback(new KnockbackData(rusher.Stats.Knockback.CurrentValue, directionToLockedTarget, rusher.gameObject));
                }
            }
        }
    }
}