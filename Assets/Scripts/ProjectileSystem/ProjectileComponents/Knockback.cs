using Powerfish.ProjectileSystem.DataPackages;
using Powerfish.Utilities;
using UnityEngine;
using System.Collections.Generic;
using System;
using Powerfish.CombatSystem;

namespace Powerfish.ProjectileSystem.ProjectileComponents
{
    public class Knockback : ProjectileComponent
    {
        public event Action OnKnockback;

        [field: SerializeField] public LayerMask LayerMask { get; private set; }

        private Hitbox hitbox;
        private Vector2 direction;
        private float strength;

        private Dictionary<GameObject, bool> knockbackApplied;

        protected override void Awake()
        {
            base.Awake();

            hitbox = GetComponent<Hitbox>();

            knockbackApplied = new Dictionary<GameObject, bool>();

            hitbox.OnRaycastHit2D += HandleRaycastHit2D;
        }

        protected override void Initialize()
        {
            base.Initialize();
            direction = projectile.Rigidbody2D.velocity.normalized;
        }

        private void HandleRaycastHit2D(RaycastHit2D[] hits)
        {
            if (!Active)
                return;

            foreach (var hit in hits)
            {
                // Check if the object is in the allowed LayerMask
                if (!LayerMaskUtilities.IsLayerInMask(hit, LayerMask))
                    continue;

                var target = hit.collider.transform.gameObject;

                // Check if knockback was already applied to this object
                if (knockbackApplied.TryGetValue(target, out bool alreadyApplied) && alreadyApplied)
                    continue;

                if (!target.TryGetComponent(out IKnockbackable knockbackable))
                    continue;

                // Apply knockback
                knockbackable.Knockback(new KnockbackData(strength, direction, projectile.gameObject));
                OnKnockback?.Invoke();

                // Mark the object as knockback applied
                knockbackApplied[target] = true;

                // Disable the hitbox to prevent further knockback interactions
                // hitbox.OnRaycastHit2D.RemoveListener(HandleRaycastHit2D);

                return;
            }
        }

        protected override void HandleReceiveDataPackage(ProjectileDataPackage dataPackage)
        {
            base.HandleReceiveDataPackage(dataPackage);

            if (dataPackage is not KnockbackDataPackage knockbackDataPackage)
                return;

            strength = knockbackDataPackage.Strength;
        }

        protected override void ResetProjectile()
        {
            base.ResetProjectile();

            knockbackApplied.Clear();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            hitbox.OnRaycastHit2D -= HandleRaycastHit2D;
        }
    }
}
