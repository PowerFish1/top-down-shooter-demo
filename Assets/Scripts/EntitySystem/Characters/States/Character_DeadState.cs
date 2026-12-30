using Powerfish.StateMachineSystem;
using Powerfish.StateMachineSystem.States;
using Powerfish.StateMachineSystem.States.Data;
using UnityEngine;

namespace Powerfish.EntitySystem.Character
{
    public class Character_DeadState : DeadState
    {
        private Character character;
        
        public Character_DeadState(Character character, StateMachine stateMachine, D_DeadState stateData, string animBoolName) : base(character, stateMachine, stateData, animBoolName)
        {
            this.character = character;
        }

        public override void Enter()
        {
            base.Enter();

            character.transform.gameObject.layer = LayerMask.NameToLayer("Dead");
            
            character.Weapon.SetCanEnterAttack(false);

            character.Movement.CanSetVelocity = false;
            character.Movement.CanSetRotation = false;
        }

        public override void AnimationFinishTrigger()
        {
            base.AnimationFinishTrigger();

            character.gameObject.SetActive(false);
        }
    }
}