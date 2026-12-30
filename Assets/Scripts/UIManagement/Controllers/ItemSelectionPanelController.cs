using Powerfish.ItemSystem.Data;
using Powerfish.UIManagement.Elements;
using Powerfish.Utilities;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.UIManagement.Controllers
{
    public class ItemSelectionPanelController : MonoBehaviour
    {
        [Header("Registry")]
        [SerializeField] private D_ItemRegistery itemRegisteryData;

        [field: Header("Item Options")]
        [field: SerializeField] public ItemOptionUI[] ItemOptions { get; private set; } = new ItemOptionUI[itemOptionCount];

        private ItemsPanelController itemsPanelController;

        private const int itemOptionCount = 3;

        private void OnEnable()
        {
            TimeManager.FreezeTime();
            SetItemsToSlots();
            SubscribeToItemOptions();
        }

        private void OnDisable()
        {
            UnsubscribeFromItemOptions();
        }

        /// <summary>
        /// Subscribe to all item option select events
        /// </summary>
        private void SubscribeToItemOptions()
        {
            foreach (var itemOption in ItemOptions)
            {
                if (itemOption != null)
                {
                    itemOption.OnItemSelected += HandleItemSelected;
                }
            }
        }

        /// <summary>
        /// Unsubscribe from all item option select events
        /// </summary>
        private void UnsubscribeFromItemOptions()
        {
            foreach (var itemOption in ItemOptions)
            {
                if (itemOption != null)
                {
                    itemOption.OnItemSelected -= HandleItemSelected;
                }
            }
        }

        /// <summary>
        /// Handle when an item is selected from the options
        /// </summary>
        private void HandleItemSelected(D_Item selectedItem)
        {
            if (selectedItem == null)
            {
                Debug.LogError("Selected item is null!");
                return;
            }

            if (itemsPanelController == null)
            {
                itemsPanelController = UIManager.Instance.UserUIElements.ItemsPanelController;
            }

            // Try to add the selected item to the items panel
            bool success = itemsPanelController.TryAddItem(selectedItem);

            if (success)
            {
                Debug.Log($"Successfully added item '{selectedItem.ItemName}' to items panel");
                // Resume time and close the selection panel after successful selection
                TimeManager.UnfreezeTime();
                gameObject.SetActive(false);
            }
            else
            {
                Debug.LogWarning($"Failed to add item '{selectedItem.ItemName}' - items panel is full!");
                // Show warning popup and spawn item as collectable in safe zone
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.ShowPopup("Items Panel Full!", Vector3.zero, PopupType.Warning);
                }

                // Spawn the item as collectable since panel is full
                itemsPanelController.SpawnItemCollectableInSafeZone(selectedItem);

                // Resume time and close panel even if inventory was full
                TimeManager.UnfreezeTime();
                gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Selects 3 random different items from the registry and sets them to the item slots
        /// </summary>
        private void SetItemsToSlots()
        {
            if (itemRegisteryData == null)
            {
                Debug.LogError("ItemRegisteryData is not assigned in ItemSelectionPanelController!");
                return;
            }

            if (ItemOptions == null || ItemOptions.Length == 0)
            {
                Debug.LogError("ItemOptions array is empty!");
                return;
            }

            // Get 3 random different items
            List<D_Item> randomItems = itemRegisteryData.GetRandomItems(itemOptionCount);

            if (randomItems.Count < itemOptionCount)
            {
                Debug.LogWarning($"Could not get {itemOptionCount} random items. Only {randomItems.Count} items available.");
            }

            // Set items to slots
            for (int i = 0; i < ItemOptions.Length && i < randomItems.Count; i++)
            {
                if (ItemOptions[i] != null)
                {
                    ItemOptions[i].SetItemData(randomItems[i]);
                }
                else
                {
                    Debug.LogWarning($"ItemOption at index {i} is null!");
                }
            }
        }

        /// <summary>
        /// Manually refresh the items (useful for testing or re-rolling)
        /// </summary>
        [ContextMenu("Refresh Items")]
        public void RefreshItems()
        {
            SetItemsToSlots();
        }
    }
}
