using Powerfish.EntitySystem.Character;
using Powerfish.EntitySystem.Character.Data;
using Powerfish.GameManagement.Placement;
using Powerfish.LevelManagement;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.UnlockingSystem.Conditions
{
    public class TankUnlocker : UnlockCondition
    {
        private const int requiredTankAttackCount = 15;

        // Track each Tank's individual attack count
        private Dictionary<Character, int> tankAttackCounts = new Dictionary<Character, int>();

        // Track which Tanks we've already subscribed to (prevent duplicate subscriptions)
        private HashSet<Character> subscribedTanks = new HashSet<Character>();

        public override void Initialize()
        {
            base.Initialize();

            var placementController = PlacementController.Instance;
            if (placementController == null)
            {
                Debug.LogError("PlacementController.Instance is null!");
                return;
            }

            // Subscribe to board changes
            placementController.OnBoardCharactersChanged += HandleBoardCharactersChanged;

            var levelManager = LevelManager.Instance;
            if (levelManager != null)
            {
                // Reset counters when level status changes (wave ends)
                levelManager.OnLevelStatusChanged += HandleLevelStatusChanged;
            }
        }

        private void HandleLevelStatusChanged(LevelStates status)
        {
            // Reset attack counters when waiting for next wave to start
            if (status == LevelStates.WaitingForStart)
            {
                ResetAttackCounters();
            }
        }

        private void HandleBoardCharactersChanged()
        {
            var placementController = PlacementController.Instance;
            if (placementController == null) return;

            var boardCharacters = placementController.BoardCharactersList;

            // Subscribe to new Tank characters
            foreach (var character in boardCharacters)
            {
                // Check if this is a Tank and we haven't subscribed yet
                if (character.EntityData == UnlockConditionData.UnlockingCharacterData
                    && !subscribedTanks.Contains(character))
                {
                    // Initialize attack count for this Tank
                    tankAttackCounts[character] = 0;

                    // Subscribe to this specific Tank's attack event
                    character.AttackState.OnCharacterAttack += () => OnTankAttack(character);

                    subscribedTanks.Add(character);

                    Debug.Log($"[TankUnlocker] Subscribed to Tank: {character.name}");
                }
            }
        }

        private void OnTankAttack(Character tank)
        {
            // Don't process if already unlocked
            if (isConditionMet) return;

            // Validate tank still exists and is not destroyed
            if (tank == null) return;

            // Initialize if not in dictionary (character might have been removed and re-added)
            if (!tankAttackCounts.ContainsKey(tank))
            {
                tankAttackCounts[tank] = 0;
                Debug.Log($"[TankUnlocker] Tank '{tank.name}' not in dictionary, initializing.");
            }

            // Increment this specific Tank's attack count
            tankAttackCounts[tank]++;
            int currentCount = tankAttackCounts[tank]; // Cache the count before potential dictionary clear

            Debug.Log($"[TankUnlocker] Tank '{tank.name}' attacked: {currentCount}/{requiredTankAttackCount}");

            // Check if THIS Tank reached the required count
            if (currentCount >= requiredTankAttackCount)
            {
                isConditionMet = true;
                UnlockConditionData.SetConditionDone(true);

                Debug.Log($"[TankUnlocker] Tank character unlocked! Tank '{tank.name}' made {currentCount} attacks!");

                // Call UnlockCharacter last - this disables GameObject and triggers OnDisable()
                UnlockCharacter();
            }
        }

        private void ResetAttackCounters()
        {
            // Reset all Tank attack counts (called on wave end)
            foreach (var tank in tankAttackCounts.Keys)
            {
                tankAttackCounts[tank] = 0;
            }

            Debug.Log("[TankUnlocker] Attack counters reset for new wave");
        }

        private void OnDisable()
        {
            // Cleanup subscriptions
            if (PlacementController.Instance != null)
            {
                PlacementController.Instance.OnBoardCharactersChanged -= HandleBoardCharactersChanged;
            }

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnLevelStatusChanged -= HandleLevelStatusChanged;
            }

            subscribedTanks.Clear();
            tankAttackCounts.Clear();
        }
    }
}
