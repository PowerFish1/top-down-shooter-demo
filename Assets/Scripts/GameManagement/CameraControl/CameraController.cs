using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Powerfish.MapManagement;
using Powerfish.EntitySystem._Player;
using Powerfish.LevelManagement;
using System;
using UnityEngine.InputSystem;

namespace Powerfish.GameManagement.CameraControl
{
    public class CameraController : MonoBehaviour
    {
        [Header("Zoom Settings")]
        [SerializeField] private float zoomSpeed = 0.01f;
        [SerializeField] private float minZoom = 2f;
        [SerializeField] private float maxZoom = 20f;

        [Header("Pan Settings")]
        [SerializeField] private float panSpeed = 20f;
        [SerializeField] private bool enableEdgePanning = true;
        [SerializeField] private float edgePanBorder = 20f;

        [Header("Boundary Settings")]
        [SerializeField] private bool useMapBoundaries = true;
        [SerializeField] private float boundaryPadding = 1f;

        [Header("Default Settings")]
        [SerializeField] private Vector3 defaultPosition = new Vector3(0, -27, -10);
        [SerializeField] private float defaultZoom = 20f;

        private Camera cam;
        private Vector3 dragOrigin;
        private bool isDragging;
        private Vector2 minBounds;
        private Vector2 maxBounds;
        private PlayerInputHandler inputHandler;

        private void Awake()
        {
            cam = GetComponent<Camera>();
        }

        private void Start()
        {
            if (useMapBoundaries)
            {
                CalculateBoundariesFromMap();
            }

            // Subscribe to player input events
            if (_Player.Instance != null && _Player.Instance.InputHandler != null)
            {
                inputHandler = _Player.Instance.InputHandler;
                inputHandler.OnResetCameraCall += ResetCameraToDefault;
                inputHandler.OnCameraZoom += HandleCameraZoom;
            }

            if (LevelManagement.LevelManager.Instance != null)
            {
                LevelManagement.LevelManager.Instance.OnLevelStatusChanged += HandleLevelStatusChanged;
                
            }

            // Set camera to default position
            ResetCameraToDefault();

        }

        private void HandleLevelStatusChanged(LevelStates status)
        {
            if (status == LevelManagement.LevelStates.WaitingForStart)
            {
                // Reset camera when a new level is loading
                ResetCameraToDefault();
            }
        }

        private void CalculateBoundariesFromMap()
        {
            if (BoundaryManager.Instance == null || BoundaryManager.Instance.MapBoundarySettingsData == null)
                return;

            var mapSettings = BoundaryManager.Instance.MapBoundarySettingsData;

            // Get the map cell dimensions
            int mapCellRows = mapSettings.MapCellRowsCount;
            int mapCellCols = mapSettings.MapCellColumnsCount;
            int cellRowCount = mapSettings.CellRowCount;
            int cellColCount = mapSettings.CellColumnCount;
            float cellSize = mapSettings.CellSize;

            // Calculate how many cells from the edge the unspawnable area extends
            // The safe zone is at bottom center (3,0) and neighbors are 1 cell away
            Vector2Int centerCell = mapSettings.CenterCellCoordinate;

            // The unspawnable area is 1 cell away from safe zone
            // So the spawnable area starts at 2 cells from the safe zone
            float mapCellWidth = cellColCount * cellSize;
            float mapCellHeight = cellRowCount * cellSize;

            // Calculate boundaries to show only up to unspawnable neighbors (not spawnable area)
            // From the center, we want to show: safe zone (0) + neighbor (1) = 2 cells in each direction
            float visibleCellsFromCenter = 1.5f; // Show safe zone + neighbors + a bit of padding

            // Calculate actual bounds
            Vector2 centerPosition = mapSettings.GetCellWorldPosition(centerCell.x, centerCell.y);

            // Shift the boundary center down by 1 map cell height
            float boundaryOffsetY = mapCellHeight * 1.5f;

            minBounds = new Vector2(
                centerPosition.x - (visibleCellsFromCenter * mapCellWidth) - boundaryPadding,
                centerPosition.y - boundaryPadding - boundaryOffsetY
            );

            maxBounds = new Vector2(
                centerPosition.x + (visibleCellsFromCenter * mapCellWidth) + boundaryPadding,
                centerPosition.y + (visibleCellsFromCenter * 2 * mapCellHeight) + boundaryPadding - boundaryOffsetY
            );
        }

