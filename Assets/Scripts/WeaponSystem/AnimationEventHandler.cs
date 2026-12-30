using System;
using UnityEngine;

namespace Powerfish.WeaponSystem
{
    /*
     * This class is used to handle events from the animation.
    */
    public class AnimationEventHandler : MonoBehaviour
    {
        public event Action OnShootAction;
        public event Action OnAttackAction;
        public event Action OnUseInput;

        public event Action OnStartMovement;
        public event Action OnStopMovement;

        public event Action OnFinish;

        private void UseInputTrigger() => OnUseInput?.Invoke();
        private void ShootActionTrigger() => OnShootAction?.Invoke();
        private void AttackActionTrigger() => OnAttackAction?.Invoke();
        private void StartMovementTrigger() => OnStartMovement?.Invoke();
        private void StopMovementTrigger() => OnStopMovement?.Invoke();
        private void AnimationFinishTrigger() => OnFinish?.Invoke();
    }
}