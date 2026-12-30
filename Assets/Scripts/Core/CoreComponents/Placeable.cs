using Powerfish.GameManagement.Placement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Powerfish.CoreSystem.CoreComponents
{
    /// <summary>
    /// Core component that makes any entity placeable on the game board
    /// Works with subcells within the safe zone and handles drag and drop mechanics
    /// </summary>
    public class Placeable : CoreComponent
    {
        [Header("Placement Settings")]
        [SerializeField] private LayerMask placeableLayerMask;
        [SerializeField] private bool isPlaceable = true;
        [SerializeField] private bool isDragging = false;
        [SerializeField] private bool isSellable = true;

        private Vector2 originalPosition;
        private Movement movement;

        public bool IsDragging => isDragging;
        public bool IsSellable => isSellable;

        public override void Initialize()
        {
            base.Initialize();
            movement = Core.GetCoreComponent<Movement>();
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            HandleRaycastDrag();
        }

        private void HandleRaycastDrag()
        {
            if (!isPlaceable) return;

            // Select the object to drag
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                Vector3 mouseScreenPos = Mouse.current.position.ReadValue();
                mouseScreenPos.z = -Camera.main.transform.position.z;
                Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);

                RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero, 3f, placeableLayerMask);

                
                if (hit && hit.transform == Core.Root.transform)
                {
                    isDragging = true;
                    originalPosition = Core.Root.transform.position;
                    movement?.DisableRigidbody();
                    PlacementController.Instance.CurrentDraggingPlaceable = this;
                }
            }

            // After selecting, drag the object with the mouse
            if (isDragging)
            {
                Vector3 mouseScreenPos = Mouse.current.position.ReadValue();
                mouseScreenPos.z = -Camera.main.transform.position.z;
                Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
                Core.Root.transform.position = mouseWorldPos;
            }


            // Release the object to place it
            if (Mouse.current.leftButton.wasReleasedThisFrame && isDragging)
            {
                isDragging = false;
                movement?.EnableRigidbody();
                PlacementController.Instance.CurrentDraggingPlaceable = null;

                // Try to place at the closest slot
                Vector2 currentPosition = Core.Root.transform.position;
                if (PlacementController.Instance != null)
                {
                    bool placed = PlacementController.Instance.TryPlaceAtClosestSlot(this, currentPosition);

                    // If placement failed, return to original position
                    if (!placed)
                    {
                        Core.Root.transform.position = originalPosition;
                    }
                    else
                    {
                    }
                }
                else
                {
                    Debug.LogWarning("PlacementController.Instance is null!");
                }
            }
        }

        public void SetPlaceable(bool canBePlaced)
        {
            isPlaceable = canBePlaced;
        }
    }
}