using Powerfish.CollectableSystem;
using System;
using UnityEngine;

namespace Powerfish.SpawnerSystem
{
    public class CollectableSpawner : Spawner
    {
        public static CollectableSpawner Instance { get; private set; }

        public event Action<Collectable> OnSpawnCollectable;

        private CollectableSpawnManager collectableSpawnManager;

        [field: SerializeField] public GameObject GoldCollectablePrefab { get; private set; }
        [field: SerializeField] public GameObject ItemCollectablePrefab { get; private set; }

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

        public void SpawnCollectable(Powerfish.CollectableSystem.Collectable collectable, Vector2 spawnPosition)
        {
            collectableSpawnManager.ExecuteSpawnMethod(
                collectable,
                spawnPosition,
                Vector3.forward,
                ObjectPools,
                OnSpawnCollectable,
                SpawnParent
            );
            spawnCount++;
        }


        protected override void InitializeSpawnManager()
        {
            collectableSpawnManager = new CollectableSpawnManager();
        }

        protected override void InitializeSpawnParent()
        {
            SpawnParent = new GameObject("CollectableParent").transform;
        }
    }
}
