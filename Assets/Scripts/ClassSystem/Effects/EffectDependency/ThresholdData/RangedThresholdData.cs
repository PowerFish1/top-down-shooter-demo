using Powerfish.CoreSystem.CoreComponents;
using System;
using UnityEngine;

namespace Powerfish.ClassSystem.Effects
{
    [Serializable]
    public class RangedThresholdData : ThresholdData
    {
        [Header("Stat Modification")]
        //public StatType targetStat;
        //public float bonusAmount;
        public bool isPercentage;
    }
}
