using Powerfish.CollectableSystem;
using Powerfish.EntitySystem._Player;
using Powerfish.ItemSystem.Data;
using Powerfish.LevelManagement;
using Powerfish.MapManagement;
using Powerfish.ObjectPoolSystem;
using Powerfish.SpawnerSystem;
using Powerfish.UIManagement.Elements;
using System;
using UnityEngine;

namespace Powerfish.UIManagement.Controllers
{
    public class ItemsPanelController : MonoBehaviour
    {
        [Header("Item Slots")]
        [SerializeField] private ItemSlotUI[] itemSlots = new ItemSlotUI[6];

        private const int maxItemSlots = 6;

        public void Start()
        {
            // Subscribe to player level up event to show item selection panel
            if (_Player.Instance != null)
            {
                _Player.Instance.OnLevelUp += HandlePlayerLevelUp;
            }

            // Subscribe to level status changes for cleanup
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnLevelStatusChanged += HandleLevelStatusChanged;
            }
        }

        /// <summary>
        /// Called when player levels up - opens item selection panel
        /// </summary>
        private void HandlePlayerLevelUp()
        {
            UIManager.Instance.ShowItemSelectionPanelUI(true);
        }

        /// <summary>
        /// Handle level status changes for cleanup
        /// </summary>
        private void HandleLevelStatusChanged(LevelStates status)
        {
            if (status == LevelStates.NotActive)
            {
                ClearAllSlots();
            }
        }

        /// <summary>
        /// Try to add an item to the first available slot
        /// </summary>
        /// <param name="itemData">The item to add</param>
        /// <returns>True if item was added successfully, false if all slots are full</returns>
        public bool TryAddItem(D_Item itemData)
        {
            if (itemData == null)
            {
                Debug.LogWarning("Cannot add null item!");
                return false;
            }

            // Find first empty slot
            for (int i = 0; i < itemSlots.Length; i++)
            {
                if (itemSlots[i] != null && itemSlots[i].IsEmpty)
                {
                    itemSlots[i].SetItemData(itemData);
                    return true;
                }
            }

            // All slots are full
            Debug.LogWarning($"All item slots full! Cannot add {itemData.ItemName}");
            return false;
        }

        /// <summary>
        /// Spawn an item collectable in a random safe zone sub-cell
        /// </summary>
        public void SpawnItemCollectableInSafeZone(D_Item itemData)
        {
            // Validate spawner and prefab
            if (CollectableSpawner.Instance == null)
            {
                Debug.LogError("CollectableSpawner.Instance is null! Cannot spawn item collectable.");
                return;
            }

            if (CollectableSpawner.Instance.ItemCollectablePrefab == null)
            {
                Debug.LogError("ItemCollectablePrefab is not assigned in CollectableSpawner!");
                return;
            }

            // Validate boundary manager
            if (BoundaryManager.Instance == null)
            {
                Debug.LogError("BoundaryManager.Instance is null! Cannot get safe zone position.");
                return;
            }

            // Get random position in safe zone sub-cells
            Vector2 spawnPosition = GetRandomSafeZoneSubCellPosition();

            // Get or create object pool for item collectables
            var itemCollectablePrefab = CollectableSpawner.Instance.ItemCollectablePrefab;
            var itemCollectable = itemCollectablePrefab.GetComponent<ItemCollectable>();
            var itemCollectableObj = CollectableSpawner.Instance.ObjectPools.GetObject(itemCollectable);
            // Set position
            itemCollectableObj.transform.position = spawnPosition;
            itemCollectableObj.transform.SetParent(CollectableSpawner.Instance.SpawnParent);

            itemCollectableObj.Initialize(); // Initialize the collectable (reset state)
            itemCollectableObj.SetItemData(itemData); // Set the item data

            // Close the item selection panel after spawning the collectable
            UIManager.Instance.ShowItemSelectionPanelUI(false);
        }

        /// <summary>
        /// Get a random position from safe zone sub-cells
        /// </summary>
        private Vector2 GetRandomSafeZoneSubCellPosition()
        {
            if (BoundaryManager.Instance.CellGrid != null)
            {
                // Use cell grid system - get available sub-cell centers in safe zone
                var availableSafeZoneCells = BoundaryManager.Instance.GetAvailableSubCellCenters(includeSafeZone: true);

                // Filter to only safe zone cells
                var safeZoneCells = availableSafeZoneCells.FindAll(pos =>
                {
                    var subCell = BoundaryManager.Instance.GetSubCellAtPosition(pos);
                    return subCell != null && subCell.IsInSafeZone;
                });

                if (safeZoneCells.Count > 0)
                {
                    int randomIndex = UnityEngine.Random.Range(0, safeZoneCells.Count);
                    return safeZoneCells[randomIndex];
                }
            }

            // Fallback to random position in safe zone bounds
            return BoundaryManager.Instance.GetValidSpawnPoint(includeSafeZone: true, allowOccupied: true);
        }

        /// <summary>
        /// Get the first available empty slot index
        /// </summary>
        /// <returns>Slot index or -1 if no slots available</returns>
        public int GetFirstAvailableSlotIndex()
        {
            for (int i = 0; i < itemSlots.Length; i++)
            {
                if (itemSlots[i] != null && itemSlots[i].IsEmpty)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Check if there are any available slots
        /// </summary>
        public bool HasAvailableSlot()
        {
            return GetFirstAvailableSlotIndex() != -1;
        }

        /// <summary>
        /// Get count of filled slots
        /// </summary>
        public int GetFilledSlotCount()
        {
            int count = 0;
            foreach (var slot in itemSlots)
            {
                if (slot != null && !slot.IsEmpty)
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>
        /// Clear all item slots
        /// </summary>
        [ContextMenu("Clear All Slots")]
        public void ClearAllSlots()
        {
            foreach (var slot in itemSlots)
            {
                if (slot != null)
                {
                    slot.ClearSlot();
                }
            }
        }

        #if UNITY_EDITOR
        private void OnValidate()
        {
            // Auto-assign item slots if not set
            if (itemSlots == null || itemSlots.Length != maxItemSlots)
            {
                itemSlots = new ItemSlotUI[maxItemSlots];
            }
        }
#endif

        private void OnDestroy()
        {
            if (_Player.Instance != null)
            {
                _Player.Instance.OnLevelUp -= HandlePlayerLevelUp;
            }

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnLevelStatusChanged -= HandleLevelStatusChanged;
            }
        }
    }
}
