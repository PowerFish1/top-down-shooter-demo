using UnityEngine;

namespace Powerfish.CollectableSystem
{
    public class GoldCollectable : Collectable
    {
        [Header("Gold Settings")]
        [SerializeField] private int goldAmount = 1;

        [Header("Movement Settings")]
        [SerializeField] private float followSpeed = 5f;
        [SerializeField] private float smoothTime = 0.3f;

        private Vector3 velocity = Vector3.zero;

        public override void HandleCollected(GameObject collector)
        {
            // Add gold to player
            if (EntitySystem._Player._Player.Instance != null)
            {
                EntitySystem._Player._Player.Instance.TotalGold += goldAmount;
                Debug.Log($"Collected {goldAmount} gold. Total: {EntitySystem._Player._Player.Instance.TotalGold}");
            }

            base.HandleCollected(collector);
        }

        public override void OnTriggerEnter2D(Collider2D collision)
        {
            // Do nothing on enter, wait for trigger stay
        }

        private void OnTriggerStay2D(Collider2D collision)
        {
            if (collision.CompareTag("Collector"))
            {
                // Smooth follow towards collector while in trigger
                transform.position = Vector3.SmoothDamp(
                    transform.position,
                    collision.transform.position,
                    ref velocity,
                    smoothTime,
                    followSpeed
                );

                // Check if close enough to collect
                float distance = Vector2.Distance(transform.position, collision.transform.position);
                if (distance < 0.5f) // Collection distance threshold
                {
                    HandleCollected(collision.gameObject);
                }
            }
        }

        private void OnDisable()
        {
            // Reset state when returned to pool
            velocity = Vector3.zero;
        }
    }
}
