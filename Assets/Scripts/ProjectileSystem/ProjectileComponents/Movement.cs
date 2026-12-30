using Powerfish.ProjectileSystem.DataPackages;
using UnityEngine;

namespace Powerfish.ProjectileSystem.ProjectileComponents
{
    /*
     * The Movement projectile component is respponsible for applying a velocity to the projectile. The velocity can be applied only once upon
     * the projectile being fired, or can be applied continuously as if self powered.
    */
    public class Movement : ProjectileComponent
    {
        [field: SerializeField] public bool ApplyContinuously { get; private set; }
        private float speed;
        private Vector2 direction;

        public Vector2 ProjectileDirection { get; private set; }

        // On Initialize, set projectile velocity once
        protected override void Initialize()
        {
            base.Initialize();

            SetVelocity();
            SetDirection();
        }

        private void SetVelocity()
        {
            // Safety check: ensure rigidbody is dynamic before setting velocity
            if (rb.bodyType != RigidbodyType2D.Dynamic)
            {
                rb.bodyType = RigidbodyType2D.Dynamic;
            }

            rb.velocity = transform.right * speed;
        }
        private void SetDirection() => ProjectileDirection = direction;

        protected override void FixedUpdate()
        {
            base.FixedUpdate();

            if (!ApplyContinuously)
                return;

            SetVelocity();
            SetDirection();
        }

        protected override void HandleReceiveDataPackage(ProjectileDataPackage dataPackage)
        {
            base.HandleReceiveDataPackage(dataPackage);

            if (dataPackage is not MovementDataPackage movementDataPackage)
                return;

            speed = movementDataPackage.MovementSpeed;
            direction = movementDataPackage.MovementDirection;
        }

        protected override void ResetProjectile()
        {
            base.ResetProjectile();

            // Don't reset movement values - they will be set by data packages
            // speed = 0f;
            // direction = Vector2.zero;
            // ProjectileDirection = Vector2.zero;
        }
    }
}
