using Powerfish.CoreSystem.CoreComponents;
using Powerfish.EntitySystem.Character.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Powerfish.MergeSystem
{
    /// <summary>
    /// Singleton controller for managing character merging logic and tracking
    /// </summary>
    [DefaultExecutionOrder(-25)]
    public class MergeController : MonoBehaviour
    {
        public static MergeController Instance { get; private set; }

        [Header("Merge Settings")]
        [SerializeField] private bool autoMergeEnabled = true;
        [SerializeField] private float mergeCheckInterval = 0.5f;

        // Tracking
        private List<MergeRegistrar> allRegisteredCharacters = new List<MergeRegistrar>();
        private Dictionary<D_Character, List<MergeRegistrar>> charactersByType = new Dictionary<D_Character, List<MergeRegistrar>>();

        // Events
        public event Action<MergeRegistrar, MergeRegistrar, MergeRegistrar> OnCharactersMerged;
        public event Action<List<MergeOpportunity>> OnMergeOpportunitiesFound;

        private float lastMergeCheckTime;

        public bool AutoMergeEnabled => Instance?.autoMergeEnabled ?? true;
        public float MergeCheckInterval => Instance?.mergeCheckInterval ?? 0.5f;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Update()
        {
            // Auto-merge check
            if (autoMergeEnabled && Time.time >= lastMergeCheckTime + mergeCheckInterval)
            {
                CheckForMergeOpportunities();
                lastMergeCheckTime = Time.time;
            }
        }

        /// <summary>
        /// Register a character with the merge controller
        /// </summary>
        public void RegisterCharacter(MergeRegistrar mergeRegistrar)
        {
            if (mergeRegistrar == null || allRegisteredCharacters.Contains(mergeRegistrar))
                return;

            allRegisteredCharacters.Add(mergeRegistrar);

            // Group by character type
            var characterData = mergeRegistrar.CharacterData;
            if (characterData != null)
            {
                if (!charactersByType.ContainsKey(characterData))
                    charactersByType[characterData] = new List<MergeRegistrar>();

                charactersByType[characterData].Add(mergeRegistrar);
            }

        }


        /// <summary>
        /// Unregister a character from the merge controller
        /// </summary>
        public void UnregisterCharacter(MergeRegistrar mergeRegistrar)
        {
            if (mergeRegistrar == null)
                return;

            allRegisteredCharacters.Remove(mergeRegistrar);

            // Remove from character type grouping
            var characterData = mergeRegistrar.CharacterData;
            if (characterData != null && charactersByType.ContainsKey(characterData))
            {
                charactersByType[characterData].Remove(mergeRegistrar);
                if (charactersByType[characterData].Count == 0)
                    charactersByType.Remove(characterData);
            }

        }


        /// <summary>
        /// Check for merge opportunities and optionally execute them
        /// </summary>
        public List<MergeOpportunity> CheckForMergeOpportunities(bool executeAutoMerge = true)
        {
            var mergeOpportunities = new List<MergeOpportunity>();

            foreach (var characterType in charactersByType.Keys)
            {
                var charactersOfType = charactersByType[characterType];

                // Group by star level
                var starLevelGroups = charactersOfType
                    .Where(c => c != null && c.Core.Root.activeInHierarchy)
                    .GroupBy(c => c.StarLevel)
                    .Where(group => group.Count() >= 3);

                foreach (var starGroup in starLevelGroups)
                {
                    var characters = starGroup.ToList();

                    // Create merge groups of 3
                    for (int i = 0; i < characters.Count - 2; i += 3)
                    {
                        var char1 = characters[i];
                        var char2 = characters[i + 1];
                        var char3 = characters[i + 2];

                        if (char1.CanMergeWith(char2) && char1.CanMergeWith(char3))
                        {
                            var mergeOpportunity = new MergeOpportunity(char1, char2, char3);
                            mergeOpportunities.Add(mergeOpportunity);

                            // Auto-execute merge if enabled
                            if (executeAutoMerge && AutoMergeEnabled)
                            {
                                ExecuteMerge(mergeOpportunity);
                            }
                        }
                    }
                }
            }

            if (mergeOpportunities.Count > 0)
            {
                OnMergeOpportunitiesFound?.Invoke(mergeOpportunities);
            }

            return mergeOpportunities;
        }


        /// <summary>
        /// Execute a merge between three characters
        /// </summary>
        public void ExecuteMerge(MergeOpportunity mergeOpportunity)
        {
            if (mergeOpportunity == null || !mergeOpportunity.IsValid())
                return;

            var char1 = mergeOpportunity.Character1;
            var char2 = mergeOpportunity.Character2;
            var char3 = mergeOpportunity.Character3;

            // Determine which character to keep (target) based on merge rules
            var target = DetermineTargetCharacter(char1, char2, char3);

            // Collect items from sacrifice characters before removing them
            var sacrifices = new[] { char1, char2, char3 }.Where(c => c != target);
            CollectItemsFromSacrifices(sacrifices);

            // Increase star level of target
            target.IncreaseStarLevel();

            // Fire merge event
            OnCharactersMerged?.Invoke(char1, char2, target);

            // Remove sacrifice characters
            foreach (var sacrifice in sacrifices)
            {
                if (sacrifice.Core.Root != null)
                {
                    // Clear placement slot before returning to pool to avoid reparenting during deactivation
                    var placeable = sacrifice.Core.GetCoreComponent<Powerfish.CoreSystem.CoreComponents.Placeable>();
                    if (placeable != null && Powerfish.GameManagement.Placement.PlacementController.Instance != null)
                    {
                        var occupiedSlot = Powerfish.GameManagement.Placement.PlacementController.Instance.GetSlotOccupiedBy(placeable);
                        if (occupiedSlot != null)
                        {
                            occupiedSlot.ClearSlot();
                        }
                    }

                    if (sacrifice.Core.Root.TryGetComponent<Powerfish.ObjectPoolSystem.ObjectPoolItem>(out var poolItem))
                    {
                        poolItem.ReturnItem();
                    }
                    else
                    {
                        UnityEngine.Object.Destroy(sacrifice.Core.Root);
                    }
                }
            }
        }

        /// <summary>
        /// Collect all items from sacrifice characters and transfer to ItemsPanel
        /// Items that don't fit in panel are spawned as collectables in safe zone
        /// </summary>
        private void CollectItemsFromSacrifices(IEnumerable<MergeRegistrar> sacrifices)
        {
            // Get ItemsPanelController reference
            var itemsPanelController = Powerfish.UIManagement.UIManager.Instance?.UserUIElements?.ItemsPanelController;

            if (itemsPanelController == null)
            {
                Debug.LogError("ItemsPanelController is null! Cannot collect items from merged characters.");
                return;
            }

            foreach (var sacrifice in sacrifices)
            {
                if (sacrifice?.Core?.Root == null)
                    continue;

                // Get Inventory component from sacrifice character
                var inventory = sacrifice.Core.GetCoreComponent<Powerfish.CoreSystem.CoreComponents.Inventory>();
                if (inventory == null)
                    continue;

                // Get all items from inventory
                var items = inventory.GetAllItems();
                if (items == null || items.Count == 0)
                    continue;

                // Transfer each item to ItemsPanel (or spawn as collectable if full)
                foreach (var item in items)
                {
                    if (item != null)
                    {
                        // TryAddItem handles the logic:
                        // - If slot available: adds to panel, returns true
                        // - If panel full: spawns as collectable in safe zone, returns false
                        itemsPanelController.TryAddItem(item);
                    }
                }

                // Clear the sacrifice's inventory after transferring items
                inventory.ClearItems();
            }
        }


        /// <summary>
        /// Determine which character should be the target (kept) in a merge
        /// </summary>
        private MergeRegistrar DetermineTargetCharacter(MergeRegistrar char1, MergeRegistrar char2, MergeRegistrar char3)
        {
            var characters = new[] { char1, char2, char3 }.Where(c => c != null).ToArray();

            // Rule 1: Board characters have priority over Bench characters
            var boardCharacters = characters.Where(c => c.CurrentLayer == BoardState.Board).ToList();
            if (boardCharacters.Count > 0)
            {
                // If there are board characters, pick the first registered one
                return boardCharacters.OrderBy(c => allRegisteredCharacters.IndexOf(c)).First();
            }

            // Rule 2: If all are in bench, keep the first one (first registered)
            return characters.OrderBy(c => allRegisteredCharacters.IndexOf(c)).First();
        }


        /// <summary>
        /// Clear all registered characters (useful for scene transitions)
        /// </summary>
        public void ClearAll()
        {

            allRegisteredCharacters.Clear();
            charactersByType.Clear();

        }
        /// <summary>
        /// Checks if there are exactly two characters of the given type with star level 1 on the board,
        /// indicating that one more character would allow a merge.
        /// </summary>
        /// <param name="characterData">The character type to check for.</param>
        /// <returns>True if there are exactly two matching characters on the board with star level 1; otherwise, false.</returns>
        public bool IsOneAwayFromMergeOnBoard(D_Character characterData)
        {
            if (characterData == null || !charactersByType.ContainsKey(characterData))
                return false;

            int count = charactersByType[characterData]
                .Count(c => c != null && c.Core.Root.activeInHierarchy && c.CurrentLayer == BoardState.Board && c.StarLevel == 1);

            return count == 2;
        }
        /// <summary>
        /// Finds two 1-star characters of a given type and merges them.
        /// This method merges 2 characters, unlike the automatic merge logic.
        /// If there are two mergeable characters, merges them regardless of Board or Bench.
        /// </summary>
        public void MergeOneStarPair(D_Character characterData)
        {
            if (characterData == null || !charactersByType.ContainsKey(characterData))
                return;

            // Find two 1-star and mergeable characters (regardless of Board or Bench)
            var oneStarPair = charactersByType[characterData]
                .Where(c => c != null && c.Core.Root.activeInHierarchy && c.StarLevel == 1 && c.CanMergeable)
                .Take(2)
                .ToList();

            if (oneStarPair.Count < 2)
                return;

            var char1 = oneStarPair[0];
            var char2 = oneStarPair[1];

            if (char1.CanMergeWith(char2))
            {
                // Determine target character (Board priority, first registered)
                var target = DetermineTargetCharacter(char1, char2, null);

                // Find the sacrifice character
                var sacrifice = (target == char1) ? char2 : char1;

                // Collect items
                CollectItemsFromSacrifices(new[] { sacrifice });

                // Increase target's star level
                target.IncreaseStarLevel();

                // Trigger event
                OnCharactersMerged?.Invoke(char1, char2, target);

                // Remove the sacrifice character
                if (sacrifice.Core.Root != null)
                {
                    var placeable = sacrifice.Core.GetCoreComponent<Powerfish.CoreSystem.CoreComponents.Placeable>();
                    if (placeable != null && Powerfish.GameManagement.Placement.PlacementController.Instance != null)
                    {
                        var occupiedSlot = Powerfish.GameManagement.Placement.PlacementController.Instance.GetSlotOccupiedBy(placeable);
                        if (occupiedSlot != null)
                        {
                            occupiedSlot.ClearSlot();
                        }
                    }

                    if (sacrifice.Core.Root.TryGetComponent<Powerfish.ObjectPoolSystem.ObjectPoolItem>(out var poolItem))
                    {
                        poolItem.ReturnItem();
                    }
                    else
                    {
                        UnityEngine.Object.Destroy(sacrifice.Core.Root);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Represents three characters that can be merged together
    /// Replaces MergeGroup functionality
    /// </summary>
    [System.Serializable]
    public class MergeOpportunity
    {
        public MergeRegistrar Character1 { get; private set; }
        public MergeRegistrar Character2 { get; private set; }
        public MergeRegistrar Character3 { get; private set; }

        public MergeOpportunity(MergeRegistrar char1, MergeRegistrar char2, MergeRegistrar char3)
        {
            Character1 = char1;
            Character2 = char2;
            Character3 = char3;
        }

        /// <summary>
        /// Check if this merge opportunity is still valid
        /// </summary>
        public bool IsValid()
        {
            return Character1 != null &&
                   Character2 != null &&
                   Character3 != null &&
                   Character1.Core.Root != null &&
                   Character2.Core.Root != null &&
                   Character3.Core.Root != null &&
                   Character1.CanMergeWith(Character2) &&
                   Character1.CanMergeWith(Character3);
        }

        /// <summary>
        /// Get the star level that the merged character will have
        /// </summary>
        public int GetResultingStarLevel()
        {
            if (!IsValid())
                return 0;

            return Character1.StarLevel + 1;
        }

        /// <summary>
        /// Get the character that will be kept after merge
        /// </summary>
        public MergeRegistrar GetTargetCharacter()
        {
            if (!IsValid())
                return null;

            var characters = new[] { Character1, Character2, Character3 };

            // Board has priority over Bench
            var boardCharacters = characters.Where(c => c.CurrentLayer == BoardState.Board).ToList();
            if (boardCharacters.Count > 0)
                return boardCharacters.First();

            return Character1;
        }

        public override string ToString()
        {
            if (!IsValid())
                return "Invalid MergeOpportunity";

            return $"MergeOpportunity: {Character1} + {Character2} + {Character3} -> Star {GetResultingStarLevel()}";
        }
    }

}