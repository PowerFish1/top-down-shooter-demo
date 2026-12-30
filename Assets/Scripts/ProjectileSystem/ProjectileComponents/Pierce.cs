using Powerfish.ProjectileSystem.DataPackages;
using System;
using UnityEngine;

namespace Powerfish.ProjectileSystem.ProjectileComponents
{
    /// <summary>
    /// The Pierce component is responsible for allowing the projectile to pierce through a certain number of entities before being destroyed.
    /// </summary>
    public class Pierce : ProjectileComponent
    {
        public event Action OnPierce;
        public event Action OutOfPierce;

        private Damage damage;
        public int PierceAmount { get; set; }

        protected override void Awake()
        {
            base.Awake();

            damage = GetComponent<Damage>();

            damage.OnDamage += HandlePierce;
        }

        public void HandlePierce()
        {
            if (PierceAmount <= 0)
            {
                OutOfPierce?.Invoke();

                return;
            }

            if (!Active)
                return;

            PierceAmount--;

            OnPierce?.Invoke();
        }

        protected override void HandleReceiveDataPackage(ProjectileDataPackage dataPackage)
        {
            base.HandleReceiveDataPackage(dataPackage);

            if (dataPackage is not PierceDataPackage pierceDataPackage)
                return;

            PierceAmount = pierceDataPackage.Pierce;
        }

        protected override void ResetProjectile()
        {
            base.ResetProjectile();

            // Reset pierce amount will be set by data package
            PierceAmount = 0;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            damage.OnDamage -= HandlePierce;
        }
    }
}
