using Powerfish.CoreSystem.CoreComponents;
using System;
using UnityEngine;

namespace Powerfish.ClassSystem.Effects  
{
    [Serializable]
    public abstract class ThresholdData
    {
        [SerializeField, HideInInspector] private string name;
        [Header("Threshold Requirements")]
        public int RequiredCount = 2;
        public string ThresholdName;
        public StatType TargetStat;
        public float BonusAmount;

        public void SetThresholdName(int threshold) => name = $"Threshold {threshold}";
    }
}
