using Powerfish.CoreSystem;
using Powerfish.EntitySystem;
using Powerfish.StateMachineSystem.States.Data;
using UnityEngine;

namespace Powerfish.StateMachineSystem.States
{
    public class IdleState : State
    {
        protected bool isPlayerNearby;
        protected bool isIdleTimeOver;

        protected float idleTime;

        protected D_IdleState stateData;

        public IdleState(Entity entity, StateMachine stateMachine, D_IdleState stateData, string animBoolName) : base(entity, stateMachine, animBoolName)
        {
            this.stateData = stateData;
        }
    }
}