using Powerfish.CollectableSystem;
using Powerfish.ObjectPoolSystem;
using System;
using UnityEngine;

namespace Powerfish.SpawnerSystem
{
    public class CollectableSpawnManager
    {
        private Collectable currentCollectable;
        private Vector2 spawnPosition;
        private Vector3 spawnDirection;

        public virtual void ExecuteSpawnMethod
            (
            Collectable collectable,
            Vector2 spawnPosition,
            Vector3 spawnDirection,
            ObjectPools objectPools,
            Action<Collectable> OnSpawnCollectable,
            Transform parent // Added parent to organize spawned objects
            )
        {
            SpawnObject(collectable, spawnPosition, spawnDirection, objectPools, OnSpawnCollectable, parent);
        }

        public virtual void SpawnObject
            (
            Collectable collectable,
            Vector2 spawnPosition,
            Vector3 spawnDirection,
            ObjectPools objectPools,
            Action<Collectable> OnSpawnCollectable,
            Transform parent // Added parent to organize spawned objects
            )
        {
            SetSpawnPositionAndDirection(spawnPosition, spawnDirection);
            GetObjectAndSetSpawnPosition(collectable, objectPools, parent); // Pass parent to set the parent
            InitializeCollectable(collectable, OnSpawnCollectable);
        }

        private void SetSpawnPositionAndDirection(Vector2 referencePosition, Vector3 referenceDirection)
        {
            spawnPosition = referencePosition;
            spawnPosition.Set(spawnPosition.x, spawnPosition.y);

            spawnDirection.Set(referenceDirection.x, referenceDirection.y, referenceDirection.z);
        }

        private void GetObjectAndSetSpawnPosition(Collectable collectable, ObjectPools objectPools, Transform parent)
        {
            currentCollectable = objectPools.GetObject(collectable);

            currentCollectable.transform.position = spawnPosition;
            currentCollectable.transform.SetParent(parent); // Set the parent of the spawned object

            var angle = Mathf.Atan2(spawnDirection.y, spawnDirection.x) * Mathf.Rad2Deg;

            currentCollectable.transform.rotation = Quaternion.AngleAxis(angle, spawnDirection);
        }

        private void InitializeCollectable(Collectable collectable, Action<Collectable> OnSpawnCollectable)
        {
            OnSpawnCollectable?.Invoke(collectable);

            currentCollectable.Initialize();
        }
    }
}
