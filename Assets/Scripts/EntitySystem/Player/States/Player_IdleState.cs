using Powerfish.StateMachineSystem;
using Powerfish.StateMachineSystem.States;
using Powerfish.StateMachineSystem.States.Data;
using UnityEngine;

namespace Powerfish.EntitySystem._Player
{
    public class Player_IdleState : IdleState
    {
        private _Player player;

        public Player_IdleState(_Player player, StateMachine stateMachine, D_IdleState stateData, string animBoolName) : base(player, stateMachine, stateData, animBoolName)
        {
            this.player = player;
        }

        public override void Enter()
        {
            base.Enter();

            // Stop movement when entering idle
            player.Movement?.SetVelocity(Vector2.zero);
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            // Check if player has a move target
            if (player.InputHandler.HasMoveTarget)
            {
                stateMachine.ChangeState(player.MoveState);
            }
        }
    }
}
