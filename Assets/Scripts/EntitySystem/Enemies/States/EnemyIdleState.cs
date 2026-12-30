using Powerfish.StateMachineSystem;
using Powerfish.StateMachineSystem.States;
using Powerfish.StateMachineSystem.States.Data;

namespace Powerfish.EntitySystem.Enemy.States
{
    public class EnemyIdleState : IdleState
    {
        private Enemy enemy;

        public EnemyIdleState(Enemy enemy, StateMachine stateMachine, D_IdleState stateData, string animBoolName) : base(enemy, stateMachine, stateData, animBoolName)
        {
            this.enemy = enemy;
        }
    }
}