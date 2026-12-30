using Powerfish.CoreSystem.StatSystem;
using Powerfish.EntitySystem.Data;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.CoreSystem.CoreComponents
{
    [DefaultExecutionOrder(-20)]
    public class Stats : CoreComponent
    {
        public event Action OnStatsInitialized;

        [SerializeField] private List<Stat> stats = new List<Stat>();
        private Dictionary<StatType, Stat> statDictionary = new Dictionary<StatType, Stat>();

        protected override void OnEnable()
        {
            base.OnEnable();
            InitializeStatsFromEntityData();

            // Subscribe to star level changes from MergeRegistrar (only for characters)
            var mergeRegistrar = Core.GetCoreComponent<MergeRegistrar>();
            if (mergeRegistrar != null)
            {
                mergeRegistrar.OnStarLevelChanged += HandleStarLevelChanged;
            }
        }

        

        private void InitializeStatsFromEntityData()
        {
            // Clear existing stats
            statDictionary.Clear();
            stats.Clear();

            // Try to get entity data
            var entity = Core.transform.parent?.GetComponent<Powerfish.EntitySystem.Entity>();
            if (entity?.EntityData != null)
            {
                List<Stat> entityStats = null;

                // Check if it's a character or enemy to get stats
                if (entity.EntityData is Powerfish.EntitySystem.Character.Data.D_Character characterData)
                {
                    entityStats = characterData.GetAllStats();
                }
                else if (entity.EntityData is Powerfish.EntitySystem.Enemy.Data.D_Enemy enemyData)
                {
                    entityStats = enemyData.GetAllStats();
                }

                if (entityStats != null)
                {
                    foreach (var templateStat in entityStats)
                    {
                        if (templateStat != null)
                        {
                            // Create a new stat instance (copy) from the template
                            var statCopy = new Stat(templateStat.StatType)
                            {
                                InitialValue = templateStat.InitialValue,
                                MaxValue = templateStat.MaxValue,
                                HasCap = templateStat.HasCap,
                                ModifyValue = templateStat.ModifyValue,
                                StarLevelMultipliers = templateStat.StarLevelMultipliers
                            };

                            // Apply star level multiplier if this is a character
                            var mergeRegistrar = Core.GetCoreComponent<MergeRegistrar>();
                            if (mergeRegistrar != null && entity.EntityData is Powerfish.EntitySystem.Character.Data.D_Character)
                            {
                                // Use star level multiplier for initialization
                                statCopy.InitialValue = templateStat.GetStarLevelValue(mergeRegistrar.StarLevel);
                            }

                            statCopy.Initialize();
                            stats.Add(statCopy);
                            statDictionary[statCopy.StatType] = statCopy;
                        }
                    }
                }
            }
            else
            {
                // Fallback: Initialize from existing stats list (old behavior)
                Debug.LogWarning($"No D_Entity data found for {Core.transform.parent?.name}. Using fallback initialization.");
                InitializeStats();
            }

            OnStatsInitialized?.Invoke();
        }

        /// <summary>
        /// Handles star level changes from MergeRegistrar and updates all stats accordingly
        /// </summary>
        private void HandleStarLevelChanged(MergeRegistrar mergeRegistrar)
        {
            // Get entity data to access original stat templates
            var entity = Core.transform.parent?.GetComponent<Powerfish.EntitySystem.Entity>();
            if (entity?.EntityData is Powerfish.EntitySystem.Character.Data.D_Character characterData)
            {
                var entityStats = characterData.GetAllStats();

                foreach (var stat in stats)
                {
                    if (stat != null)
                    {
                        // Find the original template stat
                        var templateStat = entityStats.Find(s => s.StatType == stat.StatType);
                        if (templateStat != null)
                        {
                            // Calculate the difference between current and base value (to preserve runtime modifications)
                            float currentModifications = stat.CurrentValue - stat.InitialValue - stat.ModifyValue;

                            // Update initial value with new star level multiplier
                            stat.InitialValue = templateStat.GetStarLevelValue(mergeRegistrar.StarLevel);

                            // Reapply modifications
                            stat.CurrentValue = stat.InitialValue + stat.ModifyValue + currentModifications;
                        }
                    }
                }
            }
        }

        private void InitializeStats()
        {
            statDictionary.Clear();
            foreach (var stat in stats)
            {
                if (stat != null)
                {
                    stat.Initialize();
                    statDictionary[stat.StatType] = stat;
                }
            }
        }

        /// <summary>
        /// Resets all stats to their initial values (CurrentValue = InitialValue)
        /// </summary>
        public void ResetAllStats()
        {
            foreach (var stat in stats)
            {
                if (stat != null)
                {
                    stat.Initialize();
                }
            }
        }

        public Stat GetStat(StatType statType)
        {
            statDictionary.TryGetValue(statType, out var stat);
            return stat;
        }

        public bool HasStat(StatType statType)
        {
            return statDictionary.ContainsKey(statType);
        }

        public void AddStat(StatType statType, float initialValue = 0, float maxValue = 100, bool hasCap = true)
        {
            if (HasStat(statType))
            {
                Debug.LogWarning($"Stat {statType} already exists!");
                return;
            }

            var newStat = new Stat(statType)
            {
                InitialValue = initialValue,
                MaxValue = maxValue,
                HasCap = hasCap
            };

            stats.Add(newStat);
            statDictionary[statType] = newStat;
            newStat.Initialize();
        }

        public void RemoveStat(StatType statType)
        {
            if (!HasStat(statType))
            {
                Debug.LogWarning($"Stat {statType} doesn't exist!");
                return;
            }

            var stat = statDictionary[statType];
            stats.Remove(stat);
            statDictionary.Remove(statType);
        }

        public List<Stat> GetAllStats()
        {
            return new List<Stat>(stats);
        }

        // Convenience properties for all stat types
        public Stat Damage => GetStat(StatType.Damage);
        public Stat Health => GetStat(StatType.Health);
        public Stat Armor => GetStat(StatType.Armor);
        public Stat HPRegeneration => GetStat(StatType.HPRegeneration);
        public Stat CritChance => GetStat(StatType.CritChance);
        public Stat Lifesteal => GetStat(StatType.Lifesteal);
        public Stat AttackSpeed => GetStat(StatType.AttackSpeed);
        public Stat AttackRange => GetStat(StatType.AttackRange);
        public Stat Dodge => GetStat(StatType.Dodge);
        public Stat Knockback => GetStat(StatType.Knockback);
        public Stat Luck => GetStat(StatType.Luck);

        public Stat CritDamage => GetStat(StatType.CritDamage);
        public Stat MovementSpeed => GetStat(StatType.MovementSpeed);
        public Stat ArmorPenetration => GetStat(StatType.ArmorPenetration);

        protected override void OnDisable()
        {
            base.OnDisable();

            // Unsubscribe from star level changes
            var mergeRegistrar = Core.GetCoreComponent<MergeRegistrar>();
            if (mergeRegistrar != null)
            {
                mergeRegistrar.OnStarLevelChanged -= HandleStarLevelChanged;
            }
        }
    }

    public static class StatsExtensions
    {
        /// <summary>
        /// Try to get a stat value, returns 0 if stat doesn't exist
        /// </summary>
        public static float GetStatValue(this CoreComponents.Stats stats, StatType statType)
        {
            var stat = stats?.GetStat(statType);
            return stat?.CurrentValue ?? 0f;
        }

        /// <summary>
        /// Try to modify a stat, does nothing if stat doesn't exist
        /// </summary>
        public static void ModifyStat(this CoreComponents.Stats stats, StatType statType, float amount)
        {
            var stat = stats?.GetStat(statType);
            if (stat != null)
            {
                stat.CurrentValue += amount;
            }
        }

        /// <summary>
        /// Try to set a stat value, does nothing if stat doesn't exist
        /// </summary>
        public static void SetStatValue(this CoreComponents.Stats stats, StatType statType, float value)
        {
            var stat = stats?.GetStat(statType);
            if (stat != null)
            {
                stat.CurrentValue = value;
            }
        }


    }

    public enum StatType
    {
        // Primary Stats
        Damage,
        Health,
        Armor,
        HPRegeneration,
        CritChance,
        Lifesteal,
        AttackSpeed,
        AttackRange,
        Dodge,
        Knockback,
        
        Luck,

        // Secondary Stats
        CritDamage,
        MovementSpeed,
        ArmorPenetration
    }
}