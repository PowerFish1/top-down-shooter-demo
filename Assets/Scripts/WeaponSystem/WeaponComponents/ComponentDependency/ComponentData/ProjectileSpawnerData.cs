using Powerfish.ProjectileSystem;
using Powerfish.ProjectileSystem.DataPackages;
using System;
using UnityEngine;

namespace Powerfish.WeaponSystem.WeaponComponents
{
    [Serializable]
    public class ProjectileSpawnerData : ComponentData
    {
        // This is an array as each attack can spawn multiple projectiles
        [field: SerializeField] public ProjectileSpawnInfo[] SpawnInfos { get; private set; }
    }

    [Serializable]
    public struct ProjectileSpawnInfo
    {
        // Offset from the players transform
        [field: SerializeField] public Vector2 Offset { get; private set; }

        // Direction that the projectile spawns in, relative to the facing direction of the player
        [field: SerializeField] public Vector2 Direction { get; private set; }

        // The projectile prefab, notice that the type is Projectile and not Gameobject
        [field: SerializeField] public Projectile ProjectilePrefab { get; private set; }

        // The data to be passed to the projectile when it is spawned
        [field: SerializeField, HideInInspector] public DamageDataPackage DamageDataPackage { get; private set; }
        [field: SerializeField, HideInInspector] public KnockbackDataPackage KnockbackDataPackage { get; private set; }
        [field: SerializeField, HideInInspector] public ArmorPenetrateDataPackage ArmorPenetrateDataPackage { get; private set; }
        [field: SerializeField] public BlastDataPackage BlastDataPackage { get; private set; }
        [field: SerializeField] public PierceDataPackage PierceDataPackage { get; private set; }
        [field: SerializeField] public SpriteDataPackage SpriteDataPackage { get; private set; }
        [field: SerializeField] public LifeTimeDataPackage LifeTimeDataPackage { get; private set; }
        [field: SerializeField] public MovementDataPackage MovementDataPackage { get; private set; }
    }
}
