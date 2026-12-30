using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.ItemSystem.Data
{
    [CreateAssetMenu(fileName = "D_ItemRegistery", menuName = "Data/Item Data/Item Registery Data")]
    public class D_ItemRegistery : ScriptableObject
    {
        [Header("All Available Items")]
        [SerializeField] private List<D_Item> allItems = new List<D_Item>();

        public List<D_Item> AllItems => allItems;

        private void OnValidate()
        {
            // Auto-populate items in editor
            RefreshItemList();
        }

        [ContextMenu("Refresh Item List")]
        public void RefreshItemList()
        {
            allItems.Clear();

#if UNITY_EDITOR
            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:D_Item");
            foreach (string guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                D_Item item = UnityEditor.AssetDatabase.LoadAssetAtPath<D_Item>(path);
                if (item != null && !allItems.Contains(item))
                {
                    allItems.Add(item);
                }
            }

            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }

        public D_Item GetItemByName(string itemName)
        {
            return allItems.Find(i => i.ItemName == itemName);
        }

        /// <summary>
        /// Get all items of Common rarity
        /// </summary>
        public List<D_Item> GetCommonItems()
        {
            return allItems.FindAll(i => i.Rarity == ItemRarity.Common);
        }

        /// <summary>
        /// Get all items of Rare rarity
        /// </summary>
        public List<D_Item> GetRareItems()
        {
            return allItems.FindAll(i => i.Rarity == ItemRarity.Rare);
        }

        /// <summary>
        /// Get all items of Epic rarity
        /// </summary>
        public List<D_Item> GetEpicItems()
        {
            return allItems.FindAll(i => i.Rarity == ItemRarity.Epic);
        }

        /// <summary>
        /// Get all items of Legendary rarity
        /// </summary>
        public List<D_Item> GetLegendaryItems()
        {
            return allItems.FindAll(i => i.Rarity == ItemRarity.Legendary);
        }

        /// <summary>
        /// Get items by specific rarity
        /// </summary>
        public List<D_Item> GetItemsByRarity(ItemRarity rarity)
        {
            return allItems.FindAll(i => i.Rarity == rarity);
        }

        /// <summary>
        /// Get items by specific type
        /// </summary>
        public List<D_Item> GetItemsByType(ItemType type)
        {
            return allItems.FindAll(i => i.Type == type);
        }

        /// <summary>
        /// Get N random items from the registry without duplicates
        /// </summary>
        public List<D_Item> GetRandomItems(int count)
        {
            if (allItems == null || allItems.Count == 0)
            {
                Debug.LogWarning("Item registry is empty! Cannot get random items.");
                return new List<D_Item>();
            }

            if (count > allItems.Count)
            {
                Debug.LogWarning($"Requested {count} items but only {allItems.Count} items available. Returning all items.");
                count = allItems.Count;
            }

            // Create a copy of the list to avoid modifying the original
            List<D_Item> availableItems = new List<D_Item>(allItems);
            List<D_Item> selectedItems = new List<D_Item>();

            for (int i = 0; i < count; i++)
            {
                if (availableItems.Count == 0)
                    break;

                int randomIndex = Random.Range(0, availableItems.Count);
                selectedItems.Add(availableItems[randomIndex]);
                availableItems.RemoveAt(randomIndex);
            }

            return selectedItems;
        }

        /// <summary>
        /// Get item count by rarity for debugging
        /// </summary>
        [ContextMenu("Debug Item Counts")]
        public void DebugItemCounts()
        {
            Debug.Log($"=== Item Registry Debug ===");
            Debug.Log($"Total Items: {allItems.Count}");
            Debug.Log($"Common Items: {GetCommonItems().Count}");
            Debug.Log($"Rare Items: {GetRareItems().Count}");
            Debug.Log($"Epic Items: {GetEpicItems().Count}");
            Debug.Log($"Legendary Items: {GetLegendaryItems().Count}");
            Debug.Log($"Offensive Items: {GetItemsByType(ItemType.Offensive).Count}");
            Debug.Log($"Defensive Items: {GetItemsByType(ItemType.Defensive).Count}");
            Debug.Log($"Utility Items: {GetItemsByType(ItemType.Utility).Count}");
            Debug.Log($"Special Items: {GetItemsByType(ItemType.Special).Count}");
        }
    }
}
