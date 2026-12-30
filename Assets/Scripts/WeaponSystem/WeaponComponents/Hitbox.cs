using Powerfish.CoreSystem.CoreComponents;
using System;
using UnityEngine;

namespace Powerfish.WeaponSystem.WeaponComponents
{
    public class Hitbox : WeaponComponent<HitboxDependency, HitboxData>
    {
        public event Action<Collider2D[]> OnDetectedCollider2D;

        private Movement movement;
        private Stats stats;

        private Vector2 sphereCenter;

        private Collider2D[] detected;

        protected override void Start()
        {
            base.Start();

            movement = weapon.Core.GetCoreComponent<Movement>();
            stats = weapon.Stats;

            AnimationEventHandler.OnAttackAction += HandleAttackAction;
        }

        private void HandleAttackAction()
        {
            // Ensure CurrentAttackData is initialized
            if (CurrentComponentData == null)
            {
                if (CurrentComponentDependency != null && weapon != null)
                {
                    CurrentComponentData = CurrentComponentDependency.GetComponentData(weapon.CurrentAttackCounter);
                }
                else
                {
                    Debug.LogWarning($"Hitbox on {gameObject.name}: Cannot execute HandleAttackAction - CurrentAttackData is not initialized");
                    return;
                }
            }

            // Calculate sphere radius
            float checkRadius = weapon.Stats.AttackRange.CurrentValue / 4f;

            // Calculate sphere center: weapon position + (attack range / 2) in facing direction
            Vector2 facingDirection = movement.FacingDirection.normalized;
            Vector2 sphereOffset = facingDirection * (weapon.Stats.AttackRange.CurrentValue / 2f);

            sphereCenter.Set(
                transform.position.x + sphereOffset.x,
                transform.position.y + sphereOffset.y
            );

            // Use OverlapCircleAll for sphere-based detection
            detected = Physics2D.OverlapCircleAll(sphereCenter, checkRadius, CurrentComponentDependency.DetectableLayers);

            if (detected.Length == 0)
                return;

            OnDetectedCollider2D?.Invoke(detected);
        }


        protected override void OnDestroy()
        {
            base.OnDestroy();
            AnimationEventHandler.OnAttackAction -= HandleAttackAction;
        }

        private void OnDrawGizmosSelected()
        {
            if (CurrentComponentDependency == null || movement == null)
                return;

            foreach (var item in CurrentComponentDependency.GetAllComponentData())
            {
                if (!item.Debug)
                    continue;

                if (weapon.IsAttacking)
                {
                    // Calculate sphere radius
                    float checkRadius = weapon.Stats.AttackRange.CurrentValue / 4f;

                    // Calculate sphere center: weapon position + (attack range / 2) in facing direction
                    Vector2 facingDirection = movement.FacingDirection.normalized;
                    Vector2 sphereOffset = facingDirection * (weapon.Stats.AttackRange.CurrentValue / 2f);

                    Vector3 sphereCenter = new Vector3(
                        transform.position.x + sphereOffset.x,
                        transform.position.y + sphereOffset.y,
                        transform.position.z
                    );

                    // Draw sphere wireframe
                    Gizmos.color = Color.cyan;
                    Gizmos.DrawWireSphere(sphereCenter, checkRadius);
                }
            }
        }
    }
}