        private void Update()
        {
            // Disable camera controls when reset camera button is held
            bool isResetHeld = inputHandler != null && inputHandler.IsResetCameraHeld;

            if (!isResetHeld)
            {
                HandlePanning();
            }
        }

        private void HandleCameraZoom(float scrollValue)
        {
            // Disable zoom when reset camera button is held
            bool isResetHeld = inputHandler != null && inputHandler.IsResetCameraHeld;

            if (isResetHeld)
                return;

            float newSize = cam.orthographicSize - scrollValue * zoomSpeed;
            cam.orthographicSize = Mathf.Clamp(newSize, minZoom, maxZoom);
        }

        private void ResetCameraToDefault()
        {
            cam.transform.position = defaultPosition;
            cam.orthographicSize = defaultZoom;
        }

        private void HandlePanning()
        {
            // Edge panning
            if (enableEdgePanning)
            {
                Vector3 pan = Vector3.zero;

                if (Input.mousePosition.x >= Screen.width - edgePanBorder)
                    pan.x = panSpeed * Time.deltaTime;
                else if (Input.mousePosition.x <= edgePanBorder)
                    pan.x = -panSpeed * Time.deltaTime;

                if (Input.mousePosition.y >= Screen.height - edgePanBorder)
                    pan.y = panSpeed * Time.deltaTime;
                else if (Input.mousePosition.y <= edgePanBorder)
                    pan.y = -panSpeed * Time.deltaTime;

                Vector3 newPosition = transform.position + pan;

                if (useMapBoundaries)
                {
                    newPosition = ClampCameraPosition(newPosition);
                }

                transform.position = newPosition;
            }
        }

        private Vector3 ClampCameraPosition(Vector3 targetPosition)
        {
            // Calculate camera bounds based on current orthographic size
            float vertExtent = cam.orthographicSize;
            float horzExtent = vertExtent * Screen.width / Screen.height;

            // Clamp camera position so the edges don't go beyond the map boundaries
            float clampedX = Mathf.Clamp(targetPosition.x,
                minBounds.x + horzExtent,
                maxBounds.x - horzExtent);

            float clampedY = Mathf.Clamp(targetPosition.y,
                minBounds.y + vertExtent,
                maxBounds.y - vertExtent);

            return new Vector3(clampedX, clampedY, targetPosition.z);
        }

        private void OnDestroy()
        {
            if (inputHandler != null)
            {
                inputHandler.OnResetCameraCall -= ResetCameraToDefault;
                inputHandler.OnCameraZoom -= HandleCameraZoom;
            }

            if (LevelManagement.LevelManager.Instance != null)
            {
                LevelManagement.LevelManager.Instance.OnLevelStatusChanged -= HandleLevelStatusChanged;
            }
        }

        private void OnDrawGizmos()
        {
            if (!useMapBoundaries)
                return;

            // Draw camera center position boundaries
            Gizmos.color = Color.yellow;
            Vector3 bottomLeft = new Vector3(minBounds.x, minBounds.y, 0);
            Vector3 bottomRight = new Vector3(maxBounds.x, minBounds.y, 0);
            Vector3 topRight = new Vector3(maxBounds.x, maxBounds.y, 0);
            Vector3 topLeft = new Vector3(minBounds.x, maxBounds.y, 0);

            Gizmos.DrawLine(bottomLeft, bottomRight);
            Gizmos.DrawLine(bottomRight, topRight);
            Gizmos.DrawLine(topRight, topLeft);
            Gizmos.DrawLine(topLeft, bottomLeft);

            // Draw default position
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(defaultPosition, 0.5f);
            Gizmos.DrawLine(defaultPosition + Vector3.left * 0.5f, defaultPosition + Vector3.right * 0.5f);
            Gizmos.DrawLine(defaultPosition + Vector3.down * 0.5f, defaultPosition + Vector3.up * 0.5f);
        }
    }
}
