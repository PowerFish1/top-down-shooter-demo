using Powerfish.CoreSystem.CoreComponents;
using Powerfish.EntitySystem.Character;
using Powerfish.EntitySystem.Enemy;
using Powerfish.GameManagement.Placement;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.UnlockingSystem.Conditions
{
    public class SurvivorUnlocker : UnlockCondition
    {
        private const int requiredKillCount = 50;

        // Track total kills by ALL Survivors (cumulative)
        [SerializeField] private int totalSurvivorKills = 0;

        // Track which enemies we've subscribed to their death events
        private HashSet<Enemy> subscribedEnemies = new HashSet<Enemy>();

        public override void Initialize()
        {
            base.Initialize();

            Debug.Log("[SurvivorUnlocker] Initialized - tracking total kills by any Survivor");
        }

        private void Update()
        {
            // Don't process if already unlocked
            if (isConditionMet) return;

            // Periodically check for new enemies and subscribe to their death events
            SubscribeToActiveEnemies();
        }

        private void SubscribeToActiveEnemies()
        {
            // Find all active enemies in the scene
            Enemy[] activeEnemies = FindObjectsOfType<Enemy>();

            foreach (var enemy in activeEnemies)
            {
                // Skip if already subscribed or enemy is not active
                if (subscribedEnemies.Contains(enemy) || !enemy.gameObject.activeInHierarchy)
                    continue;

                // Subscribe to this enemy's death event
                if (enemy.Death != null)
                {
                    enemy.Death.OnDie += OnEnemyDied;
                    subscribedEnemies.Add(enemy);
                }
            }
        }

        private void OnEnemyDied(EntitySystem.Entity entity)
        {
            // Don't process if already unlocked
            if (isConditionMet) return;

            // Get the enemy's DamageReceiver to check who killed it
            var damageReceiver = entity.Core?.GetCoreComponent<DamageReceiver>();
            if (damageReceiver == null || damageReceiver.LastAttacker == null)
                return;

            // Check if the killer is a Character (could be any character)
            var killerCharacter = damageReceiver.LastAttacker.GetComponent<Character>();
            if (killerCharacter == null)
                return;

            // Check if the killer is a Survivor (by matching character data)
            if (killerCharacter.EntityData == UnlockConditionData.UnlockingCharacterData)
            {
                // Increment total kill count for ALL Survivors
                totalSurvivorKills++;

                Debug.Log($"[SurvivorUnlocker] Total Survivor kills: {totalSurvivorKills}/{requiredKillCount} (killed by {killerCharacter.name})");

                // Check if we've reached the required total kill count
                if (totalSurvivorKills >= requiredKillCount)
                {
                    isConditionMet = true;
                    UnlockConditionData.SetConditionDone(true);

                    Debug.Log($"[SurvivorUnlocker] Survivor character unlocked! Total of {totalSurvivorKills} enemies killed by Survivors!");

                    // Call UnlockCharacter last - this disables GameObject and triggers OnDisable()
                    UnlockCharacter();
                }
            }

            // Clean up subscription for this enemy
            if (entity is Enemy enemy)
            {
                subscribedEnemies.Remove(enemy);
            }
        }

        private void OnDisable()
        {
            // Unsubscribe from all enemy deaths
            foreach (var enemy in subscribedEnemies)
            {
                if (enemy != null && enemy.Death != null)
                {
                    enemy.Death.OnDie -= OnEnemyDied;
                }
            }

            subscribedEnemies.Clear();
        }
    }
}
