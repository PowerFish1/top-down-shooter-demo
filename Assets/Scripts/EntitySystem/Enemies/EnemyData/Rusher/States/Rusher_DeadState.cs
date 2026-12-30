using Powerfish.EntitySystem.Enemy.States;
using Powerfish.StateMachineSystem;
using Powerfish.StateMachineSystem.States.Data;

namespace Powerfish.EntitySystem.Enemy.Rusher
{
    public class Rusher_DeadState : EnemyDeadState
    {
        private Rusher rusher;

        public Rusher_DeadState(Rusher rusher, StateMachine stateMachine, D_DeadState stateData, string animBoolName) : base(rusher, stateMachine, stateData, animBoolName)
        {
            this.rusher = rusher;
        }


        public override void AnimationFinishTrigger()
        {
            base.AnimationFinishTrigger();

            rusher.Death.ResetDeathState();
            rusher.StateMachine.ChangeState(rusher.IdleState);
        }
    }
}