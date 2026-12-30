using Powerfish.EntitySystem;
using Powerfish.ObjectPoolSystem;
using Powerfish.StateMachineSystem.States.Data;

namespace Powerfish.StateMachineSystem.States
{
    public class DeadState : State
    {
        protected D_DeadState stateData;
        protected ObjectPoolItem objectPoolItem;

        protected bool isDead;

        public DeadState(Entity entity, StateMachine stateMachine, D_DeadState stateData, string animBoolName) : base(entity, stateMachine, animBoolName)
        {
            this.stateData = stateData;
        }

        public override void Enter()
        {
            base.Enter();

            isDead = true;
        }
    }
}
