using Powerfish.ItemSystem;
using Powerfish.ItemSystem.Data;
using Powerfish.WeaponSystem.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Powerfish.CoreSystem.CoreComponents
{
    public class Inventory : CoreComponent
    {
        // Weapon
        [field: SerializeField] public D_Weapon WeaponData { get; private set; }
        public event Action<D_Weapon> OnWeaponDataChanged;
        public event Action OnWeaponCleared;

        // Items
        [field: SerializeField] public D_Item[] ItemDatas { get; private set; } = new D_Item[2];
        public event Action<D_Item> OnItemAdded;
        public event Action<D_Item> OnItemRemoved;
        public event Action OnInventoryCleared;

        public const int MaxItems = 2;

        protected override void Awake()
        {
            base.Awake();
        }

        #region Weapon
        // Collecting Weapons
        public void TrySetWeapon(int index, D_Weapon weaponData)
        {
            WeaponData = weaponData;
            OnWeaponDataChanged?.Invoke(weaponData);
        }

        // Getting Weapons
        public D_Weapon TryGetWeapon()
        {
            return WeaponData;
        }
        #endregion

        #region Items
        // Collecting Items
        public bool TryAddItem(D_Item itemData)
        {
            for (int i = 0; i < ItemDatas.Length; i++)
            {
                if (ItemDatas[i] == null)
                {
                    ItemDatas[i] = itemData;
                    OnItemAdded?.Invoke(itemData);
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Get all items in the inventory (non-null items only)
        /// </summary>
        public List<D_Item> GetAllItems()
        {
            return ItemDatas.Where(item => item != null).ToList();
        }

        /// <summary>
        /// Get the number of items currently in inventory
        /// </summary>
        public int GetItemCount()
        {
            return ItemDatas.Count(item => item != null);
        }

        /// <summary>
        /// Check if inventory has any items
        /// </summary>
        public bool HasItems()
        {
            return ItemDatas.Any(item => item != null);
        }

        /// <summary>
        /// Remove a specific item from inventory
        /// </summary>
        public bool RemoveItem(D_Item itemData)
        {
            for (int i = 0; i < ItemDatas.Length; i++)
            {
                if (ItemDatas[i] == itemData)
                {
                    ItemDatas[i] = null;
                    OnItemRemoved?.Invoke(itemData);
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Clear all items from inventory
        /// </summary>
        public void ClearItems()
        {
            for (int i = 0; i < ItemDatas.Length; i++)
            {
                if (ItemDatas[i] != null)
                {
                    var item = ItemDatas[i];
                    ItemDatas[i] = null;
                    OnItemRemoved?.Invoke(item);
                }
            }
            Debug.Log("All items cleared from inventory");
        }
        #endregion

        #region Weapon Management
        /// <summary>
        /// Check if inventory has a weapon
        /// </summary>
        public bool HasWeapon()
        {
            return WeaponData != null;
        }

        /// <summary>
        /// Clear weapon from inventory
        /// </summary>
        public void ClearWeapon()
        {
            if (WeaponData != null)
            {
                var previousWeapon = WeaponData;
                WeaponData = null;
                OnWeaponCleared?.Invoke();
            }
        }
        #endregion

        #region Full Inventory Management
        /// <summary>
        /// Clear entire inventory (both items and weapon)
        /// </summary>
        public void ClearInventory()
        {
            ClearItems();
            ClearWeapon();
            OnInventoryCleared?.Invoke();
        }

        /// <summary>
        /// Get total count of all inventory contents (items + weapon)
        /// </summary>
        public int GetTotalInventoryCount()
        {
            int count = GetItemCount();
            if (HasWeapon()) count++;
            return count;
        }

        /// <summary>
        /// Check if inventory is completely empty
        /// </summary>
        public bool IsEmpty()
        {
            return !HasItems() && !HasWeapon();
        }
        #endregion
    }
}