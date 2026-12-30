using Powerfish.EntitySystem;
using Powerfish.StateMachineSystem.States.Data;

namespace Powerfish.StateMachineSystem.States
{
    public class MergeState : State
    {
        protected D_MergeState stateData;

        public MergeState(Entity entity, StateMachine stateMachine, D_MergeState stateData, string animBoolName) : base(entity, stateMachine, animBoolName)
        {
            this.stateData = stateData;
        } 
    }
}
