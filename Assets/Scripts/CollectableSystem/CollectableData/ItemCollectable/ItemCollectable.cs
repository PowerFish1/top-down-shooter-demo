using Powerfish.ItemSystem.Data;
using Powerfish.UIManagement;
using Powerfish.UIManagement.Controllers;
using Powerfish.UIManagement.Elements;
using UnityEngine;

namespace Powerfish.CollectableSystem
{
    /// <summary>
    /// Item collectable that can be picked up by the player and added to ItemsPanel
    /// </summary>
    public class ItemCollectable : Collectable
    {
        [Header("Item Data")]
        [SerializeField] private D_Item itemData;

        public D_Item ItemData
        {
            get => itemData;
            set => itemData = value;
        }

        public override void HandleCollected(GameObject collector)
        {
            // Check if collector is the player (has "Player" tag or "Collector" tag)
            if (!collector.CompareTag("Player") && !collector.CompareTag("Collector"))
            {
                return;
            }

            // Try to add item to ItemsPanelController
            if (UIManager.Instance != null && UIManager.Instance.UserUIElements != null)
            {
                var itemsPanelController = UIManager.Instance.UserUIElements.ItemsPanelController;

                if (itemsPanelController != null)
                {
                    // Try to add item to items panel
                    bool success = itemsPanelController.TryAddItem(itemData);

                    if (success)
                    {
                        Debug.Log($"Player collected item: {itemData.ItemName} - added to ItemsPanel");
                        base.HandleCollected(collector);
                    }
                    else
                    {
                        Debug.LogWarning($"ItemsPanel full, cannot collect {itemData.ItemName}.");
                        // Show warning popup at collectable position
                        UIManager.Instance.ShowPopup("Items Panel Full!", transform.position, PopupType.Warning);
                        // Item stays in world, player can try again later when slots are available
                    }
                }
                else
                {
                    Debug.LogError("ItemsPanelController is null in UIManager.UserUIElements!");
                }
            }
            else
            {
                Debug.LogError("UIManager.Instance or UserUIElements is null!");
            }
        }

        /// <summary>
        /// Set the item data for this collectable (called when spawning)
        /// </summary>
        public void SetItemData(D_Item data)
        {
            itemData = data;

            /*// Update the sprite if we have a sprite renderer
            if (itemData != null && itemData.ItemIcon != null)
            {
                var spriteRenderer = GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    spriteRenderer.sprite = itemData.ItemIcon;
                }
            }*/
        }
    }
}
