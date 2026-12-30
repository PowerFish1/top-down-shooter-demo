using System;
using Powerfish.ObjectPoolSystem;
using Powerfish.WeaponSystem.WeaponComponents;
using UnityEngine;

namespace Powerfish.ProjectileSystem
{
    /*
     * This is the base ProjectileSpawnManager class, or, the Default spawn method. It simply spawns a projectile as requested and does nothing else.
     *
     * A strategy is an encapsulated algorithm for doing something. By encapsulating it like this, it means we can swap out our logic at runtime.
    */

    public static class ProjectileSpawnManager
    {
        // The function used to initiate the strategy
        public static void ExecuteSpawnMethod
            (
            ProjectileSpawnInfo projectileSpawnInfo,
            Vector3 spawnerPosition,
            Vector2 facingDirection,
            CoreSystem.CoreComponents.Stats stats,
            ObjectPools objectPools,
            Action<Projectile> OnSpawnProjectile
            )
        {
            // Simply spawns one projectile based on the passed in parameters
            SpawnProjectile(projectileSpawnInfo, projectileSpawnInfo.Direction, spawnerPosition, facingDirection, stats, objectPools, OnSpawnProjectile);
        }

        private static void SpawnProjectile
            (
            ProjectileSpawnInfo projectileSpawnInfo,
            Vector2 spawnDirection,
            Vector3 spawnerPosition,
            Vector2 facingDirection,
            CoreSystem.CoreComponents.Stats stats,
            ObjectPools objectPools,
            Action<Projectile> OnSpawnProjectile
            )
        {
            // Spawn the projectile
            var spawnPosition = SetSpawnPosition(spawnerPosition, projectileSpawnInfo.Offset, facingDirection);
            var spawnDirectionCalculated = SetSpawnDirection(projectileSpawnInfo, spawnDirection, facingDirection);
            var currentProjectile = GetProjectileAndSetPositionAndRotation(objectPools, projectileSpawnInfo.ProjectilePrefab, spawnPosition, spawnDirectionCalculated);
            InitializeProjectile(currentProjectile, projectileSpawnInfo, stats, OnSpawnProjectile);
        }

        private static Vector2 SetSpawnPosition(Vector2 referencePosition, Vector2 offset, Vector2 facingDirection)
        {
            // Add offset to player position, accounting for FacingDirection
            var spawnPosition = referencePosition;

            spawnPosition.Set
                (
                spawnPosition.x + offset.x * facingDirection.x,
                spawnPosition.y + offset.y * facingDirection.y
                );

            return spawnPosition;
        }

        private static Vector2 SetSpawnDirection(ProjectileSpawnInfo projectileSpawnInfo, Vector2 direction, Vector2 facingDirection)
        {
            // Change spawn direction based on FacingDirection
            var spawnDirection = new Vector2(direction.x * facingDirection.x, direction.y * facingDirection.y);

            projectileSpawnInfo.MovementDataPackage.MovementDirection = spawnDirection;

            return spawnDirection;
        }

        private static Projectile GetProjectileAndSetPositionAndRotation(ObjectPools objectPools, Projectile prefab, Vector2 spawnPosition, Vector2 spawnDirection)
        {
            // Get a projectile from the object pool
            var currentProjectile = objectPools.GetObject(prefab);

            // Set the position and other related information
            currentProjectile.transform.position = spawnPosition;

            var angle = Mathf.Atan2(spawnDirection.y, spawnDirection.x) * Mathf.Rad2Deg;
            currentProjectile.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

            return currentProjectile;
        }

        private static void InitializeProjectile(Projectile currentProjectile, ProjectileSpawnInfo projectileSpawnInfo, CoreSystem.CoreComponents.Stats stats, Action<Projectile> OnSpawnProjectile)
        {
            // Reset projectile from the pool
            currentProjectile.Reset();

            // DATA PACKAGES
            // Damage
            projectileSpawnInfo.DamageDataPackage.SetDamageData(stats.Damage.CurrentValue);
            currentProjectile.SendDataPackage(projectileSpawnInfo.DamageDataPackage);

            // Knockback
            projectileSpawnInfo.KnockbackDataPackage.SetKnocbackData(stats.Knockback.CurrentValue);
            currentProjectile.SendDataPackage(projectileSpawnInfo.KnockbackDataPackage);

            // Armor Penetrate
            projectileSpawnInfo.ArmorPenetrateDataPackage.SetArmorPenetrateData(stats.ArmorPenetration.CurrentValue);
            currentProjectile.SendDataPackage(projectileSpawnInfo.ArmorPenetrateDataPackage);

            // Send through all other data packages
            currentProjectile.SendDataPackage(projectileSpawnInfo.BlastDataPackage);
            currentProjectile.SendDataPackage(projectileSpawnInfo.PierceDataPackage);
            currentProjectile.SendDataPackage(projectileSpawnInfo.SpriteDataPackage);
            currentProjectile.SendDataPackage(projectileSpawnInfo.LifeTimeDataPackage);
            currentProjectile.SendDataPackage(projectileSpawnInfo.MovementDataPackage);

            // Broadcast new projectile has been spawned so other components can pass through data packages
            OnSpawnProjectile?.Invoke(currentProjectile);

            // Initialize the projectile
            currentProjectile.Initialize();
        }
    }
}
