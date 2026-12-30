using Powerfish.EntitySystem.Enemy.States;
using Powerfish.StateMachineSystem;
using Powerfish.StateMachineSystem.States.Data;
using UnityEngine;

namespace Powerfish.EntitySystem.Enemy.Rusher
{
    public class Rusher_ChaseState : EnemyChaseState
    {
        private bool isLockedTargetValid;
        private bool isLockedTargetInAttackRange;
        private Vector2 directionToLockedTarget;

        private Rusher rusher;

        public Rusher_ChaseState(Rusher rusher, StateMachine stateMachine, D_ChaseState stateData, string animBoolName) : base(rusher, stateMachine, stateData, animBoolName)
        {
            this.rusher = rusher;
        }

        public override void Enter()
        {
            base.Enter();

            // Lock onto nearest player when entering chase state
            rusher.LockTargetToNearestCharacter();
        }

        public override void DoChecks()
        {
            base.DoChecks();

            isLockedTargetValid = rusher.IsLockedTargetValid();

            if (isLockedTargetValid)
            {
                isLockedTargetInAttackRange = rusher.CheckIsCharacterInAttackRange();
                directionToLockedTarget = rusher.GetDirectionToLockedTarget();
            }
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            // Check if locked target is still valid
            if (isLockedTargetValid)
            {
                if (isLockedTargetInAttackRange)
                {
                    stateMachine.ChangeState(rusher.AttackState);
                }
            }
            else
            {
                stateMachine.ChangeState(rusher.IdleState);
            }
        }

        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();

            rusher.RotateTowardsDirection(directionToLockedTarget);
            rusher.Movement.SetVelocity(rusher.Stats.MovementSpeed.CurrentValue * directionToLockedTarget);
        }
    }
}