using Powerfish.StateMachineSystem.States.Data;

namespace Powerfish.StateMachineSystem.States
{
    public class ReadyState : State
    {
        protected D_ReadyState stateData;
        public ReadyState(EntitySystem.Entity entity, StateMachine stateMachine, D_ReadyState stateData, string animBoolName) : base(entity, stateMachine, animBoolName)
        {
            this.stateData = stateData;
        }
    }
}
