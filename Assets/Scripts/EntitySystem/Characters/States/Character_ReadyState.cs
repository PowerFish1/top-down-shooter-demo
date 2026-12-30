using Powerfish.StateMachineSystem;
using Powerfish.StateMachineSystem.States;
using Powerfish.StateMachineSystem.States.Data;

namespace Powerfish.EntitySystem.Character
{
    public class Character_ReadyState : ReadyState
    {
        private bool isEnemyInAttackRange;

        private Character character;
        public Character_ReadyState(Character character, StateMachine stateMachine, D_ReadyState stateData, string animBoolName) : base(character, stateMachine, stateData, animBoolName)
        {
            this.character = character;
        }

        public override void DoChecks()
        {
            base.DoChecks();

            character.FindNearestEnemy();
            // Auto-firing logic: switch to attack if enemy is in range
            isEnemyInAttackRange = character.IsEnemyInAttackRange();
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            if (isEnemyInAttackRange)
            {
                stateMachine.ChangeState(character.AttackState);
            }
        }

        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();

            // Rotate towards nearest enemy if one exists
            if (character.NearestEnemyTarget != null)
            {
                character.RotateTowardsNearestEnemy();
            }
        }
    }
}
