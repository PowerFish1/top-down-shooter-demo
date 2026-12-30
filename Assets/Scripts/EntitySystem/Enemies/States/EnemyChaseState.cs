using Powerfish.StateMachineSystem;
using Powerfish.StateMachineSystem.States;
using Powerfish.StateMachineSystem.States.Data;

namespace Powerfish.EntitySystem.Enemy.States
{
    public class EnemyChaseState : ChaseState
    {
        private Enemy enemy;

        public EnemyChaseState(Enemy enemy, StateMachine stateMachine, D_ChaseState stateData, string animBoolName) : base(enemy, stateMachine, stateData, animBoolName)
        {
            this.enemy = enemy;
        }
    }
}