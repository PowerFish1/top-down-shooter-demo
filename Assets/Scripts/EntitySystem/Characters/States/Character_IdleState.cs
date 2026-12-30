using UnityEngine;
using Powerfish.StateMachineSystem.States;
using Powerfish.StateMachineSystem;
using Powerfish.StateMachineSystem.States.Data;

namespace Powerfish.EntitySystem.Character
{
    public class Character_IdleState : IdleState
    {
        private bool isEnemyInAttackRange;

        private Character character;
        
        public Character_IdleState(Character character, StateMachine stateMachine, D_IdleState stateData, string animBoolName) : base(character, stateMachine, stateData, animBoolName)
        {
            this.character = character;
        }

        public override void DoChecks()
        {
            base.DoChecks();

            // Only perform combat checks if character is not on bench
            if (!IsCharacterOnBench())
            {
                character.FindNearestEnemy();
                isEnemyInAttackRange = character.IsEnemyInAttackRange();
            }
            else
            {
                // Clear combat state for benched characters
                isEnemyInAttackRange = false;
            }
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            // Only allow state transitions to attack if character is not on bench
            if (!IsCharacterOnBench() && character.Weapon.CanEnterAttack && isEnemyInAttackRange)
            {
                stateMachine.ChangeState(character.AttackState);
            }
        }

        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();

            //character.Movement?.SetVelocity(Vector2.zero);

            // Only rotate towards enemies if character is not on bench
            if (!IsCharacterOnBench() && character.NearestEnemyTarget != null)
            {
                character.RotateTowardsNearestEnemy();
            }
        }

        /// <summary>
        /// Checks if the character is currently on the bench (using tag for performance)
        /// </summary>
        private bool IsCharacterOnBench()
        {
            return character.gameObject.CompareTag("BenchedCharacter");
        }  
    }
}