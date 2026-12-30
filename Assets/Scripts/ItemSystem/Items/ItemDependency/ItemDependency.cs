using System;
using UnityEngine;

namespace Powerfish.ItemSystem.Items
{
    /// <summary>
    /// Base class for component data. Stores configuration values for ItemComponents.
    /// </summary>
    [Serializable]
    public abstract class ItemDependency
    {
        public Type Dependency { get; protected set; }

        public ItemDependency()
        {
            SetDependency();
        }

        protected abstract void SetDependency();

        public virtual void InitializeItemData()
        {

        }
    }

    public abstract class ItemDependency<T> : ItemDependency where T : ItemData
    {
        [SerializeField] private T itemData;
        // Use this to get the data of a specific attack. Accounts for components that repeats data for all attacks
        public T GetItemData => itemData;

        public override void InitializeItemData()
        {
            base.InitializeItemData();

        }
    }
}