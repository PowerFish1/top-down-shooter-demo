using System;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.CoreSystem.CoreComponents
{
    public class LayerCollisionCheck : CoreComponent
    {
        [SerializeField] private LayerMask targetLayers;

        public List<GameObject> TargetsInRange { get; private set; } = new List<GameObject>();
        public bool IsTargetInRange => TargetsInRange.Count > 0;
            
        private Collider2D triggerCollider;

        public event Action<GameObject> OnTargetEnter;
        public event Action<GameObject> OnTargetExit;

        protected override void Awake()
        {
            base.Awake();

            // Get the trigger collider
            triggerCollider = GetComponent<Collider2D>();

            if (triggerCollider == null || !triggerCollider.isTrigger)
            {
                Debug.LogError($"{gameObject.name} does not have a trigger collider or IsTrigger is not enabled!");
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsValidTarget(other.gameObject) && !TargetsInRange.Contains(other.gameObject))
            {
                TargetsInRange.Add(other.gameObject);
                OnTargetEnter?.Invoke(other.gameObject);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (IsValidTarget(other.gameObject))
            {
                TargetsInRange.Remove(other.gameObject);
                OnTargetExit?.Invoke(other.gameObject);
            }
        }

        public bool IsValidTarget(GameObject target)
        {
            // Layer check
            bool isInLayer = ((1 << target.layer) & targetLayers.value) != 0;
            return isInLayer;
        }

        public void SetTriggerActive(bool isActive)
        {
            triggerCollider.enabled = isActive;
        }
    }
}
