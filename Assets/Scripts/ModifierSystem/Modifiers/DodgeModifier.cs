using Powerfish.CombatSystem;
using Powerfish.CoreSystem.CoreComponents;
using UnityEngine;

namespace Powerfish.ModifierSystem.Modifiers
{
    /// <summary>
    /// Modifier that applies dodge chance to incoming damage
    /// </summary>
    public class DodgeModifier : Modifier<DamageData>
    {
        private readonly Stats stats;

        public DodgeModifier(Stats stats)
        {
            this.stats = stats;
        }

        public override DamageData ModifyValue(DamageData data)
        {
            if (stats == null || !stats.HasStat(StatType.Dodge))
                return data;

            float dodgeChance = stats.Dodge.CurrentValue;

            // Roll for dodge (dodge chance is a percentage 0-100)
            if (Random.value * 100f < dodgeChance)
            {
                // Dodged! Set damage to 0
                data.SetAmount(0f);
            }

            return data;
        }
    }
}
