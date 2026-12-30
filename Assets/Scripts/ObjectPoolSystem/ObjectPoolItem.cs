using System.Collections;
using UnityEngine;

namespace Powerfish.ObjectPoolSystem
{
    // Implementation of the IObjectPoolItem interface that can be used in most cases.
    public class ObjectPoolItem : MonoBehaviour, IObjectPoolItem
    {
        private ObjectPool objectPool;
        private Component component;
        private bool isAttached = false;

        // Item pool'a döndüðünde tetiklenecek event
        public event System.Action<ObjectPoolItem> ItemReturned;

        // Other components can call this to return object to pool, either immediately or with a delay
        public void ReturnItem(float delay = 0f)
        {
            if (delay > 0)
            {
                StartCoroutine(ReturnItemWithDelay(delay));
                return;
            }

            ReturnItemToPool();
        }

        private void ReturnItemToPool()
        {
            bool returnedToPool = false;
            // If pool reference is set, return to pool
            if (objectPool != null)
            {
                objectPool.ReturnObject(component);
                returnedToPool = true;
            }
            // If not, destroy object
            else
            {
                Destroy(gameObject);
            }

            if (returnedToPool)
            {
                ItemReturned?.Invoke(this);
            }
        }

        private IEnumerator ReturnItemWithDelay(float delay)
        {
            yield return new WaitForSeconds(delay);

            ReturnItemToPool();
        }

        public void SetObjectPool<T>(ObjectPool pool, T comp) where T : Component
        {
            objectPool = pool;
            // Reference the object that the pool is actually interested in so we can return it
            component = GetComponent(comp.GetType());
        }

        public void Release()
        {
            objectPool = null;
        }

        private void OnDisable()
        {
            StopAllCoroutines();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Damageable"))
            {
                // If the object is damageable, return to pool
                ReturnItem();
            }
            else
            {
                // If not, attach to the object
                isAttached = true;
                transform.SetParent(collision.transform);
                GetComponent<Collider>().enabled = false;
                GetComponent<Rigidbody>().isKinematic = true;
            }
        }

        private void Update()
        {
            if (isAttached && transform.parent == null)
            {
                // If the attached object is destroyed, return to pool
                ReturnItem();
            }
        }
    }
}