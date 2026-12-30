using System;
using UnityEngine;

namespace Powerfish.SpawnerSystem
{
    /// <summary>
    /// Spawns enemies in the game world with the rule which enemies are chosen to spawn via the inspector.
    /// </summary>
    public class EntitySpawner : Spawner
    {
        public static EntitySpawner Instance { get; private set; }

        public event Action<Powerfish.EntitySystem.Entity> OnSpawnEnemy;
        public EntitySpawnManager EntitySpawnManager;

        protected override void Awake()
        {
            base.Awake();

            // Check singleton instance
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        public void SpawnEntity(Powerfish.EntitySystem.Entity entity, Vector2 spawnPosition)
        {
            EntitySpawnManager.ExecuteSpawnMethod(
                entity,
                spawnPosition,
                Vector3.forward,
                ObjectPools,
                OnSpawnEnemy,
                SpawnParent
            );

            spawnCount++;
        }

        protected override void InitializeSpawnParent()
        {
            // Create a parent object for organizing spawned enemy entities in the hierarchy
            SpawnParent = new GameObject("EnemyParent").transform;
        }

        protected override void InitializeSpawnManager()
        {
            EntitySpawnManager = new EntitySpawnManager();
        }
    }
}