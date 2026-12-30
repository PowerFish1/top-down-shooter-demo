using Powerfish.StateMachineSystem;
using Powerfish.StateMachineSystem.States;
using Powerfish.StateMachineSystem.States.Data;

namespace Powerfish.EntitySystem.Enemy.States
{
    public class EnemyAttackState : AttackState
    {
        private Enemy enemy;

        public EnemyAttackState(Enemy enemy, StateMachine stateMachine, D_AttackState stateData, string animBoolName): base(enemy, stateMachine, stateData, animBoolName)
        {
            this.enemy = enemy;
        }
    }
}