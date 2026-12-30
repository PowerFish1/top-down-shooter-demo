using Powerfish.EntitySystem;
using Powerfish.StateMachineSystem.States.Data;

namespace Powerfish.StateMachineSystem.States
{
    public class ChaseState : State
    {
        protected D_ChaseState stateData;

        public ChaseState(Entity entity, StateMachine stateMachine, D_ChaseState stateData, string animBoolName) : base(entity, stateMachine, animBoolName)
        {
            this.stateData = stateData;
        }
    }
}