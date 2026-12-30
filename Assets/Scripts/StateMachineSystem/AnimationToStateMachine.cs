using Powerfish.StateMachineSystem.States;
using UnityEngine;

namespace Powerfish.StateMachineSystem
{
    public class AnimationToStateMachine : MonoBehaviour
    {
        public AttackState attackState;

        private void TriggerAttack()
        {
            attackState.TriggerAttack();
        }

        private void FinishAttack()
        {
            attackState.FinishAttack();
        }
    }
}
