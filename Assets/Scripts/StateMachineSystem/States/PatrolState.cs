using Powerfish.EntitySystem;
using Powerfish.StateMachineSystem.States.Data;
using UnityEngine;

namespace Powerfish.StateMachineSystem.States
{
    public class PatrolState : State
    {
        protected float patrolTime;

        protected bool isPatrolTimeOver;
        protected bool isPlayerNearby;
        
        protected Vector2 patrolDirection;

        protected D_PatrolState stateData;

        public PatrolState(Entity entity, StateMachine stateMachine, D_PatrolState stateData, string animBoolName) : base(entity, stateMachine, animBoolName)
        {
            this.stateData = stateData;
        }

        public override void Enter()
        {
            base.Enter();

            SetRandomPatrolTime();
            SetRandomDirection();
            
            isPatrolTimeOver = false;
        }

        public override void Exit()
        {
            base.Exit();

            isPatrolTimeOver = true;
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            if (Time.time >= startTime + patrolTime)
            {
                isPatrolTimeOver = true;
            }
        }

        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();

            entity.Movement?.SetVelocity(patrolDirection * stateData.PatrolSpeed);
        }

        private void SetRandomPatrolTime()
        {
            patrolTime = Random.Range(stateData.MinPatrolTime, stateData.MaxPatrolTime);
        }

        private void SetRandomDirection()
        {
            float angle = Random.Range(0f, 2f * Mathf.PI);
            patrolDirection = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }
    }
}
