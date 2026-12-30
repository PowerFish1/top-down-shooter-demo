using System;
using UnityEngine;

namespace Powerfish.ClassSystem.Effects
{
    [Serializable]
    public class GoldDiggerThresholdData : ThresholdData
    {
        [Header("Stat Modification")]
        public bool isPercentage;
    }
}
