using Powerfish.EntitySystem;
using Powerfish.StateMachineSystem.States.Data;

namespace Powerfish.StateMachineSystem.States
{
    public class AttackState : State
    {
        protected bool isAttackAnimationFinished;

        protected D_AttackState stateData;

        public AttackState(Entity entity, StateMachine stateMachine, D_AttackState stateData, string animBoolName) : base(entity, stateMachine, animBoolName)
        {
            this.stateData = stateData;
        }

        public virtual void TriggerAttack()
        {
        }

        public virtual void FinishAttack()
        {
            isAttackAnimationFinished = true;
        }

        public override void AnimationTrigger()
        {
            base.AnimationTrigger();

            TriggerAttack();
        }
    }
}
