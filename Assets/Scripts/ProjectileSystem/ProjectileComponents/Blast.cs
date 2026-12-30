using Powerfish.CombatSystem;
using Powerfish.ProjectileSystem.DataPackages;
using Powerfish.SpawnerSystem;
using Powerfish.Utilities;
using System;
using UnityEngine;

namespace Powerfish.ProjectileSystem.ProjectileComponents
{
    /// <summary>
    /// The Blast component is responsible for creating an explosion when the projectile hits an entity or certain amount of time pass.
    /// </summary>
    public class Blast : ProjectileComponent
    {
        public event Action OnBlast;

        [SerializeField] private LayerMask layerMask;
        [SerializeField] private Particle blastParticles;
        private const float blastParticleOffset = 1.5f;

        private float blastRadius;
        private float blastExplosionDamage;
        private float blastKnockbackStrength;

        private RaycastHit2D[] explosionHits;

        private Damage damage;
        private ArmorPenetrate armorPenetrate;
        private Movement movement;

        protected override void Awake()
        {
            base.Awake();

            damage = GetComponent<Damage>();
            armorPenetrate = GetComponent<ArmorPenetrate>();
            movement = GetComponent<Movement>();

            damage.OnDamage += HandleBlast;
        }


        public void HandleBlast()
        {
            ScanBlastArea();

            if (explosionHits != null && explosionHits.Length > 0)
            {
                HandleExplosionHits(explosionHits);
            }
            
            OnBlast?.Invoke();
        }

        // Scans the area with the given radius for any entities that can be damaged
        private void ScanBlastArea()
        {
            explosionHits = Physics2D.CircleCastAll(transform.position, blastRadius, Vector2.zero, 0, layerMask);
        }

        private void HandleExplosionHits(RaycastHit2D[] hits)
        {
            foreach (var hit in hits)
            {
                if (!LayerMaskUtilities.IsLayerInMask(hit, layerMask))
                    continue;

                var target = hit.collider.transform.gameObject;

                // Apply same filtering logic as Hitbox
                if (ShouldFilterHit(target))
                    continue;

                if (target.TryGetComponent(out IDamageable damageable))
                {
                    var explosionDamageData = new DamageData(blastExplosionDamage, armorPenetrate.PenetratePercent, projectile.gameObject, canCrit: false);
                    explosionDamageData.IsExplosionDamage = true;
                    damageable.Damage(explosionDamageData);
                }

                if (target.TryGetComponent(out IKnockbackable knockbackable))
                {
                    knockbackable.Knockback(new KnockbackData(blastKnockbackStrength, KnockbackDirection(target), projectile.gameObject));
                }
            }

            ParticleSpawner.Instance.SpawnParticle(blastParticles, transform.position + ((Vector3)movement.ProjectileDirection * blastParticleOffset));
        }


        // Calculate knockback direction for target
        private Vector2 KnockbackDirection(GameObject target)
        {
            return (target.transform.position - projectile.transform.position).normalized;
        }

        private bool ShouldFilterHit(GameObject hitObject)
        {
            if (projectile?.Source == null || hitObject == null)
                return false;

            // Navigate to the root entity object (same as Hitbox does with parent.parent)
            var hitRoot = hitObject.transform.parent?.parent?.gameObject ?? hitObject;

            string sourceTag = projectile.Source.tag;
            string hitTag = hitRoot.tag;

            // Filter if both source and hit are the same type of character
            if ((sourceTag == "BenchedCharacter" || sourceTag == "Character") &&
                (hitTag == "BenchedCharacter" || hitTag == "Character") &&
                sourceTag == hitTag)
            {
                return true;
            }

            return false;
        }

        protected override void HandleReceiveDataPackage(ProjectileDataPackage dataPackage)
        {
            base.HandleReceiveDataPackage(dataPackage);

            if (dataPackage is not BlastDataPackage blastDataPackage)
                return;

            blastRadius = blastDataPackage.ExplosionRadius;
            blastExplosionDamage = blastDataPackage.ExplosionDamage;
            blastKnockbackStrength = blastDataPackage.KnockbackStrength;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, blastRadius);
        }
    }
}