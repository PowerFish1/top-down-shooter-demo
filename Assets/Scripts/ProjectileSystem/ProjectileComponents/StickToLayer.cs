using Powerfish.Utilities;
using System;
using UnityEngine;

namespace Powerfish.ProjectileSystem.ProjectileComponents
{
    /// <summary>
    /// This component is responsible for ensuring the projectile gets stuck in a specific layer based on what the HitBox detects
    /// </summary>
    [RequireComponent(typeof(Hitbox))]
    public class StickToLayer : ProjectileComponent
    {
        /*
         * Unity events are used to facilitate building some logic in the editor. For example: Setting the Damage Component to Inactive
         * when stuck, and active again when unstuck
         */
        public event Action OnStuck;
        public event Action OnUnStuck;

        [field: SerializeField] public LayerMask LayerMask { get; private set; }

        // SpriteRenderer sorting to be used when the projectile is stuck
        [field: SerializeField] public string InactiveSortingLayerName { get; private set; }
        [field: SerializeField] public float CheckDistance { get; private set; }

        private bool isStuck;
        private bool subscribedToDisableProjectileNotifier;
        private bool isSubscribedToStuckToLayerLogic;

        private Hitbox hitbox;
        private Pierce pierce;
        private DisableNotifier disableProjectileNotifier;
        private SpriteRenderer spriteRenderer;

        private string activeSortingLayerName;
        private float gravityScale;

        private Transform referenceTransform;
        private Transform _transform;

        private Vector3 offsetPosition;
        private Quaternion offsetRotation;

        private void OnEnable()
        {
            if (!isSubscribedToStuckToLayerLogic)
            {
                pierce.OutOfPierce += HandleOutOfPierce;
                isSubscribedToStuckToLayerLogic = true;
            }
        }

        protected override void Awake()
        {
            base.Awake();

            hitbox = GetComponent<Hitbox>();
            pierce = GetComponent<Pierce>();
        }

        private void Start()
        {
            gravityScale = rb.gravityScale;
            _transform = transform;
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            activeSortingLayerName = spriteRenderer.sortingLayerName;
        }

        protected override void Update()
        {
            base.Update();

            if (!isStuck)
                return;

            // Update position and rotation based on the reference transform
            if (!referenceTransform.gameObject.activeInHierarchy)
            {
                SetUnStuck();
                return;
            }

            var referenceRotation = referenceTransform.rotation;
            _transform.position = referenceTransform.position + referenceRotation * offsetPosition;
            _transform.rotation = referenceRotation * offsetRotation;
        }
        private void HandleOutOfPierce()
        {
            hitbox.OnRaycastHit2D += HandleRaycastHit2D;
            isSubscribedToStuckToLayerLogic = true;
        }

        private void HandleRaycastHit2D(RaycastHit2D[] hits)
        {
            if (isStuck)
            {
                return;
            }
                

            SetStuck();

            var boxHit = Physics2D.BoxCast(_transform.position, new Vector2(1f, 1f), 0, _transform.right, CheckDistance, LayerMask);


            if (boxHit)
            {
                SetReferenceTransformAndPoint(boxHit.transform, boxHit.point);
                return;
            }
            else
            {
                HandleDisableProjectileNotifier();
            }

            foreach (var hit in hits)
            {
                if (!hit.transform.gameObject.activeInHierarchy)
                {
                    HandleDisableProjectileNotifier();
                    return;
                }

                if (!LayerMaskUtilities.IsLayerInMask(hit, LayerMask))
                    continue;

                SetReferenceTransformAndPoint(hit.transform, hit.point);
                return;
            }
        }

        private void SetReferenceTransformAndPoint(Transform newReferenceTransform, Vector2 newPoint)
        {
            if (newReferenceTransform.TryGetComponent(out disableProjectileNotifier))
            {
                disableProjectileNotifier.OnDisableEvent += HandleDisableProjectileNotifier;
                subscribedToDisableProjectileNotifier = true;

                if (!newReferenceTransform.gameObject.activeInHierarchy)
                {
                    HandleDisableProjectileNotifier();
                    return;
                }
            }

            // Set projectile position to detected point
            _transform.position = newPoint;

            // Set reference transform and cache position and rotation offset
            referenceTransform = newReferenceTransform;
            offsetPosition = _transform.position - referenceTransform.position;
            offsetRotation = Quaternion.Inverse(referenceTransform.rotation) * _transform.rotation;
        }

        /* Set Rigidbody2D bodyType to static so that it is not affected by gravity and set sorting layer such that projectile appears behind 
         * other items
        */
        private void SetStuck()
        {
            isStuck = true;

            spriteRenderer.sortingLayerName = InactiveSortingLayerName;
            rb.velocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Static;

            OnStuck?.Invoke();
        }


        // Set Rigidbody2D bodyType to dynamic
        private void SetUnStuck()
        {
            isStuck = false;
            
            spriteRenderer.sortingLayerName = activeSortingLayerName;
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = gravityScale;

            OnUnStuck?.Invoke();
            
            pierce.OutOfPierce -= HandleOutOfPierce;
            hitbox.OnRaycastHit2D -= HandleRaycastHit2D;
            isSubscribedToStuckToLayerLogic = false;
        }

        private void HandleDisableProjectileNotifier()
        {
            SetUnStuck();

            if (!subscribedToDisableProjectileNotifier)
                return;

            disableProjectileNotifier.OnDisableEvent -= HandleDisableProjectileNotifier;
            subscribedToDisableProjectileNotifier = false;
        }

        protected override void ResetProjectile()
        {
            base.ResetProjectile();

            // Reset rigidbody state when projectile is reset from object pool
            if (isStuck)
            {
                SetUnStuck();
            }

            // Ensure rigidbody is in proper state for reuse
            rb.bodyType = RigidbodyType2D.Dynamic;
            if (gravityScale != 0)
                rb.gravityScale = gravityScale;
            rb.velocity = Vector2.zero;

            // Reset internal state
            isStuck = false;
            referenceTransform = null;
            offsetPosition = Vector3.zero;
            offsetRotation = Quaternion.identity;

            // Reset sprite layer if needed
            if (spriteRenderer != null && !string.IsNullOrEmpty(activeSortingLayerName))
            {
                spriteRenderer.sortingLayerName = activeSortingLayerName;
            }

            // Cleanup subscriptions
            if (subscribedToDisableProjectileNotifier && disableProjectileNotifier != null)
            {
                disableProjectileNotifier.OnDisableEvent -= HandleDisableProjectileNotifier;
                subscribedToDisableProjectileNotifier = false;
            }

            // Reset subscription flags
            isSubscribedToStuckToLayerLogic = false;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            hitbox.OnRaycastHit2D -= HandleRaycastHit2D;

            if (subscribedToDisableProjectileNotifier)
            {
                disableProjectileNotifier.OnDisableEvent -= HandleDisableProjectileNotifier;
            }
            pierce.OutOfPierce -= HandleOutOfPierce;
            isSubscribedToStuckToLayerLogic = false;
        }
    }
}
