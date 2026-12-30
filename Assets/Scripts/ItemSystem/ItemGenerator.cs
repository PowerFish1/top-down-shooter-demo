using Powerfish.CoreSystem.CoreComponents;
using Powerfish.ItemSystem.Data;
using Powerfish.ItemSystem.Items;
using System;
using UnityEngine;

namespace Powerfish.ItemSystem
{
    /// <summary>
    /// ItemGenerator works like WeaponGenerator - manages item components based on D_Item.ItemDependency
    /// </summary>
    public class ItemGenerator : MonoBehaviour
    {
        [field: SerializeField] public GameObject[] Items { get; private set; } = new GameObject[Inventory.MaxItems];

        public event Action OnItemGenerating;

        private Item itemComponent;
        private Type itemDependency;
        private bool isEquipped;

        private Inventory inventory;

        private void Start()
        {
            inventory = transform.parent.GetComponentInChildren<Inventory>();
            if (inventory != null)
            {
                inventory.OnItemAdded += HandleItemAdded;
            }
        }

        private void HandleItemAdded(D_Item itemData)
        {
            GenerateItem(itemData);
        }

        
        private void GenerateItem(D_Item itemData)
        {
            OnItemGenerating?.Invoke();

            if (itemData == null)
            {
                Debug.LogError("ItemData is null!");
                return;
            }

            if (itemData.ItemDependency == null)
            {
                Debug.LogError($"ItemDependency is null on {itemData.ItemName}!");
                return;
            }

            itemDependency = itemData.ItemDependency.Dependency;

            if (itemDependency == null)
            {
                Debug.LogError($"Dependency type is null on {itemData.ItemName}!");
                return;
            }

            // Find first empty slot
            for (int i = 0; i < Items.Length; i++)
            {
                if (Items[i] == null)
                {
                    // Create new child GameObject under ItemGenerator
                    Items[i] = new GameObject(itemData.ItemName);
                    Items[i].transform.SetParent(transform);
                    Items[i].transform.localPosition = Vector3.zero;

                    // Add the item component
                    var item = Items[i].AddComponent(itemDependency) as Item;

                    if (item == null)
                    {
                        Debug.LogError($"Failed to add component {itemDependency.Name} as Item!");
                        Destroy(Items[i]);
                        Items[i] = null;
                        return;
                    }

                    // Pass the D_Item reference to the Item component
                    item.item = itemData;
                    item.Initialize();
                    itemComponent = item;

                    Debug.Log($"Item '{itemData.ItemName}' generated successfully in slot {i}");
                    return;
                }
            }

            Debug.LogWarning($"Cannot add item '{itemData.ItemName}' - all slots are full!");
        }

        private void OnDestroy()
        {
            if (inventory != null)
            {
                inventory.OnItemAdded -= HandleItemAdded;
            }
        }
    }
}
