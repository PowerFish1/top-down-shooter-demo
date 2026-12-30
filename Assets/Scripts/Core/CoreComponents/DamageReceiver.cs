using Powerfish.CombatSystem;
using Powerfish.ModifierSystem;
using Powerfish.SpawnerSystem;
using Powerfish.Utilities;
using Powerfish.UIManagement;
using UnityEngine;

namespace Powerfish.CoreSystem.CoreComponents
{
    public class DamageReceiver : CoreComponent, IDamageable
    {
        public Particle bloodHitParticles;

        /*
         * Modifier allows us to perform some custom logic on our DamageData before we apply it here.
        */
        public Modifiers<Modifier<DamageData>, DamageData> Modifiers { get; } = new();

        /// <summary>
        /// The GameObject that dealt the last damage to this receiver
        /// </summary>
        public GameObject LastAttacker { get; private set; }

        private Stats stats;
        protected override void Awake()
        {
            base.Awake();

            stats = Core.GetCoreComponent<Stats>();
        }

        public void Damage(DamageData data)
        {
            // Store the last attacker for luck-based drops (only if it's not self-damage)
            if (data.Source != null && data.Source != Core.Root)
            {
                LastAttacker = data.Source;
            }

            // Store original damage for dodge detection
            float originalDamage = data.DamageAmount;

            // We must apply the modifiers before we do anything else with the data. If there are no modifiers, the data will be retured unchanged.
            data = Modifiers.ApplyAllModifiers(data);

            // Check if damage was dodged
            if (originalDamage > 0 && data.DamageAmount <= 0)
            {
                // Show dodge popup
                UIManager.Instance?.ShowDodgePopup(transform.position);
                return;
            }

            if (data.DamageAmount <= 0)
                return;

            float healthDamageDealt = 0f;

            // If the penetration percentage is not %100 or damageable has armor, we need to calculate the damage to the armor and health.
            if (stats.Armor.CurrentValue > 0)
            {
                float penetrationDamage = data.DamageAmount * data.PenetrationPercentege / 100;
                stats.Health.Decrease(penetrationDamage); // Give damage to the health with the penetration percentage.
                healthDamageDealt += penetrationDamage;

                float armorDamage = data.DamageAmount - penetrationDamage;
                // If the armor is not enough to absorb all the damage, we give the rest of the damage to the health. Otherwise, we just decrease the armor.
                if (stats.Armor.CurrentValue < armorDamage)
                {
                    float overflowDamage = armorDamage - stats.Armor.CurrentValue;
                    stats.Health.Decrease(overflowDamage);
                    healthDamageDealt += overflowDamage;
                    stats.Armor.Decrease(armorDamage);
                }
                else
                {
                    stats.Armor.Decrease(armorDamage);
                }
            }
            else // If we can penetrate the armor %100 or damageable has no armor, we just deal damage to the health.
            {
                stats.Health.Decrease(data.DamageAmount);
                healthDamageDealt = data.DamageAmount;
            }

            // Set health damage dealt for lifesteal calculation
            data.HealthDamageDealt = healthDamageDealt;

            // Show damage popup (with critical indicator and explosion offset)
            UIManager.Instance?.ShowDamagePopup(data.DamageAmount, transform.position, data.IsCritical, data.IsExplosionDamage);

            // Apply lifesteal to the attacker if they have lifesteal stat
            if (data.LifestealPercent > 0 && data.Source != null)
            {
                // Try to get the attacker's stats to heal them
                if (data.Source.TryGetComponentInChildren(out Stats attackerStats))
                {
                    float lifestealAmount = healthDamageDealt * (data.LifestealPercent / 100f);
                    if (attackerStats.HasStat(StatType.Health))
                    {
                        attackerStats.Health.Increase(lifestealAmount);

                        // Show lifesteal popup on attacker
                        UIManager.Instance?.ShowLifestealPopup(lifestealAmount, data.Source.transform.position);
                    }
                }
            }

            ParticleSpawner.Instance.SpawnParticle(bloodHitParticles, transform.position);
        }
    }
}
