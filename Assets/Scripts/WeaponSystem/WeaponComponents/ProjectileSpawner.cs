using Powerfish.CoreSystem.CoreComponents;
using Powerfish.ObjectPoolSystem;
using Powerfish.ProjectileSystem;
using System;
using System.Linq;
using UnityEngine;

namespace Powerfish.WeaponSystem.WeaponComponents
{
    public class ProjectileSpawner : WeaponComponent<ProjectileSpawnerDependency, ProjectileSpawnerData>
    {
        // Event fired off for each projectile before we call the Initialize() function on that projectile to allow other components to pass through some data
        public event Action<Projectile> OnSpawnProjectile;

        private Movement movement; // Movement Core Component needed to get FacingDirection
        private Stats stats => weapon.Stats;
        private ProjectileSpawnManager projectileSpawnManager;

        protected override void Start()
        {
            base.Start();

            movement = weapon.Core.GetCoreComponent<Movement>();

            AnimationEventHandler.OnAttackAction += HandleAttackAction;

            projectileSpawnManager = new ProjectileSpawnManager();
        }


        /// <summary>
        /// Weapon Action Animation Event is used to trigger firing projectiles
        /// </summary>
        private void HandleAttackAction()
        {
            foreach (var projectileSpawnInfo in CurrentComponentData.SpawnInfos)
            {
                // Spawn projectile using the static manager
                projectileSpawnManager.ExecuteSpawnMethod(
                    projectileSpawnInfo,
                    transform.position,
                    movement.FacingDirection,
                    stats,
                    PoolManager.Instance.MainPools,
                    weapon.Core,
                    OnSpawnProjectile,
                    SpawnerSystem.ProjectileSpawner.Instance.SpawnParent // Pass the parent transform for organization
                );
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            AnimationEventHandler.OnAttackAction -= HandleAttackAction;
        }

        private void OnDrawGizmosSelected()
        {
            if (CurrentComponentDependency == null || !Application.isPlaying)
                return;

            // FacingDirection
            var faceDir = movement != null ? movement.FacingDirection : Vector2.right;
            if (faceDir.sqrMagnitude <= Mathf.Epsilon)
                faceDir = Vector2.right;

            var faceDirNorm = ((Vector3)faceDir).normalized;

            foreach (var item in CurrentComponentDependency.GetAllComponentData())
            {
                foreach (var point in item.SpawnInfos)
                {
                    float distance = point.Offset.magnitude;
                    Vector3 startPos = transform.position + faceDirNorm * distance;

                    Gizmos.color = Color.red;
                    Gizmos.DrawLine(startPos, startPos + faceDirNorm);
                    Gizmos.color = Color.white;
                }
            }
        }
    }
}
