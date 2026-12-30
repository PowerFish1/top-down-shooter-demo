using Powerfish.CoreSystem;
using Powerfish.ObjectPoolSystem;
using Powerfish.ProjectileSystem;
using Powerfish.WeaponSystem.WeaponComponents;
using System;
using UnityEngine;

public class ProjectileSpawnManager
{
    // Working variables
    private Vector2 spawnPosition;
    private Vector2 spawnDirection;
    private Projectile currentProjectile;

    // The function used to initiate the strategy
    public void ExecuteSpawnMethod
        (
        ProjectileSpawnInfo projectileSpawnInfo,
        Vector3 spawnerPosition,
        Vector2 facingDirection,
        Powerfish.CoreSystem.CoreComponents.Stats stats,
        ObjectPools objectPools,
        Core sourceCore,
        Action<Projectile> OnSpawnProjectile,
        Transform parent // Added parameter for parent
        )
    {
        // Simply spawns one projectile based on the passed in parameters
        SpawnProjectile(projectileSpawnInfo, projectileSpawnInfo.Direction, spawnerPosition, facingDirection, stats, objectPools, sourceCore, OnSpawnProjectile, parent);
    }

    private void SpawnProjectile
        (
        ProjectileSpawnInfo projectileSpawnInfo,
        Vector2 spawnDirection,
        Vector3 spawnerPosition,
        Vector2 facingDirection,
        Powerfish.CoreSystem.CoreComponents.Stats stats,
        ObjectPools objectPools,
        Core sourceCore,
        Action<Projectile> OnSpawnProjectile,
        Transform parent // Added parameter for parent
        )
    {
        // Spawn the projectile
        SetSpawnPosition(spawnerPosition, projectileSpawnInfo.Offset, facingDirection);
        SetSpawnDirection(projectileSpawnInfo, spawnDirection, facingDirection);
        GetProjectileAndSetPositionAndRotation(objectPools, projectileSpawnInfo.ProjectilePrefab, parent); // Pass parent here
        InitializeProjectile(projectileSpawnInfo, stats, sourceCore, OnSpawnProjectile);
    }

    private void SetSpawnPosition(Vector2 referencePosition, Vector2 offset, Vector2 facingDirection)
    {
        // Add offset to player position, accounting for FacingDirection
        spawnPosition = referencePosition;

        spawnPosition.Set
            (
            spawnPosition.x + offset.x * facingDirection.x,
            spawnPosition.y + offset.y * facingDirection.y
            );
    }

    private void SetSpawnDirection(ProjectileSpawnInfo projectileSpawnInfo, Vector2 direction, Vector2 facingDirection)
    {
        // Change spawn direction based on FacingDirection
        spawnDirection.Set(direction.x * facingDirection.x, direction.y * facingDirection.y);

        projectileSpawnInfo.MovementDataPackage.MovementDirection = spawnDirection;
    }

    private void GetProjectileAndSetPositionAndRotation(ObjectPools objectPools, Projectile prefab, Transform parent)
    {
        // Get a projectile from the object pool
        currentProjectile = objectPools.GetObject(prefab);

        // Set the position and other related information
        currentProjectile.transform.position = spawnPosition;
        currentProjectile.transform.SetParent(parent); // Set the parent of the spawned projectile

        var angle = Mathf.Atan2(spawnDirection.y, spawnDirection.x) * Mathf.Rad2Deg;
        currentProjectile.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    private void InitializeProjectile(ProjectileSpawnInfo projectileSpawnInfo, Powerfish.CoreSystem.CoreComponents.Stats stats, Core sourceCore, Action<Projectile> OnSpawnProjectile)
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

        currentProjectile.Source = sourceCore;

        // Broadcast new projectile has been spawned so other components can pass through data packages
        OnSpawnProjectile?.Invoke(currentProjectile);

        // Initialize the projectile
        currentProjectile.Initialize();
    }
}