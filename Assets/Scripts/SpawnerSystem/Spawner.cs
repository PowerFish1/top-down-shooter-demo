using Powerfish.ObjectPoolSystem;
using Powerfish.SpawnerSystem.Data;
using UnityEngine;

namespace Powerfish.SpawnerSystem
{
    /// <summary>
    /// Base spawner class that provides common spawning functionality.
    /// </summary>
    public abstract class Spawner : MonoBehaviour
    {
        [field: Header("Spawner Settings"), SerializeField] public D_Spawner SpawnerData { get; protected set; }

        public bool IsSpawnerActive { get; protected set; } = true; // Flag to control spawner activity

        public Transform SpawnParent { get; protected set; } // Parent Transform for organizing

        public ObjectPools ObjectPools => PoolManager.Instance.MainPools;

        protected int spawnCount = 0; // Number of spawned objects
        

        protected virtual void Awake()
        {
            InitializeSpawnParent();
            InitializeSpawnManager();
        }

        public void SetSpawnerSettings(D_Spawner spawnerData)
        {
            SpawnerData = spawnerData;
        }

        protected abstract void InitializeSpawnParent();
        protected abstract void InitializeSpawnManager();
    }
}