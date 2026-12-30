using Powerfish.CoreSystem.CoreComponents;
using UnityEngine;

namespace Powerfish.ItemSystem.Items
{
    /// <summary>
    /// MermaidDream item - gives stat bonus to the holder
    /// </summary>
    public class MermaidDream_Item : Item<MermaidDream_Dependency, MermaidDream_Data>
    {
        private Stats targetStats;
        private float appliedBonus;

        public override void Initialize()
        {
            base.Initialize();

            // Get Stats from Core
            if (core != null)
            {
                targetStats = core.GetCoreComponent<Stats>();
            }
        }

        public override void HandleEquip()
        {
            base.HandleEquip();

            ApplyStatBonus();
        }

        public override void HandleUnequip()
        {
            base.HandleUnequip();

            RemoveStatBonus();
        }

        private void ApplyStatBonus()
        {
            if (targetStats == null || ItemData == null)
            {
                Debug.LogWarning("Cannot apply MermaidDream bonus - missing dependencies!");
                return;
            }

            var stat = targetStats.GetStat(ItemData.StatType);

            if (stat == null)
            {
                Debug.LogWarning($"Stat {ItemData.StatType} not found on character!");
                return;
            }

            appliedBonus = ItemData.Amount;
            stat.ModifyValue += appliedBonus;
        }

        private void RemoveStatBonus()
        {
            if (targetStats == null || ItemData == null || appliedBonus == 0)
                return;

            var stat = targetStats.GetStat(ItemData.StatType);

            if (stat != null)
            {
                stat.ModifyValue -= appliedBonus;
            }

            appliedBonus = 0;
        }
    }
}
