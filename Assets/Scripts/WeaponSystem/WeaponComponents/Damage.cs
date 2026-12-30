using Powerfish.CoreSystem.CoreComponents;
using Powerfish.CoreSystem.StatSystem;
using Powerfish.Utilities;
using UnityEngine;

namespace Powerfish.WeaponSystem.WeaponComponents
{
    public class Damage : WeaponComponent<DamageDependency, DamageData>
    {
        private Hitbox hitBox;


        protected override void Start()
        {
            base.Start();

            hitBox = GetComponent<Hitbox>();

            hitBox.OnDetectedCollider2D += HandleDetectCollider2D;
        }

        private void HandleDetectCollider2D(Collider2D[] colliders)
        {
            // Get armor penetration if the stat exists, otherwise use 0
            float armorPen = weapon.Stats.HasStat(StatType.ArmorPenetration)
                ? weapon.Stats.ArmorPenetration.CurrentValue
                : 0f;

            CurrentComponentData.SetDamageData(weapon.Stats.Damage.CurrentValue, armorPen);

            // Create damage data (melee weapon damage can crit)
            var damageData = new Powerfish.CombatSystem.DamageData(
                CurrentComponentData.DamageAmount,
                CurrentComponentData.ArmorPenetrationPercentage,
                weapon.Core.Root,
                canCrit: true
            );

            // Apply crit chance and lifesteal from weapon owner's stats
            if (weapon.Core.Root.TryGetComponentInChildren(out Powerfish.CoreSystem.CoreComponents.Stats attackerStats))
            {
                var statFeatureController = weapon.Core.GetCoreComponent<StatFeatureController>();
                if (statFeatureController != null)
                {
                    statFeatureController.ApplyCriticalHit(damageData, attackerStats);
                    statFeatureController.ApplyLifesteal(damageData, attackerStats);
                }
            }

            // Damage to the list of colliders detected by the hitbox.
            Powerfish.CombatSystem.Utilities.CombatDamageUtilities.TryDamage(colliders, damageData, out _);

            // For every collider detected by the hitbox, if it has a component that implements IDamageable, call its Damage method with the current attack data.
            /*
            foreach (var item in colliders)
            {
                if (item.TryGetComponent(out CombatSystem.IDamageable damageable))
                {
                    damageable.Damage(new CombatSystem.DamageData(CurrentAttackData.DamageAmount, CurrentAttackData.ArmorPenetrationPercentage, Core.Root));
                }
            }
            */
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            hitBox.OnDetectedCollider2D -= HandleDetectCollider2D;
        }
    }
}