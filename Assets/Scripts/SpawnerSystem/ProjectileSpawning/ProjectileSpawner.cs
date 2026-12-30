using UnityEngine;

namespace Powerfish.SpawnerSystem
{
    public class ProjectileSpawner : Spawner
    {
        public static ProjectileSpawner Instance { get; private set; }

        protected override void Awake()
        {
            base.Awake();

            // Check singleton instance
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        protected override void InitializeSpawnManager()
        {
            
        }

        protected override void InitializeSpawnParent()
        {
            SpawnParent = new GameObject("ProjectileParent").transform;
        }
    }
}
