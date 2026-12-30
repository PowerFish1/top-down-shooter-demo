using Powerfish.EntitySystem.Character.Data;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.GameManagement.CharacterSelection.Data
{
    [CreateAssetMenu(fileName = "D_CharacterRegistry", menuName = "Data/Game Data/Character Registry Data")]
    public class D_CharacterRegistry : ScriptableObject
    {
        [Header("All Available Characters")]
        [SerializeField] private List<D_Character> allCharacters = new List<D_Character>();

        public List<D_Character> AllCharacters => allCharacters;

        private void OnValidate()
        {
            // Auto-populate characters in editor
            RefreshCharacterList();
        }

        [ContextMenu("Refresh Character List")]
        public void RefreshCharacterList()
        {
            allCharacters.Clear();

#if UNITY_EDITOR
            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:D_Character");
            foreach (string guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                D_Character character = UnityEditor.AssetDatabase.LoadAssetAtPath<D_Character>(path);
                if (character != null && !allCharacters.Contains(character))
                {
                    allCharacters.Add(character);
                }
            }

            // Debug.Log($"Found {allCharacters.Count} characters in the project");
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }

        public D_Character GetCharacterByName(string characterName)
        {
            return allCharacters.Find(c => c.CharacterName == characterName);
        }

        public List<D_Character> GetUnlockedCharacters()
        {
            // Implement unlock logic here
            // For now, return all characters
            return new List<D_Character>(allCharacters);
        }

        /// <summary>
        /// Get all characters of Common rarity
        /// </summary>
        public List<D_Character> GetCommonCharacters()
        {
            return allCharacters.FindAll(c => c.CharactePrice == (int)CharacterRarity.Common);
        }

        /// <summary>
        /// Get all characters of Rare rarity
        /// </summary>
        public List<D_Character> GetRareCharacters()
        {
            return allCharacters.FindAll(c => c.CharactePrice == (int)CharacterRarity.Rare);
        }

        /// <summary>
        /// Get all characters of Epic rarity
        /// </summary>
        public List<D_Character> GetEpicCharacters()
        {
            return allCharacters.FindAll(c => c.CharactePrice == (int)CharacterRarity.Epic);
        }

        /// <summary>
        /// Get all characters of Legendary rarity
        /// </summary>
        public List<D_Character> GetLegendaryCharacters()
        {
            return allCharacters.FindAll(c => c.CharactePrice == (int)CharacterRarity.Legendary);
        }

        /// <summary>
        /// Get characters by specific rarity
        /// </summary>
        public List<D_Character> GetCharactersByRarity(CharacterRarity rarity)
        {
            return allCharacters.FindAll(c => c.CharactePrice == (int)rarity);
        }

        /// <summary>
        /// Get character count by rarity for debugging
        /// </summary>
        [ContextMenu("Debug Character Counts")]
        public void DebugCharacterCounts()
        {
            Debug.Log($"=== Character Registry Debug ===");
            Debug.Log($"Total Characters: {allCharacters.Count}");
            Debug.Log($"Common Characters: {GetCommonCharacters().Count}");
            Debug.Log($"Rare Characters: {GetRareCharacters().Count}");
            Debug.Log($"Epic Characters: {GetEpicCharacters().Count}");
            Debug.Log($"Legendary Characters: {GetLegendaryCharacters().Count}");
        }
    }
}