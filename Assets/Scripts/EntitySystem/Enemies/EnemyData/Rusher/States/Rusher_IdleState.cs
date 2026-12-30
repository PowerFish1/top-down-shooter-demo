using Powerfish.EntitySystem.Enemy.States;
using Powerfish.StateMachineSystem;
using Powerfish.StateMachineSystem.States.Data;

namespace Powerfish.EntitySystem.Enemy.Rusher
{
    public class Rusher_IdleState : EnemyIdleState
    {
        private Rusher rusher;

        public Rusher_IdleState(Rusher rusher, StateMachine stateMachine, D_IdleState stateData, string animBoolName) : base(rusher, stateMachine, stateData, animBoolName)
        {
            this.rusher = rusher;
        }

        public override void Enter()
        {
            base.Enter();

            rusher.FindClosestCharacter();
        }

        public override void DoChecks()
        {
            base.DoChecks();

            rusher.FindClosestCharacter();
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            if (rusher.ClosestCharacterTransform != null)
            {
                stateMachine.ChangeState(rusher.ChaseState);
            }
        }
    }
}