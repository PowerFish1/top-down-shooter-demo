using Powerfish.ClassSystem.Effects;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Powerfish.ClassSystem
{
    [CreateAssetMenu(fileName = "D_ClassEffect", menuName = "Data/Class Effect Data")]
    public class D_ClassEffect : ScriptableObject
    {
        [Header("Basic Info")]
        public string className;
        [TextArea(3, 5)]
        public string description;
        public Sprite classIcon;

        [Header("Class Effects")]
        [SerializeReference] public List<EffectDependency> effectDependencyList = new List<EffectDependency>();

        public void AddData(EffectDependency data)
        {
            effectDependencyList.Add(data);
        }

        public T GetEffectDependency<T>() where T : EffectDependency
        {
            return effectDependencyList.OfType<T>().FirstOrDefault();
        }

        public List<T> GetAllDependencies<T>() where T : EffectDependency
        {
            return effectDependencyList.OfType<T>().ToList();
        }

        // Get all unique threshold counts from all effects
        public List<int> GetAllThresholdCounts()
        {
            var thresholds = new HashSet<int>();
            foreach (var effectData in effectDependencyList)
            {
                // Use reflection to get threshold data from any EffectDependency<T> where T : ThresholdData
                var effectType = effectData.GetType();
                var baseType = effectType.BaseType;
                if (baseType != null && baseType.IsGenericType && baseType.GetGenericTypeDefinition() == typeof(EffectDependency<>))
                {
                    var thresholdType = baseType.GetGenericArguments()[0];
                    if (typeof(ThresholdData).IsAssignableFrom(thresholdType))
                    {
                        var method = effectType.GetMethod("GetAllThresholdData");
                        if (method != null)
                        {
                            var thresholdDataArray = method.Invoke(effectData, null) as ThresholdData[];
                            if (thresholdDataArray != null)
                            {
                                foreach (var threshold in thresholdDataArray)
                                {
                                    if (threshold != null)
                                    {
                                        thresholds.Add(threshold.RequiredCount);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return thresholds.OrderBy(x => x).ToList();
        }
    }
}
