using Powerfish.EntitySystem.Character.Data;
using Powerfish.StateMachineSystem;
using Powerfish.StateMachineSystem.States;
using Powerfish.StateMachineSystem.States.Data;
using System;
using UnityEngine;

namespace Powerfish.EntitySystem.Character
{
    public class Character_AttackState : AttackState
    {
        private Transform lockedTarget;

        private Character character;
        public event Action OnCharacterAttack;
        
        public Character_AttackState(Character character, StateMachine stateMachine, D_AttackState stateData, string animBoolName) : base(character, stateMachine, stateData, animBoolName)
        {
            this.character = character;
        }

        public override void Enter()
        {
            base.Enter();

            // Lock the target at the start of attack - validate it's active
            if (character.NearestEnemyTarget != null && character.NearestEnemyTarget.gameObject.activeInHierarchy)
            {
                lockedTarget = character.NearestEnemyTarget;
            }
            else
            {
                // Current nearest target is inactive, find a new one
                character.FindNearestEnemy();
                lockedTarget = character.NearestEnemyTarget;
            }

            // Always use weapon when entering attack state
            character.Weapon.Enter();
            OnCharacterAttack?.Invoke();
        }

        public override void Exit()
        {
            base.Exit();

            character.Weapon.Exit();
            
            // Clear locked target when exiting
            lockedTarget = null;
        }

        public override void DoChecks()
        {
            base.DoChecks();

            // Check if locked target is still valid (active in hierarchy)
            if (lockedTarget != null && !lockedTarget.gameObject.activeInHierarchy)
            {
                // Current locked target became inactive, find new target
                character.FindNearestEnemy();

                // Re-lock to new nearest enemy if one is available
                if (character.NearestEnemyTarget != null)
                {
                    lockedTarget = character.NearestEnemyTarget;
                }
                else
                {
                    // No active enemies found, clear locked target
                    lockedTarget = null;
                }
            }
            else if (lockedTarget == null)
            {
                // No locked target, try to find one
                character.FindNearestEnemy();
                lockedTarget = character.NearestEnemyTarget;
            }
            // If locked target is still valid, keep using it (don't search for new ones)
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            // Exit attack state immediately if no valid locked target is available
            if (lockedTarget == null)
            {
                stateMachine.ChangeState(character.IdleState);
                return;
            }

            // Only change to idle when attack animation finishes (normal completion)
            if (!character.Weapon.IsAttacking)
            {
                stateMachine.ChangeState(character.IdleState);
            }
        }
        
        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();

            entity.Movement?.SetVelocity(Vector2.zero);

            // Rotate towards locked target during attack
            if (lockedTarget != null && lockedTarget.gameObject.activeInHierarchy)
            {
                Vector2 directionToTarget = (lockedTarget.position - character.transform.position).normalized;
                character.RotateTowardsDirection(directionToTarget);
            }
        }
    }
}