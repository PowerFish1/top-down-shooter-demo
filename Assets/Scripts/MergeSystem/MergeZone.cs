using Powerfish.CoreSystem.CoreComponents;
using UnityEngine;

namespace Powerfish.MergeSystem
{
    /// <summary>
    /// Simple zone component for changing character layers using the new MergeRegistrar system
    /// Replaces CharacterLayerChanger trigger functionality
    /// </summary>
    public class MergeZone : MonoBehaviour
    {
        [Header("Zone Settings")]
        [SerializeField] private BoardState targetLayer = BoardState.Board;
        [SerializeField] private bool changeOnTriggerEnter = true;

        [Header("Visual Feedback")]
        [SerializeField] private Color benchColor = Color.blue;
        [SerializeField] private Color boardColor = Color.red;
        [SerializeField] private SpriteRenderer visualIndicator;

        private void Start()
        {
            UpdateVisualIndicator();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (changeOnTriggerEnter)
            {
                MergeRegistrar.TryChangeCharacterLayer(other.gameObject, targetLayer);
            }
        }

        /// <summary>
        /// Set the target layer for this zone
        /// </summary>
        public void SetTargetLayer(BoardState layer)
        {
            targetLayer = layer;
            UpdateVisualIndicator();
        }

        private void UpdateVisualIndicator()
        {
            if (visualIndicator != null)
            {
                visualIndicator.color = targetLayer == BoardState.Bench ? benchColor : boardColor;
            }
        }

        #region Editor Helpers

#if UNITY_EDITOR
        private void OnValidate()
        {
            UpdateVisualIndicator();
        }

        private void OnDrawGizmos()
        {
            // Draw zone indicator
            Gizmos.color = targetLayer == BoardState.Bench ? benchColor : boardColor;
            Gizmos.color = new Color(Gizmos.color.r, Gizmos.color.g, Gizmos.color.b, 0.3f);

            // Draw based on collider if available
            var collider = GetComponent<Collider2D>();
            if (collider != null)
            {
                if (collider is BoxCollider2D boxCollider)
                {
                    Gizmos.matrix = transform.localToWorldMatrix;
                    Gizmos.DrawCube(boxCollider.offset, boxCollider.size);
                }
                else if (collider is CircleCollider2D circleCollider)
                {
                    Gizmos.matrix = transform.localToWorldMatrix;
                    Gizmos.DrawSphere(circleCollider.offset, circleCollider.radius);
                }
            }
            else
            {
                // Default zone size
                Gizmos.DrawCube(transform.position, Vector3.one);
            }

            // Draw label
            UnityEditor.Handles.Label(transform.position, $"{targetLayer} Zone");
        }
#endif

        #endregion
    }
}