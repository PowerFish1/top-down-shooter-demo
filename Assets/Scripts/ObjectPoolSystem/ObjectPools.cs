using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Powerfish.ObjectPoolSystem
{
    public class ObjectPools
    {
        private readonly Dictionary<string, ObjectPool> pools = new Dictionary<string, ObjectPool>();

        /// <summary>
        /// Retrieves an object pool for the specified prefab. If the pool does not exist, it creates a new one with the given prefab and initial count.
        /// </summary>
        public ObjectPool<T> GetPool<T>(T prefab, int startCount = 1, bool isPersistent = false) where T : Component
        {
            if (!pools.ContainsKey(prefab.name))
            {
                pools[prefab.name] = new ObjectPool<T>(prefab, startCount, isPersistent);
            }
            return (ObjectPool<T>)pools[prefab.name];
        }

        /// <summary>
        /// Retrieves an object from the pool for the specified prefab. If the pool does not exist, it creates a new one with the given prefab and initial count.
        /// </summary>
        public T GetObject<T>(T prefab, int startCount = 1, bool isPersistent = false) where T : Component
        {
            return GetPool(prefab, startCount, isPersistent).GetObject(isPersistent);
        }

        /// <summary>
        /// Returns an object to its pool.
        /// </summary>
        public void ReturnObject<T>(T objct) where T : Component
        {
            if (pools.ContainsKey(objct.name.Replace("(Clone)", "").Trim()))
            {
                var objctPool = (ObjectPool<T>)pools[objct.name.Replace("(Clone)", "").Trim()];
                objctPool.ReturnObject(objct);
            }
        }

        /// <summary>
        /// Return an entire batch of Components back to their pool in one call.
        /// All items in the list must be the same prefab type.
        /// </summary>
        public void ReturnObjects<T>(IEnumerable<T> items) where T : Component
        {
            if (items == null) return;
            
            // find first non‐null to identify the pool key
            T first = items.FirstOrDefault(i => i != null);
            if (first == null) return;

            // strip “(Clone)” etc.
            string key = first.name.Replace("(Clone)", "").Trim();
            if (!pools.TryGetValue(key, out var rawPool))
                return;

            ((ObjectPool<T>)rawPool).ReturnObjects(items);
        }


        /// <summary>
        /// Returns all active objects back to their respective pools.
        /// </summary>
        public void ReturnAllObjects()
        {
            foreach (var pool in pools.Values)
            {
                pool.ReturnAllActiveObjects();
            }
        }

        /// <summary>
        /// Cleans up all pools except those in keepThese.
        /// </summary>
        public void Cleanup(HashSet<string> keepThese)
        {
            List<string> toRemove = new List<string>();
            foreach (var key in pools.Keys)
            {
                if (!keepThese.Contains(key))
                {
                    toRemove.Add(key);
                }
            }
            foreach (var key in toRemove)
            {
                pools[key].Release();
                pools.Remove(key);
            }
        }

        /// <summary>
        /// Releases all pools and clears the dictionary.
        /// </summary>
        public void Release()
        {
            foreach (var pool in pools.Values)
            {
                pool.Release();
            }
            pools.Clear();
        }

        /// <summary>
        /// For the given prefab, returns the number of active objects in the pool.
        /// </summary>
        public int GetActiveObjectCount<T>(T prefab) where T : Component
        {
            if (pools.TryGetValue(prefab.name, out var pool))
            {
                if (pool is ObjectPool<T> typedPool)
                {
                    return typedPool.ActiveObjectCount;
                }
            }
            return 0;
        }

        /// <summary>
        /// Gets the total number of pools currently managed.
        /// </summary>
        /// <returns>The total count of pools.</returns>
        public int GetTotalPoolCount()
        {
            return pools.Count;
        }
    }
}