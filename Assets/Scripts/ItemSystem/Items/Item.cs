using Powerfish.CoreSystem;
using Powerfish.ItemSystem.Data;
using UnityEngine;

namespace Powerfish.ItemSystem.Items
{
    /// <summary>
    /// Base class for items. Works exactly like WeaponComponent.
    /// </summary>
    public abstract class Item : MonoBehaviour
    {
        public D_Item item;
        protected Core core;
        protected bool isEquipped;

        public virtual void Initialize()
        {
            // Get Core from parent hierarchy
            core = transform.parent.parent.GetComponentInChildren<Core>();
        }

        protected virtual void Awake()
        {
        }

        protected virtual void Start()
        {
            HandleEquip();
        }

        public virtual void HandleEquip()
        {
            isEquipped = true;
        }

        public virtual void HandleUnequip()
        {
            isEquipped = false;
        }

        protected virtual void OnDestroy()
        {
            HandleUnequip();
        }
    }

    /// <summary>
    /// Generic Item with ItemDependency and ItemData support (like WeaponComponent<T1, T2>)
    /// </summary>
    public abstract class Item<T1, T2> : Item where T1 : ItemDependency<T2> where T2 : ItemData
    {
        protected T1 ItemDependency;
        protected T2 ItemData;

        public override void HandleEquip()
        {
            base.HandleEquip();

            if (ItemDependency != null)
            {
                ItemData = ItemDependency.GetItemData;
            }
        }

        public override void Initialize()
        {
            base.Initialize();

            if (item != null)
            {
                ItemDependency = item.GetItemDependency<T1>();
            }
        }
    }
}
