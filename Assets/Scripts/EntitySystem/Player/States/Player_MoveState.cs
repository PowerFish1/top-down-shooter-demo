using Powerfish.StateMachineSystem;
using Powerfish.StateMachineSystem.States;
using Powerfish.StateMachineSystem.States.Data;
using UnityEngine;

namespace Powerfish.EntitySystem._Player
{
    public class Player_MoveState : MoveState
    {
        private _Player player;
        private CoreSystem.CoreComponents.Movement movement;
        private float stoppingDistance = 0.5f;

        public Player_MoveState(_Player player, StateMachine stateMachine, D_MoveState stateData, string animBoolName) : base(player, stateMachine, stateData, animBoolName)
        {
            this.player = player;
        }

        public override void Enter()
        {
            base.Enter();

            movement = core.GetCoreComponent<CoreSystem.CoreComponents.Movement>();

            // Subscribe to stop order
            player.InputHandler.OnStopOrder += HandleStopOrder;
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            if (!player.InputHandler.HasMoveTarget)
            {
                stateMachine.ChangeState(player.IdleState);
                return;
            }

            Vector2 currentPosition = player.transform.position;
            Vector2 targetPosition = player.InputHandler.TargetMovePosition;

            // Check if reached target
            float distanceToTarget = Vector2.Distance(currentPosition, targetPosition);

            // Calculate dynamic stopping distance based on velocity
            float velocityMagnitude = stateData.MovementVelocity * Time.deltaTime;
            float dynamicStoppingDistance = Mathf.Max(stoppingDistance, velocityMagnitude * 2f);

            if (distanceToTarget <= dynamicStoppingDistance)
            {
                player.InputHandler.ClearMoveTarget();
                stateMachine.ChangeState(player.IdleState);
                return;
            }

            // Move towards target
            Vector2 direction = (targetPosition - currentPosition).normalized;
            movement?.SetVelocity(stateData.MovementVelocity, direction);

            // Rotate player towards movement direction
            player.RotateTowardsDirection(direction);
        }

        public override void Exit()
        {
            base.Exit();

            player.Movement?.SetVelocity(Vector2.zero);

            // Unsubscribe from stop order
            player.InputHandler.OnStopOrder -= HandleStopOrder;
        }

        private void HandleStopOrder()
        {
            // Clear move target and transition to idle immediately
            player.InputHandler.ClearMoveTarget();
            stateMachine.ChangeState(player.IdleState);
        }
    }
}
