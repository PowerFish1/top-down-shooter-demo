using Powerfish.CoreSystem;
using System;
using UnityEngine;

namespace Powerfish.ProjectileSystem.ProjectileComponents
{
    /*
     * This class is a generic Hitbox used by projectiles. The Hitbox shape itself is defined by a Rect and it uses BoxCastAll
     * to the physics check. When things are detected, it fires off an event with all RaycastHit2D information for other components to use.
    */
    public class Hitbox : ProjectileComponent
    {
        public event Action<RaycastHit2D[]> OnRaycastHit2D;

        [field: SerializeField] public Rect HitboxRect { get; private set; }
        [field: SerializeField] public LayerMask LayerMask { get; private set; }

        private RaycastHit2D[] hits;
        private float checkDistance;

        private Transform _transform;

        private void CheckHitbox()
        {
            hits = Physics2D.BoxCastAll(_transform.TransformPoint(HitboxRect.center), HitboxRect.size,
                _transform.rotation.eulerAngles.z, _transform.right, checkDistance, LayerMask);

            if (hits == null || hits.Length == 0)
                return;

            int validCount = 0;
            for (int i = 0; i < hits.Length; i++)
            {
                var col = hits[i].collider;
                if (col != null && !ShouldFilterHit(col.transform.parent.parent.gameObject))
                    validCount++;
            }

            if (validCount == 0)
                return;

            if (validCount == hits.Length)
            {
                OnRaycastHit2D?.Invoke(hits);
                return;
            }

            var filtered = new RaycastHit2D[validCount];
            int idx = 0;
            for (int i = 0; i < hits.Length; i++)
            {
                var col = hits[i].collider;
                if (col != null && !ShouldFilterHit(col.transform.parent.parent.gameObject))
                    filtered[idx++] = hits[i];
            }

            OnRaycastHit2D?.Invoke(filtered);
        }

        private bool ShouldFilterHit(GameObject hitObject)
        {
            if (projectile?.Source == null || hitObject == null)
                return false;

            string sourceTag = projectile.Source.Root.tag;
            string hitTag = hitObject.tag;

            // Filter if both source and hit are the same type of character
            if ((sourceTag == "BenchedCharacter" || sourceTag == "Character") &&
                (hitTag == "BenchedCharacter" || hitTag == "Character") &&
                sourceTag == hitTag)
            {
                return true;
            }

            return false;
        }

        protected override void Awake()
        {
            base.Awake();

            // Just caching the transform based on repetaed use
            _transform = transform;
        }

        protected override void FixedUpdate()
        {
            base.FixedUpdate();

            // Used to compensate for projectile velocity to help stop clipping
            checkDistance = rb.velocity.magnitude * Time.deltaTime;

            CheckHitbox();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;

            // Create a new matrix that applies the projectile's rotation
            Matrix4x4 rotationMatrix = Matrix4x4.TRS(transform.position, Quaternion.Euler(0, 0, transform.rotation.eulerAngles.z), Vector3.one);
            Gizmos.matrix = rotationMatrix;

            // Draw the wireframe cube
            Gizmos.DrawWireCube(HitboxRect.center, HitboxRect.size);
        }
    }
}
