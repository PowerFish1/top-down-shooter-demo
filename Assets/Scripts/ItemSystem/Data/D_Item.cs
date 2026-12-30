using Powerfish.ItemSystem.Items;
using System;
using UnityEngine;

namespace Powerfish.ItemSystem.Data
{
    [CreateAssetMenu(fileName = "D_Item", menuName = "Data/Item Data/Item Data")]
    public class D_Item : ScriptableObject
    {
        [field: Header("Item Info")]
        [field: SerializeField] public string ItemName { get; private set; }
        [field: SerializeField] public Sprite ItemIcon { get; private set; }
        [field: SerializeField, TextArea(3, 5)] public string Description { get; private set; }

        [field: SerializeField] public ItemRarity Rarity { get; private set; }
        [field: SerializeField] public ItemType Type { get; private set; }

        [field: Header("Item Configure")]
        [field: SerializeReference] public ItemDependency ItemDependency { get; private set; }


        public T GetItemDependency<T>() where T : ItemDependency
        {
            return ItemDependency as T;
        }

        /// <summary>
        /// Sets the ItemDependency for this item
        /// </summary>
        public void SetItemDependency(ItemDependency dependency)
        {
            ItemDependency = dependency;
        }
    }

    public enum ItemRarity
    {
        Common,
        Rare,
        Epic,
        Legendary
    }

    public enum ItemType
    {
        Offensive,
        Defensive,
        Utility,
        Special
    }
}
