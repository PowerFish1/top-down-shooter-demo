using Powerfish.EntitySystem;
using Powerfish.StateMachineSystem.States.Data;

namespace Powerfish.StateMachineSystem.States
{
    public class MoveState : State
    {
        protected D_MoveState stateData;

        public MoveState(Entity entity, StateMachine stateMachine, D_MoveState stateData, string animBoolName) : base(entity, stateMachine, animBoolName)
        {
            this.stateData = stateData;
        }
    }
}
