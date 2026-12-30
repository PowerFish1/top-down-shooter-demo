using Powerfish.CollectableSystem.Data;
using Powerfish.ObjectPoolSystem;
using System;
using UnityEngine;

namespace Powerfish.CollectableSystem
{
    /// <summary>
    /// This is the base class for all the collectable items in the game. Every collectable item should inherit from this class.
    /// /// It handles the collection of the item and the initialization of the item.
    /// </summary>
    [RequireComponent(typeof(ObjectPoolItem))]
    [RequireComponent(typeof(SpriteRenderer))]
    public abstract class Collectable : MonoBehaviour, ICollectable
    {
        [SerializeField] private D_Collectable collectableData;

        public event Action OnCollectItem;
        public event Action OnInitialize;

        protected ObjectPoolItem PoolItem { get; private set; }
        private SpriteRenderer spriteRenderer;

        // Collect the item
        public virtual void HandleCollected(GameObject collector)
        {
            PoolItem = GetComponent<ObjectPoolItem>();
            OnCollectItem?.Invoke();
            PoolItem.ReturnItem();
        }

        public virtual void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Collector"))
            {
                HandleCollected(collision.gameObject);
            }
        }

        public void Initialize()
        {
            PoolItem = GetComponent<ObjectPoolItem>();
            spriteRenderer = GetComponent<SpriteRenderer>();

            spriteRenderer.sprite = collectableData.CollectableIcon;

            OnInitialize?.Invoke();
        }
    }
}
