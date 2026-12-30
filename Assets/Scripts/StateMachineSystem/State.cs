using UnityEngine;
using Powerfish.CoreSystem;
using Powerfish.EntitySystem;

namespace Powerfish.StateMachineSystem
{
    public class State
    {
        protected Core core;
        protected Entity entity;
        public StateMachine stateMachine;

        private string animBoolName;

        protected bool isExitingState;
        protected bool isAnimationFinished;

        protected float startTime;

        public State(Entity entity, StateMachine stateMachine, string animBoolName)
        {
            this.entity = entity;
            this.stateMachine = stateMachine;
            this.animBoolName = animBoolName;

            core = entity.Core;
        }

        public virtual void Enter()
        {
            // Do checks first time the state activates
            DoChecks();
            entity.Animator.SetBool(animBoolName, true);
            startTime = Time.time;

            isAnimationFinished = false;
            isExitingState = false;
        }

        public virtual void Exit()
        {
            entity.Animator.SetBool(animBoolName, false);
            isExitingState = true;
        }

        public virtual void DoChecks()
        {

        }

        public virtual void LogicUpdate()
        {

        }

        public virtual void PhysicsUpdate()
        {
            DoChecks();
        }

        // Controls the animation kinda variables
        public virtual void AnimationTrigger( )
        {
        }

        // Controls the variables when the animation finishes
        public virtual void AnimationFinishTrigger()
        {
            isAnimationFinished = true;
        }
    }
}
