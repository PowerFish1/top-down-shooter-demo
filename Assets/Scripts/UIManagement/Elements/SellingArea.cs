using Powerfish.CoreSystem.CoreComponents;
using Powerfish.EntitySystem._Player;
using Powerfish.EntitySystem.Character.Data;
using Powerfish.GameManagement.Placement;
using Powerfish.ObjectPoolSystem;
using Powerfish.CollectableSystem;
using UnityEngine;
using UnityEngine.EventSystems;
using Powerfish.SpawnerSystem;

namespace Powerfish.UIManagement.Elements
{
    /// <summary>
    /// UI component that handles character selling when dragged onto it
    /// </summary>
    public class SellingArea : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private GameObject sellingAreaVisual;

        private bool isCharacterOver = false;
        private Placeable lastDraggedPlaceable = null;

        private void Awake()
        {
            // Start with selling area disabled
            if (sellingAreaVisual != null)
            {
                sellingAreaVisual.SetActive(false);
            }
        }

        private void Update()
        {
            UpdateSellingAreaVisual();
            TrackDraggedPlaceable();
        }

        /// <summary>
        /// Track the currently dragging placeable so we can reference it after drag ends
        /// </summary>
        private void TrackDraggedPlaceable()
        {
            var currentDragging = PlacementController.Instance.CurrentDraggingPlaceable;
            if (currentDragging != null)
            {
                lastDraggedPlaceable = currentDragging;
            }
        }

        /// <summary>
        /// Update selling area visual based on current dragging state
        /// </summary>
        private void UpdateSellingAreaVisual()
        {
            if (sellingAreaVisual == null) return;

            // Check if there's a sellable character being dragged
            var currentDragging = PlacementController.Instance.CurrentDraggingPlaceable;
            bool shouldShowVisual = currentDragging != null && currentDragging.IsSellable;

            sellingAreaVisual.SetActive(shouldShowVisual);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            isCharacterOver = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isCharacterOver = false;
        }

        /// <summary>
        /// Called when mouse is released - check if we should sell the character
        /// </summary>
        private void LateUpdate()
        {
            // Check if character was dropped over selling area
            if (isCharacterOver && lastDraggedPlaceable != null && !lastDraggedPlaceable.IsDragging)
            {
                SellCharacter(lastDraggedPlaceable);
                isCharacterOver = false;
                lastDraggedPlaceable = null;
            }
        }

        /// <summary>
        /// Sell the character and give gold to player
        /// </summary>
        private void SellCharacter(Placeable placeable)
        {
            if (placeable == null) return;

            // Get character data and star level
            var character = placeable.Core.Root.GetComponent<Powerfish.EntitySystem.Character.Character>();
            if (character?.EntityData is D_Character characterData)
            {
                // Get star level from MergeRegistrar
                var mergeRegistrar = placeable.Core.GetCoreComponent<MergeRegistrar>();
                int starLevel = mergeRegistrar?.StarLevel ?? 1;

                // Calculate sell value based on star level
                // Formula: (CharacterPrice × 3 × (StarLevel - 1)) - 1 for star level > 1, otherwise CharacterPrice
                int sellValue = starLevel > 1
                    ? (characterData.CharactePrice * 3 * (starLevel - 1)) - 1
                    : characterData.CharactePrice;

                // Add gold to player
                if (_Player.Instance != null)
                {
                    _Player.Instance.TotalGold += sellValue;
                    Debug.Log($"Sold {characterData.CharacterName} (Star {starLevel}) for {sellValue} gold");
                }

                // Drop character's items before destroying
                DropCharacterItems(placeable);

                // Clear from placement slot
                if (PlacementController.Instance != null)
                {
                    PlacementController.Instance.ClearPlaceableFromSlots(placeable);
                }

                // Return to pool or destroy
                if (placeable.Core.Root.TryGetComponent<ObjectPoolItem>(out var poolItem))
                {
                    poolItem.ReturnItem();
                }
                else
                {
                    Destroy(placeable.Core.Root);
                }
            }
        }

        /// <summary>
        /// Drop all items from the character's inventory
        /// </summary>
        private void DropCharacterItems(Placeable placeable)
        {
            if (placeable == null) return;

            // Get inventory
            var inventory = placeable.Core.GetCoreComponent<Inventory>();
            if (inventory == null) return;

            // Get all items from inventory
            var items = inventory.GetAllItems();
            if (items == null || items.Count == 0)
            {
                Debug.Log("Character has no items to drop");
                return;
            }

            Debug.Log($"Dropping {items.Count} items from sold character");

            // Get items panel controller
            var itemsPanelController = UIManager.Instance?.UserUIElements?.ItemsPanelController;

            if (itemsPanelController == null)
            {
                Debug.LogError("ItemsPanelController is null! Cannot drop items.");
                return;
            }

            // Try to add each item to items panel, spawn as collectable if full
            foreach (var item in items)
            {
                bool addedToPanel = itemsPanelController.TryAddItem(item);

                if (addedToPanel)
                {
                    Debug.Log($"Added {item.ItemName} to items panel");
                }
                else
                {
                    Debug.Log($"Items panel full, spawning {item.ItemName} as collectable");
                    SpawnItemCollectable(item, placeable.Core.Root.transform.position);
                }
            }

            // Clear inventory after dropping items
            inventory.ClearItems();
        }

        /// <summary>
        /// Spawn an item collectable at the specified position
        /// </summary>
        private void SpawnItemCollectable(Powerfish.ItemSystem.Data.D_Item itemData, Vector3 position)
        {
            if (CollectableSpawner.Instance == null)
            {
                Debug.LogError("CollectableSpawner.Instance is null!");
                return;
            }

            if (CollectableSpawner.Instance.ItemCollectablePrefab == null)
            {
                Debug.LogError("ItemCollectablePrefab is not assigned!");
                return;
            }

            // Get item collectable from pool
            var itemCollectablePrefab = CollectableSpawner.Instance.ItemCollectablePrefab;
            var itemCollectable = itemCollectablePrefab.GetComponent<ItemCollectable>();
            var itemCollectableObj = CollectableSpawner.Instance.ObjectPools.GetObject(itemCollectable);

            // Set position (add slight offset to prevent stacking)
            Vector2 spawnOffset = Random.insideUnitCircle * 0.5f;
            itemCollectableObj.transform.position = (Vector2)position + spawnOffset;
            itemCollectableObj.transform.SetParent(CollectableSpawner.Instance.SpawnParent);

            // Initialize and set item data
            itemCollectableObj.Initialize();
            itemCollectableObj.SetItemData(itemData);

            Debug.Log($"Spawned {itemData.ItemName} collectable at position {itemCollectableObj.transform.position}");
        }
    }
}