using Powerfish.CoreSystem.CoreComponents;
using Powerfish.CoreSystem.StatSystem;
using Powerfish.EntitySystem.Data;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.EntitySystem.Enemy.Data
{
    [CreateAssetMenu(fileName = "D_Enemy", menuName = "Data/Entity Data/Enemy Data")]
    public class D_Enemy : D_Entity
    {
        [Header("Enemy Stats")]
        [SerializeField] private List<Stat> enemyStats = new List<Stat>();
        [SerializeField] private float difficultyScore;

        /// <summary>
        /// Gets all stats configured for this enemy
        /// </summary>
        public List<Stat> GetAllStats()
        {
            return new List<Stat>(enemyStats);
        }

        /// <summary>
        /// Gets a specific stat by type, returns null if not found
        /// </summary>
        public Stat GetStat(StatType statType)
        {
            return enemyStats.Find(stat => stat != null && stat.StatType == statType);
        }

        /// <summary>
        /// Checks if this enemy has a specific stat configured
        /// </summary>
        public bool HasStat(StatType statType)
        {
            return enemyStats.Exists(stat => stat != null && stat.StatType == statType);
        }

        /// <summary>
        /// Gets stat value safely, returns 0 if stat doesn't exist
        /// </summary>
        public float GetStatValue(StatType statType)
        {
            var stat = GetStat(statType);
            return stat?.InitialValue ?? 0f;
        }
    }
}
