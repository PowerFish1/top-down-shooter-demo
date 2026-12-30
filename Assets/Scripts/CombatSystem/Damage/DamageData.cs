using UnityEngine;

namespace Powerfish.CombatSystem
{
    public class DamageData
    {
        public float DamageAmount { get; private set; }
        public float PenetrationPercentege { get; private set; }
        public GameObject Source { get; private set; }

        /// <summary>
        /// Actual damage dealt to health (used for lifesteal calculation)
        /// </summary>
        public float HealthDamageDealt { get; set; }

        /// <summary>
        /// Lifesteal percentage (0-100) from the attacker
        /// </summary>
        public float LifestealPercent { get; set; }

        /// <summary>
        /// Whether this damage was a critical hit
        /// </summary>
        public bool IsCritical { get; set; }

        /// <summary>
        /// Whether this damage is from an explosion/blast
        /// </summary>
        public bool IsExplosionDamage { get; set; }

        /// <summary>
        /// Whether this damage type can critically hit
        /// </summary>
        public bool CanCrit { get; private set; }

        public DamageData(float damageAmount, float penetrationPercentege = 0f, GameObject source = null, bool canCrit = true)
        {
            DamageAmount = damageAmount;
            PenetrationPercentege = penetrationPercentege;
            Source = source;
            HealthDamageDealt = 0f;
            LifestealPercent = 0f;
            IsCritical = false;
            IsExplosionDamage = false;
            CanCrit = canCrit;
        }

        public void SetAmount(float amount)
        {
            DamageAmount = amount;
        }
    }
}