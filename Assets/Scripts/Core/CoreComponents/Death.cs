using Powerfish.CoreSystem.StatSystem;
using System;
using UnityEngine;

namespace Powerfish.CoreSystem.CoreComponents
{
    public class Death : CoreComponent
    {
        public event Action<EntitySystem.Entity> OnDie;

        public bool IsDead { get; private set; } = false;
        private Stats stats;

        private Stat healthStat;
        private bool subscribedToHealth;

        protected override void Awake()
        {
            base.Awake();

            stats = Core.GetCoreComponent<Stats>();
            if (stats != null)
            {
                stats.OnStatsInitialized += HandleStatsInitialized;
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            // Ensure stats reference is valid
            if (stats == null)
            {
                stats = Core.GetCoreComponent<Stats>();
            }

            // Reset death state when object is re-enabled from pool
            if (IsDead)
            {
                IsDead = false;
            }

            // Try to subscribe to health when enabled
            TrySubscribeHealth();
        }

        private void HandleStatsInitialized()
        {
            TrySubscribeHealth();
        }

        private void TrySubscribeHealth()
        {
            if (subscribedToHealth) return;

            if (stats == null) return;

            var health = stats.Health;
            if (health != null)
            {
                healthStat = health;
                healthStat.OnCurrentValueZero += Die;
                subscribedToHealth = true;
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            // Unsubscribe from health when disabled (returned to pool)
            if (subscribedToHealth && healthStat != null)
            {
                healthStat.OnCurrentValueZero -= Die;
                subscribedToHealth = false;
                healthStat = null;
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            if (stats != null)
                stats.OnStatsInitialized -= HandleStatsInitialized;
        }

        public void Die()
        {
            if (IsDead) return;

            IsDead = true;
            OnDie?.Invoke(Core.Root.GetComponent<EntitySystem.Entity>());
        }

        /// <summary>
        /// Reset the death state (used when returning from object pool)
        /// </summary>
        public void ResetDeathState()
        {
            IsDead = false;
        }
    }
}
