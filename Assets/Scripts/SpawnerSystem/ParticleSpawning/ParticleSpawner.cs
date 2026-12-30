using UnityEngine;

namespace Powerfish.SpawnerSystem
{
    public class ParticleSpawner : Spawner
    {
        public static ParticleSpawner Instance { get; private set; }

        public ParticleSpawnManager ParticleSpawnManager;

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


        public void SpawnParticle(Particle particle, Vector2 spawnPosition)
        {
            ParticleSpawnManager.ExecuteSpawnMethod(
                particle,
                spawnPosition,
                Vector3.forward,
                ObjectPools,
                SpawnParent
            );

            spawnCount++;
        }

        protected override void InitializeSpawnParent()
        {
            // Create a parent object for organizing spawned enemy entities in the hierarchy
            SpawnParent = new GameObject("ParticleParent").transform;
        }

        protected override void InitializeSpawnManager()
        {
            ParticleSpawnManager = new ParticleSpawnManager();
        }
    }
}
