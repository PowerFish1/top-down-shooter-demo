using Powerfish.ObjectPoolSystem;
using System;
using UnityEngine;

namespace Powerfish.SpawnerSystem
{
    public class EntitySpawnManager
    {
        private Powerfish.EntitySystem.Entity currentEntity;
        private Vector2 _spawnPosition;
        private Vector3 _spawnDirection;

        public void ExecuteSpawnMethod
            (
            Powerfish.EntitySystem.Entity entity,
            Vector2 spawnPosition,
            Vector3 spawnDirection,
            ObjectPools objectPools,
            Action<Powerfish.EntitySystem.Entity> OnSpawnEntity,
            Transform parent // Added parent to organize spawned entities
            )
        {
            SpawnObject(entity, spawnPosition, spawnDirection, objectPools, OnSpawnEntity, parent);
        }

        public void SpawnObject
            (
            Powerfish.EntitySystem.Entity entity,
            Vector2 spawnPosition,
            Vector3 spawnDirection,
            ObjectPools objectPools,
            Action<Powerfish.EntitySystem.Entity> OnSpawnEntity,
            Transform parent // Added parent to organize spawned entities
            )
        {
            SetSpawnPositionAndDirection(spawnPosition, spawnDirection);
            GetObjectAndSetSpawnPosition(entity, objectPools, parent); // Pass parent to set the parent
            InitializeEntity(entity, OnSpawnEntity);
        }

        private void SetSpawnPositionAndDirection(Vector2 referencePosition, Vector3 referenceDirection)
        {
            _spawnPosition = referencePosition;
            _spawnPosition.Set(_spawnPosition.x, _spawnPosition.y);

            _spawnDirection.Set(referenceDirection.x, referenceDirection.y, referenceDirection.z);
        }

        private void GetObjectAndSetSpawnPosition(Powerfish.EntitySystem.Entity entity, ObjectPools objectPools, Transform parent)
        {
            currentEntity = objectPools.GetObject(entity);

            currentEntity.transform.position = _spawnPosition;
            currentEntity.transform.SetParent(parent); // Set the parent of the spawned entity

            var angle = Mathf.Atan2(_spawnDirection.y, _spawnDirection.x) * Mathf.Rad2Deg;

            currentEntity.transform.rotation = Quaternion.AngleAxis(angle, _spawnDirection);
        }

        private void InitializeEntity(Powerfish.EntitySystem.Entity entity, Action<Powerfish.EntitySystem.Entity> OnSpawnEntity)
        {
            entity.Initialize();

            OnSpawnEntity?.Invoke(entity);
        }
    }
}
