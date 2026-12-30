using Powerfish.ObjectPoolSystem;
using UnityEngine;

namespace Powerfish.SpawnerSystem
{
    public class ParticleSpawnManager
    {
        private Particle particle;
        private Vector2 _spawnPosition;
        private Vector3 _spawnDirection;

        public virtual void ExecuteSpawnMethod
            (
            Particle particle,
            Vector2 spawnPosition,
            Vector3 spawnDirection,
            ObjectPools objectPools,
            Transform parent // Added parent to organize spawned entities
            )
        {
            SpawnObject(particle, spawnPosition, spawnDirection, objectPools, parent);
        }

        public void SpawnObject
            (
            Particle particle,
            Vector2 spawnPosition,
            Vector3 spawnDirection,
            ObjectPools objectPools,
            Transform parent // Added parent to organize spawned entities
            )
        {
            SetSpawnPositionAndDirection(spawnPosition, spawnDirection);
            GetObjectAndSetSpawnPosition(particle, objectPools, parent); // Pass parent to set the parent
        }

        private void SetSpawnPositionAndDirection(Vector2 referencePosition, Vector3 referenceDirection)
        {
            _spawnPosition = referencePosition;
            _spawnPosition.Set(_spawnPosition.x, _spawnPosition.y);

            _spawnDirection.Set(referenceDirection.x, referenceDirection.y, referenceDirection.z);
        }

        private void GetObjectAndSetSpawnPosition(Particle particle, ObjectPools objectPools, Transform parent)
        {
            particle = objectPools.GetObject(particle);

            particle.transform.position = _spawnPosition;
            particle.transform.SetParent(parent); // Set the parent of the spawned entity

            var angle = Mathf.Atan2(_spawnDirection.y, _spawnDirection.x) * Mathf.Rad2Deg;

            particle.transform.rotation = Quaternion.AngleAxis(angle, _spawnDirection);
        }
    }
}
