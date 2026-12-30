using Powerfish.CoreSystem.CoreComponents;
using UnityEngine;

namespace Powerfish.ClassSystem.Effects
{
    public class GoldDiggerEffect : ClassEffect<GoldDiggerEffectDependency, GoldDiggerThresholdData>
    {
        private Stats targetStats;
        private float currentAppliedBonus;

        public override void Initialize(D_ClassEffect classData)
        {
            base.Initialize(classData);

            targetStats = ClassHolder.Core.GetCoreComponent<Stats>();
        }

        protected override void ApplyThresholdEffect()
        {
            if (targetStats == null || CurrentThresholdData == null) return;

            var stat = targetStats.GetStat(CurrentThresholdData.TargetStat);
            if (stat == null) return;

            // Remove previous bonus first
            if (currentAppliedBonus != 0)
            {
                stat.ModifyValue -= currentAppliedBonus;
            }

            // Calculate and apply new bonus
            float bonus = CurrentThresholdData.BonusAmount;
            if (CurrentThresholdData.isPercentage)
            {
                bonus = stat.InitialValue * (bonus / 100f);
            }

            currentAppliedBonus = bonus;
            stat.ModifyValue += bonus;
        }

        protected override void RemoveThresholdEffect()
        {
            if (targetStats == null || currentAppliedBonus == 0) return;

            var stat = targetStats.GetStat(CurrentThresholdData.TargetStat);
            if (stat != null)
            {
                stat.ModifyValue -= currentAppliedBonus;
            }

            currentAppliedBonus = 0;
        }
    }
}
