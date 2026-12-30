using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.ObjectPoolSystem
{
    /*
     * Abstract definition of the generic object pool class. It allows us to call the Release function without having to know
     * the specific type of the object pool is responsible for storing. In the ObjectPools class we also use it in the dictionary
     * of object pools.
    */
    public abstract class ObjectPool
    {

        public abstract void Release();
        public abstract void ReturnObject(Component component);
        public abstract void ReturnAllActiveObjects();
    }

    /*
     * Generic definition of ObjectPool. It is generic so that we can define the specific object we are interested in interacting with.
     * For example, we will have many different projectile prefabs with different components attach to it, but the only component we are
     * interested in working with when we spawn a projectile, is the Projectile component attached to it. So instead of returning the GameObject
     * and having to call GetComponent every time we want to interact with the Projectile, we can just return the Projectile.
    */
    public class ObjectPool<T> : ObjectPool where T : Component
    {
        /*
         * When the pool is created we pass in the prefab that should be used to create new components. Remember that prefabs
         * can be stored as any of the components attach to it and does not have to be stored in a GameObject variable
        */
        private readonly T prefab;

        // The inactive object we can return when one is requested
        private readonly Queue<T> pool = new Queue<T>();

        // All the objects that are part of this pool. Inactive and active, if they have a component that implements the IObjectPoolItem interface.
        private readonly List<IObjectPoolItem> allPoolObjects = new List<IObjectPoolItem>();

        // Track active objects to facilitate returning all at once
        private readonly HashSet<T> activeObjects = new HashSet<T>();

        public int ActiveObjectCount => activeObjects.Count;

        public event System.Action<T> OnObjectReturned; // Event to notify when an object is returned to the pool

        // Constructor. Defines the prefab and initializes some components.
        public ObjectPool(T prefab, int startCount = 1, bool isPersistent = false)
        {
            this.prefab = prefab;

            for (var i = 0; i < startCount; i++)
            {
                var objct = InstantiateNewObject(isPersistent);
                if (!isPersistent)
                {
                    objct.gameObject.SetActive(false); // Deactivate pooled objects
                    pool.Enqueue(objct);
                }
                else
                {
                    // Persistent objects should also start inactive until explicitly requested
                    objct.gameObject.SetActive(false);
                    Debug.Log($"ObjectPool: Persistent object {objct.name} created but set inactive");
                }
            }
        }

        // Instantiates a new component when needed
        private T InstantiateNewObject(bool isPersistent = false)
        {
            var objct = Object.Instantiate(prefab);
            objct.name = prefab.name;

            if (isPersistent)
            {
                var poolManager = GameObject.Find("PoolManager");
                if (poolManager == null)
                {
                    poolManager = GameObject.Find("PoolManager(Clone)");
                }
                if (poolManager == null)
                {
                    poolManager = GameObject.Find("PoolManager(Clone)");
                    Debug.LogError("PoolManager object not found in the scene.");
                    return objct;
                }

                var persistentObjects = poolManager.transform.Find("PersistentObjects");
                if (persistentObjects == null)
                {
                    persistentObjects = new GameObject("PersistentObjects").transform;
                    persistentObjects.SetParent(poolManager.transform);
                }

                objct.transform.SetParent(persistentObjects);
            }

            if (!objct.TryGetComponent<IObjectPoolItem>(out var objectPoolItem))
            {
                Debug.LogWarning($"{objct.name} does not have a component that implements the IObjectPoolItem interface.");
                return objct;
            }

            // If object has the IObjectPoolItem interface, set this ObjectPool as its pool and store in list.
            objectPoolItem.SetObjectPool(this, objct);
            allPoolObjects.Add(objectPoolItem);

            return objct;
        }

        public T GetObject(bool isPersistent = false)
        {
            T objct;

            // For persistent objects, always create a new one (don't reuse from pool)
            if (isPersistent)
            {
                objct = InstantiateNewObject(isPersistent);
            }
            else
            {
                // Try to get item from the queue. TryDequeue returns true if object available and false if not.
                if (!pool.TryDequeue(out objct))
                {
                    objct = InstantiateNewObject(isPersistent);
                }
            }

            // If available, activate and return
            objct.gameObject.SetActive(true);
            activeObjects.Add(objct);
            return objct;
        }

        // Return object to the queue. Usually called from the component that implements the IObjectPoolItem interface.
        public override void ReturnObject(Component component)
        {
            if (component is not T compObjct)
                return;
           
            compObjct.gameObject.SetActive(false);
            activeObjects.Remove(compObjct);
            OnObjectReturned?.Invoke(compObjct); // Notify subscribers that an object has been returned
            pool.Enqueue(compObjct);
        }

        // Return all active objects to the pool
        public override void ReturnAllActiveObjects()
        {
            // Create a temporary list to avoid modification during iteration
            var objectsToReturn = new List<T>(activeObjects);


            foreach (var obj in objectsToReturn)
            {
                // Try to return via IObjectPoolItem interface first
                if (obj.TryGetComponent<IObjectPoolItem>(out var poolItem))
                {
                    poolItem.ReturnItem(0f);
                }
                else
                {
                    // Fall back to direct return
                    ReturnObject(obj);
                }
            }
        }

        /// <summary>
    /// Return a whole batch of objects to this pool at once.
    /// Objects are deactivated and removed from activeObjects,
    /// then enqueued together so they don’t immediately
    /// bounce back out on the next GetObject().
    /// </summary>
    public void ReturnObjects(IEnumerable<T> items)
    {
        // collect valid ones
        var toEnqueue = new List<T>();
        foreach (var item in items)
        {
            if (item == null) continue;
            if (activeObjects.Remove(item))
            {
                item.gameObject.SetActive(false);
                toEnqueue.Add(item);
            }
        }

        // enqueue them all in one go
        foreach (var item in toEnqueue)
            pool.Enqueue(item);
    }


        /*
         * Call when ObjectPool is no longer needed. Destroy all inactive object and release active ones. Releases active objects
         * should destroy self when it attempts to return to pool
        */
        public override void Release()
        {
            ReturnAllActiveObjects();

            foreach (var objct in pool)
            {
                allPoolObjects.Remove(objct.GetComponent<IObjectPoolItem>());
                Object.Destroy(objct.gameObject);
            }

            // Make a copy of active objects before iterating
            var activeObjectsCopy = new List<T>(activeObjects);
            foreach (var objct in activeObjectsCopy)
            {
                if (objct == null) continue;

                var poolItem = objct.GetComponent<IObjectPoolItem>();
                if (poolItem != null)
                {
                    allPoolObjects.Remove(poolItem);
                    poolItem.Release();
                }
                else
                {
                    Object.Destroy(objct.gameObject);
                }
            }

            pool.Clear();
            activeObjects.Clear();
            allPoolObjects.Clear();
        }
    }
}