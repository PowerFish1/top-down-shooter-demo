using Powerfish.CoreSystem.CoreComponents;
using Powerfish.CoreSystem.StatSystem;
using Powerfish.GameManagement.ScoreManagement;
using Powerfish.StateMachineSystem;
using Powerfish.StateMachineSystem.States;
using Powerfish.StateMachineSystem.States.Data;
using Powerfish.Utilities;
using UnityEngine;

namespace Powerfish.EntitySystem.Enemy.States
{
    public class EnemyDeadState : DeadState
    {
        private Enemy enemy;

        public EnemyDeadState(Enemy enemy, StateMachine stateMachine, D_DeadState stateData, string animBoolName) : base(enemy, stateMachine, stateData, animBoolName)
        {
            this.enemy = enemy;

            objectPoolItem = enemy.GetComponent<Powerfish.ObjectPoolSystem.ObjectPoolItem>();
        }

        public override void Enter()
        {
            base.Enter();

            enemy.transform.gameObject.layer = UnityEngine.LayerMask.NameToLayer("Dead");

            // Add score when enemy dies
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScore(1);
            }
        }

        public override void Exit()
        {
            base.Exit();

            enemy.transform.gameObject.layer = UnityEngine.LayerMask.NameToLayer("Enemy");
        }

        public override void AnimationTrigger()
        {
            base.AnimationTrigger();

            // Get the character that killed this enemy
            var damageReceiver = enemy.Core.GetCoreComponent<DamageReceiver>();
            if (damageReceiver != null && damageReceiver.LastAttacker != null)
            {
                // Try to get the attacker's stats and stat feature controller
                if (damageReceiver.LastAttacker.TryGetComponentInChildren(out Stats attackerStats))
                {
                    if (damageReceiver.LastAttacker.TryGetComponentInChildren(out StatFeatureController statFeatureController))
                    {
                        // Roll for luck-based gold drop
                        if (statFeatureController.TryLuckDrop(attackerStats))
                        {
                            // Spawn gold collectable at enemy death position
                            if (SpawnerSystem.CollectableSpawner.Instance != null && SpawnerSystem.CollectableSpawner.Instance.GoldCollectablePrefab != null)
                            {
                                var goldCollectable = SpawnerSystem.CollectableSpawner.Instance.GoldCollectablePrefab.GetComponent<CollectableSystem.Collectable>();
                                if (goldCollectable != null)
                                {
                                    SpawnerSystem.CollectableSpawner.Instance.SpawnCollectable(goldCollectable, enemy.transform.position);
                                }
                            }
                        }
                    }
                }
            }
        }

        public override void AnimationFinishTrigger()
        {
            base.AnimationFinishTrigger();

            objectPoolItem.ReturnItem();
        }
    }
}