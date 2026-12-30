using System;
using UnityEngine;

namespace Powerfish.ClassSystem.Effects
{
    [Serializable]
    public abstract class EffectDependency
    {
        [SerializeField, HideInInspector] private string name;
        public Type Dependency { get; protected set; }

        public EffectDependency()
        {
            SetEffectName();
            SetEffectDependency();
        }

        public void SetEffectName() => name = GetType().Name;
        protected abstract void SetEffectDependency();
        public virtual void InitializeThresholdData(int numberOfThresholds) { }
    }

    [Serializable]
    public abstract class EffectDependency<T> : EffectDependency where T : ThresholdData
    {
        [SerializeField] private T[] thresholdData;

        public int ThresholdCount => thresholdData?.Length ?? 0;

        /// <summary>
        /// Get the threshold data of generic type at the specified index, or null if the index is out of range.
        /// </summary>
        public T GetThresholdData(int index) => (thresholdData != null && index >= 0 && index < thresholdData.Length) ? thresholdData[index] : null;


        /// <summary>
        /// Get all threshold data entries of generic type.
        /// </summary>
        public T[] GetAllThresholdData() => thresholdData;


        /// <summary>
        /// Dependency on a specific component type T.
        /// </summary>
        protected override void SetEffectDependency()
        {
            Dependency = typeof(T);
        }


        /// <summary>
        /// Initialize or resize the threshold data array to the specified number of thresholds.
        /// </summary>
        public override void InitializeThresholdData(int numberOfThresholds)
        {
            base.InitializeThresholdData(numberOfThresholds);
            var oldLen = thresholdData?.Length ?? 0;

            if (oldLen == numberOfThresholds) return;

            Array.Resize(ref thresholdData, numberOfThresholds);

            if (oldLen < numberOfThresholds)
            {
                for (var i = oldLen; i < thresholdData.Length; i++)
                {
                    var newThreshold = Activator.CreateInstance(typeof(T)) as T;
                    newThreshold.SetThresholdName(i + 1);
                    thresholdData[i] = newThreshold;
                }
            }
        }


        /// <summary>
        /// Get the highest active threshold level based on the provided class count.
        /// </summary>
        public int GetActiveThresholdLevel(int classCount)
        {
            if (thresholdData == null) return -1;

            int activeLevel = -1;
            for (int i = 0; i < thresholdData.Length; i++)
            {
                if (classCount >= thresholdData[i].RequiredCount)
                {
                    activeLevel = i;
                }
            }
            return activeLevel;
        }
    }
}
