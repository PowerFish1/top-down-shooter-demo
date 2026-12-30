using Powerfish.ProjectileSystem.DataPackages;
using Powerfish.Utilities;
using UnityEngine;
using System.Collections.Generic;
using System;
using Powerfish.CombatSystem;
using Powerfish.CoreSystem.StatSystem;
using Powerfish.CoreSystem.CoreComponents;

namespace Powerfish.ProjectileSystem.ProjectileComponents
{
    public class Damage : ProjectileComponent
    {
        public event Action OnDamage;

        [field: SerializeField] public LayerMask LayerMask { get; private set; }
        [field: SerializeField] public bool SetInactiveAfterDamage { get; private set; }
        [field: SerializeField] public float Cooldown { get; private set; }

        private Hitbox hitbox;
        private StickToLayer stickToLayer;
        private Pierce pierce;
        private ArmorPenetrate armorPenetrate;

        private float amount;
        private Dictionary<GameObject, float> damageCooldowns;

        protected override void Awake()
        {
            base.Awake();

            hitbox = GetComponent<Hitbox>();
            stickToLayer = GetComponent<StickToLayer>();
            pierce = GetComponent<Pierce>();
            armorPenetrate = GetComponent<ArmorPenetrate>();

            damageCooldowns = new Dictionary<GameObject, float>();

            hitbox.OnRaycastHit2D += HandleRaycastHit2D;
            stickToLayer.OnStuck += HandleStuck;
            pierce.OnPierce += HandlePierce;
        }

        private void HandleRaycastHit2D(RaycastHit2D[] hits)
        {
            if (!Active)
                return;



            foreach (var hit in hits)
            {
                SetActive(true);

                // Is the object under consideration part of the LayerMask that we can damage?
                if (!LayerMaskUtilities.IsLayerInMask(hit, LayerMask))
                    continue;

                var target = hit.collider.transform.gameObject;

                // Check cooldown for this specific object
                if (damageCooldowns.TryGetValue(target, out float lastDamageTime) && Time.time < lastDamageTime + Cooldown)
                    continue;

                if (!target.TryGetComponent(out IDamageable damageable))
                    continue;

                // Create damage data (projectile hit damage can crit)
                var damageData = new DamageData(amount, armorPenetrate.PenetratePercent, projectile.Source.Root, canCrit: true);

                // Apply crit chance and lifesteal from projectile source's stats
                if (projectile.Source != null)
                {
                    var attackerStats = projectile.Source.GetCoreComponent<Stats>();
                    var statFeatureController = projectile.Source.GetCoreComponent<StatFeatureController>();

                    if (attackerStats != null && statFeatureController != null)
                    {
                        statFeatureController.ApplyCriticalHit(damageData, attackerStats);
                        statFeatureController.ApplyLifesteal(damageData, attackerStats);
                    }
                }

                // Apply damage
                damageable.Damage(damageData);

                OnDamage?.Invoke();

                // Update cooldown
                damageCooldowns[target] = Time.time;

                if (SetInactiveAfterDamage)
                {
                    SetActive(false);
                }
            }
        }

        private void HandleStuck()
        {
            SetActive(false);
        }
        private void HandlePierce()
        {
            SetActiveNextFrame(true);
        }

        // Handles checking to see if the data is relevant or not, and if so, extracts the information we care about
        protected override void HandleReceiveDataPackage(ProjectileDataPackage dataPackage)
        {
            base.HandleReceiveDataPackage(dataPackage);

            if (dataPackage is not DamageDataPackage damageDataPackage)
                return;

            amount = damageDataPackage.Amount;
        }

        protected override void ResetProjectile()
        {
            base.ResetProjectile();

            // Clear damage cooldowns for object pool reuse
            damageCooldowns.Clear();

            // Reset component state
            SetActive(true);
            amount = 0f;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            hitbox.OnRaycastHit2D -= HandleRaycastHit2D;
        }
    }
}
