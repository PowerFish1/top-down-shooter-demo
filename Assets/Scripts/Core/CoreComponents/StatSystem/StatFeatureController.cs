using Powerfish.CoreSystem.CoreComponents;
using Powerfish.CombatSystem;
using Powerfish.UIManagement;
using UnityEngine;
using Powerfish.ModifierSystem.Modifiers;

namespace Powerfish.CoreSystem.StatSystem
{
    /// <summary>
    /// Controls stat-based features like HP Regeneration, Dodge, and Crit Chance
    /// </summary>
    public class StatFeatureController : CoreComponent
    {
        private Stats stats;
        private DamageReceiver damageReceiver;
        private DodgeModifier dodgeModifier;

        private float hpRegenTimer = 0f;

        protected override void Awake()
        {
            base.Awake();
            stats = Core.GetCoreComponent<Stats>();
            damageReceiver = Core.GetCoreComponent<DamageReceiver>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            // Add dodge modifier to DamageReceiver
            if (damageReceiver != null && stats != null)
            {
                dodgeModifier = new DodgeModifier(stats);
                damageReceiver.Modifiers.AddModifier(dodgeModifier);
            }
        }

        private void Update()
        {
            HandleHPRegeneration();
        }

        /// <summary>
        /// HP Regeneration: Adds HP per second to health
        /// </summary>
        private void HandleHPRegeneration()
        {
            if (stats == null || !stats.HasStat(StatType.HPRegeneration) || !stats.HasStat(StatType.Health))
                return;

            var hpRegen = stats.HPRegeneration;
            var health = stats.Health;


            if (hpRegen.CurrentValue > 0 && health.CurrentValue < health.InitialValue + health.ModifyValue)
            {
                hpRegenTimer += Time.deltaTime;
                if (hpRegenTimer >= 1f)
                {
                    float regenAmount = hpRegen.CurrentValue;
                    health.Increase(regenAmount);

                    // Show heal popup for regeneration
                    UIManager.Instance?.ShowHealPopup(regenAmount, transform.position);

                    hpRegenTimer = 0f;
                }
            }
        }

        /// <summary>
        /// Applies critical hit chance to damage data based on attacker's stats
        /// </summary>
        public void ApplyCriticalHit(DamageData damageData, Stats attackerStats)
        {
            if (attackerStats == null || damageData == null)
                return;

            // Apply Crit Chance only if damage type can crit
            if (!damageData.CanCrit || !attackerStats.HasStat(StatType.CritChance) || !attackerStats.HasStat(StatType.CritDamage))
                return;

            float critChance = attackerStats.CritChance.CurrentValue;

            // Roll for crit (crit chance is a percentage 0-100)
            if (Random.value * 100f < critChance)
            {
                // Crit! Multiply damage by crit damage multiplier
                float critMultiplier = attackerStats.CritDamage.CurrentValue;
                damageData.SetAmount(damageData.DamageAmount * critMultiplier / 100);
                damageData.IsCritical = true;
            }
        }

        /// <summary>
        /// Applies lifesteal percentage to damage data based on attacker's stats
        /// </summary>
        public void ApplyLifesteal(DamageData damageData, Stats attackerStats)
        {
            if (attackerStats == null || damageData == null)
                return;

            // Set Lifesteal percentage from attacker stats
            if (attackerStats.HasStat(StatType.Lifesteal))
            {
                damageData.LifestealPercent = attackerStats.Lifesteal.CurrentValue;
            }
        }

        /// <summary>
        /// Applies dodge chance to incoming damage (returns true if dodged)
        /// </summary>
        public bool TryDodge(Stats defenderStats)
        {
            if (defenderStats == null || !defenderStats.HasStat(StatType.Dodge))
                return false;

            float dodgeChance = defenderStats.Dodge.CurrentValue;

            // Roll for dodge (dodge chance is a percentage 0-100)
            return Random.value * 100f < dodgeChance;
        }

        /// <summary>
        /// Rolls for luck-based drop chance (returns true if drop should occur)
        /// </summary>
        public bool TryLuckDrop(Stats sourceStats)
        {
            if (sourceStats == null || !sourceStats.HasStat(StatType.Luck))
                return false;

            float luckChance = sourceStats.Luck.CurrentValue;

            // Roll for luck drop (luck is a percentage 0-100)
            return Random.value * 100f < luckChance;
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            // Remove dodge modifier
            if (damageReceiver != null && dodgeModifier != null)
            {
                damageReceiver.Modifiers.RemoveModifier(dodgeModifier);
            }
        }
    }
}
