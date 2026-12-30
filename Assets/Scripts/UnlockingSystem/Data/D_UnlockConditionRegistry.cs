using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Powerfish.UnlockingSystem
{
    [CreateAssetMenu(fileName = "D_UnlockConditionRegistry", menuName = "Data/Unlock Condition Data/Unlock Condition Registry Data")]
    public class D_UnlockConditionRegistry : ScriptableObject
    {
        [SerializeField] private List<D_UnlockCondition> unlockConditions = new List<D_UnlockCondition>();

        // Dictionary for fast lookup by character
        private Dictionary<string, D_UnlockCondition> conditionLookup;

#if UNITY_EDITOR
        /// <summary>
        /// Automatically find and populate all D_UnlockCondition assets in the project
        /// </summary>
        [ContextMenu("Auto-Find All Unlock Conditions")]
        public void AutoFindUnlockConditions()
        {
            unlockConditions.Clear();

            // Find all D_UnlockCondition assets in the project
            string[] guids = AssetDatabase.FindAssets("t:D_UnlockCondition");

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                D_UnlockCondition condition = AssetDatabase.LoadAssetAtPath<D_UnlockCondition>(path);

                if (condition != null)
                {
                    unlockConditions.Add(condition);
                }
            }

            Debug.Log($"Found and added {unlockConditions.Count} unlock conditions to registry.");

            // Rebuild lookup dictionary
            BuildLookupDictionary();

            // Mark as dirty to save changes
            EditorUtility.SetDirty(this);
        }
#endif

        /// <summary>
        /// Get unlock condition for a specific character name
        /// </summary>
        public D_UnlockCondition GetUnlockCondition(string characterName)
        {
            // Initialize lookup dictionary if needed
            if (conditionLookup == null)
            {
                BuildLookupDictionary();
            }

            conditionLookup.TryGetValue(characterName, out D_UnlockCondition condition);
            return condition;
        }

        /// <summary>
        /// Get all unlock conditions
        /// </summary>
        public List<D_UnlockCondition> GetAllUnlockConditions()
        {
            return new List<D_UnlockCondition>(unlockConditions);
        }

        /// <summary>
        /// Build the lookup dictionary for fast access
        /// </summary>
        private void BuildLookupDictionary()
        {
            conditionLookup = new Dictionary<string, D_UnlockCondition>();

            foreach (var condition in unlockConditions)
            {
                if (condition != null && condition.UnlockingCharacterData != null)
                {
                    string characterName = condition.UnlockingCharacterData.CharacterName;
                    if (!conditionLookup.ContainsKey(characterName))
                    {
                        conditionLookup[characterName] = condition;
                    }
                    else
                    {
                        Debug.LogWarning($"Duplicate unlock condition found for character: {characterName}");
                    }
                }
            }
        }

        /// <summary>
        /// Rebuild the lookup dictionary (call this if conditions change at runtime)
        /// </summary>
        public void RefreshLookup()
        {
            BuildLookupDictionary();
        }

        private void OnEnable()
        {
            BuildLookupDictionary();
        }
    }
}
