using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Powerfish.MapManagement.Data;

namespace Powerfish.MapManagement
{
    /// <summary>
    /// Manages game boundaries, spawn points, and spatial partitioning for optimized queries
    /// </summary>
    public class BoundaryManager : MonoBehaviour
    {
        public static BoundaryManager Instance;

        [field: Header("Boundary Settings"), SerializeField]
        public D_MapBoundarySettings MapBoundarySettingsData { get; private set; }

        #region Boundary Properties
        public EdgeCollider2D MapBoundary { get; private set; }
        public EdgeCollider2D SafeZoneBoundary { get; private set; }
        public Vector2[] MapBoundaryPoints { get; private set; }
        public Vector2[] SafeZoneBoundaryPoints { get; private set; }

        // Map grid for spatial partitioning
        private Dictionary<Vector2Int, List<MapPoint>> _spatialGrid;

        // Map points and spatial index
        private List<MapPoint> _allMapPoints = new List<MapPoint>();
        private HashSet<Vector2> _occupiedSpawnPoints = new HashSet<Vector2>();
        private System.Random _random = new System.Random();

        // Cell-based grid system
        public CellGrid CellGrid { get; private set; }
        public List<Vector2> MapCellCenters { get; private set; } = new List<Vector2>();
        public List<Vector2> SubCellCenters { get; private set; } = new List<Vector2>();

        // Cached values for performance
        private Bounds _mapBounds;
        private Bounds _safeZoneBounds;
        private float _gridStep;
        #endregion

        #region Unity Lifecycle Methods
        private void Awake()
        {
            // Implement singleton pattern
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            StartLevelBoundary();
        }

        #endregion

        #region Initialization Methods

        /// <summary>
        /// Start the level boundary setup process
        /// </summary>
        public void StartLevelBoundary()
        {
            if (MapBoundarySettingsData != null)
            {
                // Set grid step based on spawn point density
                _gridStep = 1.0f / MapBoundarySettingsData.SpawnPointDensity;

                InitializeBoundaries();
                
                // Initialize new cell-based grid system
                if (MapBoundarySettingsData.UseAutoChessGrid)
                {
                    InitializeCellGrid();
                }
                
                // Legacy systems
                if (MapBoundarySettingsData.PreGenerateAllSpawnPoints)
                {
                    GenerateMapPoints();
                }
                if (MapBoundarySettingsData.UseSpatialPartitioning)
                {
                    InitializeSpatialPartitioning();
                }
            }
        }


        /// <summary>
        /// Initialize boundary colliders and points
        /// </summary>
        public void InitializeBoundaries()
        {
            // Create map boundary collider
            //if (MapBoundary == null)
            //{
            //    MapBoundary = gameObject.AddComponent<EdgeCollider2D>();
            //}

            // Create safe zone boundary collider
            //if (SafeZoneBoundary == null)
            //{
            //    GameObject safeZoneObj = new GameObject("SafeZoneBoundary");
            //    safeZoneObj.transform.parent = transform;
            //    SafeZoneBoundary = safeZoneObj.AddComponent<EdgeCollider2D>();
            //    SafeZoneBoundary.isTrigger = true;
            //}

            // Get boundary values from settings
            float left = MapBoundarySettingsData.LeftBoundary;
            float right = MapBoundarySettingsData.RightBoundary;
            float top = MapBoundarySettingsData.TopBoundary;
            float bottom = MapBoundarySettingsData.BottomBoundary;

            float safeLeft = MapBoundarySettingsData.SafeZoneLeftBoundary;
            float safeRight = MapBoundarySettingsData.SafeZoneRightBoundary;
            float safeTop = MapBoundarySettingsData.SafeZoneTopBoundary;
            float safeBottom = MapBoundarySettingsData.SafeZoneBottomBoundary;

            // Define map boundary points
            MapBoundaryPoints = new Vector2[]
            {
                new Vector2(left, top),
                new Vector2(right, top),
                new Vector2(right, bottom),
                new Vector2(left, bottom),
                new Vector2(left, top)
            };
            //MapBoundary.points = MapBoundaryPoints;

            // Define safe zone boundary points
            SafeZoneBoundaryPoints = new Vector2[]
            {
                new Vector2(safeLeft, safeTop),
                new Vector2(safeRight, safeTop),
                new Vector2(safeRight, safeBottom),
                new Vector2(safeLeft, safeBottom),
                new Vector2(safeLeft, safeTop)
            };
            //SafeZoneBoundary.points = SafeZoneBoundaryPoints;

            // Create bounding boxes for fast containment checks
            _mapBounds = new Bounds(
                new Vector3((left + right) * 0.5f, (top + bottom) * 0.5f, 0),
                new Vector3(Mathf.Abs(right - left), Mathf.Abs(top - bottom), 0)
            );

            _safeZoneBounds = new Bounds(
                new Vector3((safeLeft + safeRight) * 0.5f, (safeTop + safeBottom) * 0.5f, 0),
                new Vector3(Mathf.Abs(safeRight - safeLeft), Mathf.Abs(safeTop - safeBottom), 0)
            );
        }


        /// <summary>
        /// Generate map points in a grid pattern
        /// </summary>
        private void GenerateMapPoints()
        {
            _allMapPoints.Clear();
            _occupiedSpawnPoints.Clear();

            int rows = Mathf.CeilToInt((MapBoundarySettingsData.TopBoundary - MapBoundarySettingsData.BottomBoundary) / _gridStep);
            int cols = Mathf.CeilToInt((MapBoundarySettingsData.RightBoundary - MapBoundarySettingsData.LeftBoundary) / _gridStep);

            for (int row = 0; row < rows; row++)
            {
                float y = MapBoundarySettingsData.BottomBoundary + row * _gridStep;

                for (int col = 0; col < cols; col++)
                {
                    float x = MapBoundarySettingsData.LeftBoundary + col * _gridStep;
                    Vector2 point = new Vector2(x, y);

                    // Check if point is inside the map boundary
                    if (!IsPointInBounds(point, _mapBounds))
                        continue;

                    // Determine if point is in safe zone
                    bool isInSafeZone = IsPointInBounds(point, _safeZoneBounds);

                    _allMapPoints.Add(new MapPoint
                    {
                        Position = point,
                        IsOccupied = false,
                        IsInSafeZone = isInSafeZone
                    });
                }
            }

            // Debug.Log($"Generated {_allMapPoints.Count} map points with density {LevelBoundarySettings.SpawnPointDensity}");
        }


        /// <summary>
        /// Initialize the new cell-based grid system for auto-chess gameplay
        /// </summary>
        private void InitializeCellGrid()
        {
            if (MapBoundarySettingsData == null) return;


            // Map center is always at (0,0) since boundaries are calculated from cell grid
            Vector2 mapCenter = Vector2.zero;

            // Create the cell grid
            CellGrid = new CellGrid(
                MapBoundarySettingsData.MapCellRowsCount,
                MapBoundarySettingsData.MapCellColumnsCount,
                MapBoundarySettingsData.CellRowCount,
                MapBoundarySettingsData.CellColumnCount,
                MapBoundarySettingsData.CellSize,
                mapCenter
            );

            // Cache centers for quick access
            MapCellCenters = CellGrid.GetAllMapCellCenters();
            SubCellCenters = CellGrid.GetAllSubCellCenters();

            // Mark cells that are in safe zone (center cell)
            MarkCenterCellAsSafeZone();
        }

        /// <summary>
        /// Mark the center cell as the safe zone
        /// </summary>
        private void MarkCenterCellAsSafeZone()
        {
            if (CellGrid == null) return;

            Vector2Int centerCoord = MapBoundarySettingsData.CenterCellCoordinate;
            
            foreach (var cell in CellGrid.CellLookup.Values)
            {
                // Mark only the center cell as safe zone
                bool isCenterCell = cell.MapCellCoordinate.Equals(centerCoord);
                cell.IsInSafeZone = isCenterCell;
                
                // Mark all sub-cells within the center map cell as safe zone
                foreach (var subCell in cell.SubCells)
                {
                    subCell.IsInSafeZone = isCenterCell;
                }
            }
        }

        /// <summary>
        /// Initialize spatial partitioning grid for efficient queries
        /// </summary>
        private void InitializeSpatialPartitioning()
        {
            _spatialGrid = new Dictionary<Vector2Int, List<MapPoint>>();

            // Create grid cells based on cell size
            foreach (var point in _allMapPoints)
            {
                Vector2Int cellCoord = WorldToGridPosition(point.Position);

                if (!_spatialGrid.ContainsKey(cellCoord))
                {
                    _spatialGrid[cellCoord] = new List<MapPoint>();
                }

                _spatialGrid[cellCoord].Add(point);
            }

            // Debug.Log($"Created spatial partitioning grid with {_spatialGrid.Count} cells");
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Find a valid spawn point with specified constraints
        /// </summary>
        /// <param name="includeSafeZone">Whether points in safe zone can be considered</param>
        /// <param name="allowOccupied">Whether already occupied points can be considered</param>
        /// <param name="nearPosition">Optional position to find points near</param>
        /// <param name="maxDistance">Maximum distance when nearPosition is specified</param>
        /// <returns>A valid spawn position based on constraints</returns>
        public Vector2 GetValidSpawnPoint(bool includeSafeZone = false, bool allowOccupied = false, Vector2? nearPosition = null, float maxDistance = float.MaxValue)
        {
            // Generate points on-demand if not pre-generated
            if (_allMapPoints.Count == 0 && !MapBoundarySettingsData.PreGenerateAllSpawnPoints)
            {
                GenerateMapPoints();
            }

            // If we need to find nearby points and spatial partitioning is enabled
            if (nearPosition.HasValue && MapBoundarySettingsData.UseSpatialPartitioning)
            {
                return GetNearbySpawnPointSpatial(nearPosition.Value, maxDistance, includeSafeZone, allowOccupied);
            }

            // Try to find a valid spawn point with retries
            for (int attempt = 0; attempt < MapBoundarySettingsData.MaxSpawnPointRetries; attempt++)
            {
                // Pick a random point from all available points
                int randomIndex = _random.Next(0, _allMapPoints.Count);
                MapPoint mapPoint = _allMapPoints[randomIndex];

                // Check if point meets criteria
                if (IsValidSpawnPoint(mapPoint, includeSafeZone, allowOccupied, nearPosition, maxDistance))
                {
                    if (!allowOccupied)
                    {
                        mapPoint.IsOccupied = true;
                        _occupiedSpawnPoints.Add(mapPoint.Position);
                    }
                    return mapPoint.Position;
                }
            }

            // If we couldn't find a valid spawn point, generate a random position within bounds
            Debug.LogWarning("Could not find valid spawn point after max retries, using random position");
            return GenerateRandomPositionInBounds(includeSafeZone);
        }


        /// <summary>
        /// Get a specific number of valid spawn points
        /// </summary>
        public List<Vector2> GetMultipleSpawnPoints(int count, bool includeSafeZone = true, bool allowOccupied = false, float minDistanceBetweenPoints = 2.0f)
        {
            List<Vector2> spawnPoints = new List<Vector2>(count);
            HashSet<Vector2> usedPoints = new HashSet<Vector2>();

            for (int i = 0; i < count; i++)
            {
                Vector2 newPoint = GetValidSpawnPoint(includeSafeZone, allowOccupied);

                // Ensure minimum distance between points
                if (minDistanceBetweenPoints > 0)
                {
                    int maxRetries = 10;
                    int retryCount = 0;

                    while (retryCount < maxRetries &&
                           spawnPoints.Any(p => Vector2.Distance(p, newPoint) < minDistanceBetweenPoints))
                    {
                        newPoint = GetValidSpawnPoint(includeSafeZone, allowOccupied);
                        retryCount++;
                    }
                }

                spawnPoints.Add(newPoint);
                usedPoints.Add(newPoint);
                MarkSpawnPoint(newPoint, true);
            }

            return spawnPoints;
        }


        /// <summary>
        /// Mark a spawn point as occupied or free
        /// </summary>
        public void MarkSpawnPoint(Vector2 position, bool isOccupied)
        {
            if (MapBoundarySettingsData.UseSpatialPartitioning)
            {
                // Use spatial partitioning to find and mark the point
                Vector2Int cellCoord = WorldToGridPosition(position);
                if (_spatialGrid.TryGetValue(cellCoord, out List<MapPoint> cellPoints))
                {
                    foreach (var point in cellPoints)
                    {
                        if (Vector2.Distance(point.Position, position) < 0.1f)
                        {
                            point.IsOccupied = isOccupied;
                            if (isOccupied)
                                _occupiedSpawnPoints.Add(position);
                            else
                                _occupiedSpawnPoints.Remove(position);
                            return;
                        }
                    }
                }
            }
            else
            {
                // Linear search if spatial partitioning is disabled
                MapPoint mapPoint = _allMapPoints.Find(p => Vector2.Distance(p.Position, position) < 0.1f);
                if (mapPoint != null)
                {
                    mapPoint.IsOccupied = isOccupied;
                    if (isOccupied)
                        _occupiedSpawnPoints.Add(position);
                    else
                        _occupiedSpawnPoints.Remove(position);
                }
            }
        }


        /// <summary>
        /// Check if a point is within map boundaries
        /// </summary>
        public bool IsPointInMapBoundary(Vector2 point)
        {
            return IsPointInBounds(point, _mapBounds);
        }


        /// <summary>
        /// Check if a point is within safe zone boundaries
        /// </summary>
        public bool IsPointInSafeZone(Vector2 point)
        {
            return IsPointInBounds(point, _safeZoneBounds);
        }


        /// <summary>
        /// Get the nearest free spawn point to a position
        /// </summary>
        public Vector2 GetNearestFreeSpawnPoint(Vector2 position, bool includeSafeZone = true)
        {
            if (MapBoundarySettingsData.UseSpatialPartitioning)
            {
                return GetNearbySpawnPointSpatial(position, float.MaxValue, includeSafeZone, false);
            }
            else
            {
                // Find closest valid point
                float closestDistance = float.MaxValue;
                MapPoint closestPoint = null;

                foreach (var point in _allMapPoints)
                {
                    if (point.IsOccupied || (!includeSafeZone && point.IsInSafeZone))
                        continue;

                    float distance = Vector2.Distance(position, point.Position);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestPoint = point;
                    }
                }

                if (closestPoint != null)
                {
                    closestPoint.IsOccupied = true;
                    _occupiedSpawnPoints.Add(closestPoint.Position);
                    return closestPoint.Position;
                }
            }

            // Fallback to random position
            return GetValidSpawnPoint(includeSafeZone, false);
        }


        /// <summary>
        /// Reset all spawn points to unoccupied state
        /// </summary>
        public void ResetAllSpawnPoints()
        {
            foreach (var point in _allMapPoints)
            {
                point.IsOccupied = false;
            }
            _occupiedSpawnPoints.Clear();
        }


        /// <summary>
        /// Get optimal direction to move towards from inside the safe zone towards map boundaries 
        /// </summary>
        public Vector2 GetDirectionFromSafeZoneToMapEdge(Vector2 position)
        {
            if (!IsPointInSafeZone(position))
                return Vector2.zero;

            Vector2 center = (Vector2)_safeZoneBounds.center;
            Vector2 direction = (position - center).normalized;

            if (direction.magnitude < 0.1f)
            {
                // If very close to center, choose a random direction
                float angle = Random.Range(0, 360) * Mathf.Deg2Rad;
                direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            }

            return direction;
        }

        #region Cell-Based Grid Methods

        /// <summary>
        /// Get the map cell at a specific coordinate
        /// </summary>
        public MapCell GetMapCell(Vector2Int coordinate)
        {
            return CellGrid?.GetMapCellByCoordinate(coordinate);
        }

        /// <summary>
        /// Get the map cell containing a world position
        /// </summary>
        public MapCell GetMapCellAtPosition(Vector2 worldPosition)
        {
            return CellGrid?.GetMapCellAtPosition(worldPosition);
        }

        /// <summary>
        /// Get the sub-cell containing a world position
        /// </summary>
        public SubCell GetSubCellAtPosition(Vector2 worldPosition)
        {
            return CellGrid?.GetSubCellAtPosition(worldPosition);
        }

        /// <summary>
        /// Get a random empty map cell center position for strategic placement
        /// </summary>
        public Vector2 GetRandomEmptyMapCellCenter()
        {
            if (CellGrid == null) return Vector2.zero;
            
            var emptyCells = CellGrid.GetEmptyMapCellCenters();
            if (emptyCells.Count == 0) return Vector2.zero;
            
            int randomIndex = _random.Next(0, emptyCells.Count);
            return emptyCells[randomIndex];
        }

        /// <summary>
        /// Get a random empty sub-cell center position for precise placement
        /// </summary>
        public Vector2 GetRandomEmptySubCellCenter()
        {
            if (CellGrid == null) return Vector2.zero;
            
            var emptyCells = CellGrid.GetEmptySubCellCenters();
            if (emptyCells.Count == 0) return Vector2.zero;
            
            int randomIndex = _random.Next(0, emptyCells.Count);
            return emptyCells[randomIndex];
        }

        /// <summary>
        /// Mark a map cell as occupied or free
        /// </summary>
        public void SetMapCellOccupancy(Vector2Int coordinate, bool isOccupied)
        {
            var cell = GetMapCell(coordinate);
            if (cell != null)
            {
                cell.IsOccupied = isOccupied;
            }
        }

        /// <summary>
        /// Mark a sub-cell as occupied or free
        /// </summary>
        public void SetSubCellOccupancy(Vector2 worldPosition, bool isOccupied)
        {
            var subCell = GetSubCellAtPosition(worldPosition);
            if (subCell != null)
            {
                subCell.IsOccupied = isOccupied;
            }
        }

        /// <summary>
        /// Get all available map cell centers (for character placement in auto-chess style)
        /// </summary>
        public List<Vector2> GetAvailableMapCellCenters(bool includeSafeZone = true)
        {
            if (CellGrid == null) return new List<Vector2>();

            List<Vector2> availableCenters = new List<Vector2>();
            foreach (var cell in CellGrid.CellLookup.Values)
            {
                if (cell.IsOccupied) continue;
                if (!includeSafeZone && cell.IsInSafeZone) continue;
                
                availableCenters.Add(cell.CenterPosition);
            }
            
            return availableCenters;
        }

        /// <summary>
        /// Get all available sub-cell centers for more precise placement
        /// </summary>
        public List<Vector2> GetAvailableSubCellCenters(bool includeSafeZone = true)
        {
            if (CellGrid == null) return new List<Vector2>();

            List<Vector2> availableCenters = new List<Vector2>();
            foreach (var subCell in CellGrid.SubCellLookup.Values)
            {
                if (subCell.IsOccupied) continue;
                if (!includeSafeZone && subCell.IsInSafeZone) continue;
                
                availableCenters.Add(subCell.CenterPosition);
            }
            
            return availableCenters;
        }

        /// <summary>
        /// Snap a world position to the nearest map cell center
        /// </summary>
        public Vector2 SnapToMapCellCenter(Vector2 worldPosition)
        {
            var cell = GetMapCellAtPosition(worldPosition);
            return cell?.CenterPosition ?? worldPosition;
        }

        /// <summary>
        /// Snap a world position to the nearest sub-cell center
        /// </summary>
        public Vector2 SnapToSubCellCenter(Vector2 worldPosition)
        {
            var subCell = GetSubCellAtPosition(worldPosition);
            return subCell?.CenterPosition ?? worldPosition;
        }

        /// <summary>
        /// Get the center cell (safe zone)
        /// </summary>
        public MapCell GetCenterCell()
        {
            return GetMapCell(MapBoundarySettingsData.CenterCellCoordinate);
        }

        /// <summary>
        /// Get the center cell's center position (safe zone center)
        /// </summary>
        public Vector2 GetCenterCellPosition()
        {
            var centerCell = GetCenterCell();
            return centerCell?.CenterPosition ?? Vector2.zero;
        }

        /// <summary>
        /// Check if a position is in the safe zone (center cell)
        /// </summary>
        public bool IsPositionInSafeZone(Vector2 position)
        {
            var cell = GetMapCellAtPosition(position);
            return cell != null && cell.IsInSafeZone;
        }

        #endregion

        #endregion


        #region Helper Methods
        /// <summary>
        /// Generate a random position within map boundaries
        /// </summary>
        private Vector2 GenerateRandomPositionInBounds(bool includeSafeZone)
        {
            float x, y;
            Vector2 position;
            bool isValid = false;
            int attempts = 0;

            while (!isValid && attempts < 30)
            {
                attempts++;

                x = Random.Range(MapBoundarySettingsData.LeftBoundary, MapBoundarySettingsData.RightBoundary);
                y = Random.Range(MapBoundarySettingsData.BottomBoundary, MapBoundarySettingsData.TopBoundary);
                position = new Vector2(x, y);

                if (IsPointInMapBoundary(position))
                {
                    bool inSafeZone = IsPointInSafeZone(position);
                    if (includeSafeZone || !inSafeZone)
                    {
                        // Check if position is in an unspawnable area
                        if (MapBoundarySettingsData.UseAutoChessGrid && CellGrid != null)
                        {
                            var cell = GetMapCellAtPosition(position);
                            if (cell != null)
                            {
                                var cellCoord = cell.MapCellCoordinate;
                                var cellType = MapBoundarySettingsData.GetCellType(cellCoord.x, cellCoord.y);

                                // Don't spawn in unspawnable neighbor areas
                                if (cellType == Data.MapCellType.UnspawnableNeighbor)
                                    continue;
                            }
                        }

                        return position;
                    }
                }
            }

            // Fallback position - use a spawnable area
            if (MapBoundarySettingsData.UseAutoChessGrid)
            {
                var spawnableCells = MapBoundarySettingsData.GetSpawnableCells();
                if (spawnableCells.Count > 0)
                {
                    var randomCell = spawnableCells[_random.Next(0, spawnableCells.Count)];
                    return MapBoundarySettingsData.GetCellWorldPosition(randomCell.x, randomCell.y);
                }
            }

            // Final fallback position
            return new Vector2(
                (MapBoundarySettingsData.LeftBoundary + MapBoundarySettingsData.RightBoundary) * 0.5f,
                (MapBoundarySettingsData.BottomBoundary + MapBoundarySettingsData.TopBoundary) * 0.5f
            );
        }


        /// <summary>
        /// Find a nearby spawn point using spatial partitioning
        /// </summary>
        private Vector2 GetNearbySpawnPointSpatial(Vector2 position, float maxDistance, bool includeSafeZone, bool allowOccupied)
        {
            Vector2Int centerCell = WorldToGridPosition(position);

            // Start with center cell and spiral outward to search nearby cells
            List<Vector2Int> searchCells = GetSpiralGridCoords(centerCell, Mathf.CeilToInt(maxDistance / MapBoundarySettingsData.GridCellSize));

            float closestDistance = float.MaxValue;
            MapPoint closestPoint = null;

            foreach (Vector2Int cellCoord in searchCells)
            {
                if (!_spatialGrid.TryGetValue(cellCoord, out List<MapPoint> cellPoints))
                    continue;

                foreach (var point in cellPoints)
                {
                    if (!IsValidSpawnPoint(point, includeSafeZone, allowOccupied))
                        continue;

                    float distance = Vector2.Distance(position, point.Position);
                    if (distance <= maxDistance && distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestPoint = point;
                    }
                }

                // If we found a point in this cell, no need to check farther cells
                if (closestPoint != null)
                    break;
            }

            if (closestPoint != null)
            {
                if (!allowOccupied)
                {
                    closestPoint.IsOccupied = true;
                    _occupiedSpawnPoints.Add(closestPoint.Position);
                }
                return closestPoint.Position;
            }

            // Fallback to a random position if no valid nearby point was found
            return GetValidSpawnPoint(includeSafeZone, allowOccupied);
        }


        /// <summary>
        /// Generate a list of grid coordinates in a spiral pattern from center
        /// </summary>
        private List<Vector2Int> GetSpiralGridCoords(Vector2Int center, int radius)
        {
            List<Vector2Int> result = new List<Vector2Int>();
            result.Add(center); // Start with center cell

            for (int layer = 1; layer <= radius; layer++)
            {
                // Top edge
                for (int i = -layer + 1; i <= layer; i++)
                    result.Add(new Vector2Int(center.x + i, center.y + layer));

                // Right edge
                for (int i = layer - 1; i >= -layer; i--)
                    result.Add(new Vector2Int(center.x + layer, center.y + i));

                // Bottom edge
                for (int i = layer - 1; i >= -layer; i--)
                    result.Add(new Vector2Int(center.x + i, center.y - layer));

                // Left edge
                for (int i = -layer + 1; i <= layer; i++)
                    result.Add(new Vector2Int(center.x - layer, center.y + i));
            }

            return result;
        }


        /// <summary>
        /// Check if a point is valid for spawning based on constraints
        /// </summary>
        private bool IsValidSpawnPoint(MapPoint point, bool includeSafeZone, bool allowOccupied, Vector2? nearPosition = null, float maxDistance = float.MaxValue)
        {
            if (!allowOccupied && point.IsOccupied)
                return false;

            if (!includeSafeZone && point.IsInSafeZone)
                return false;

            // Check if position is in an unspawnable area (neighbor cells)
            if (MapBoundarySettingsData.UseAutoChessGrid && CellGrid != null)
            {
                var cell = GetMapCellAtPosition(point.Position);
                if (cell != null)
                {
                    var cellCoord = cell.MapCellCoordinate;
                    var cellType = MapBoundarySettingsData.GetCellType(cellCoord.x, cellCoord.y);

                    // Don't spawn in unspawnable neighbor areas
                    if (cellType == Data.MapCellType.UnspawnableNeighbor)
                        return false;
                }
            }

            if (nearPosition.HasValue)
            {
                float distance = Vector2.Distance(point.Position, nearPosition.Value);
                if (distance > maxDistance)
                    return false;
            }

            return true;
        }


        /// <summary>
        /// Convert world position to grid cell coordinates for spatial partitioning
        /// </summary>
        private Vector2Int WorldToGridPosition(Vector2 worldPos)
        {
            return new Vector2Int(
                Mathf.FloorToInt(worldPos.x / MapBoundarySettingsData.GridCellSize),
                Mathf.FloorToInt(worldPos.y / MapBoundarySettingsData.GridCellSize)
            );
        }


        /// <summary>
        /// Fast bounds check using pre-calculated bounds
        /// </summary>
        private bool IsPointInBounds(Vector2 point, Bounds bounds)
        {
            return bounds.Contains(new Vector3(point.x, point.y, 0));
        }


        /// <summary>
        /// Set the boundary settings data for the map
        /// </summary>
        public void SetBoundarySettings(D_MapBoundarySettings boundarySettings)
        {
            MapBoundarySettingsData = boundarySettings;
        }

        #endregion

        #region Debug Methods

        private void OnDrawGizmosSelected()
        {
            if (MapBoundarySettingsData == null)
                return;

            // Draw map boundary
            Gizmos.color = Color.red;
            Gizmos.DrawLine(new Vector2(MapBoundarySettingsData.LeftBoundary, MapBoundarySettingsData.TopBoundary),
                           new Vector2(MapBoundarySettingsData.RightBoundary, MapBoundarySettingsData.TopBoundary));
            Gizmos.DrawLine(new Vector2(MapBoundarySettingsData.RightBoundary, MapBoundarySettingsData.TopBoundary),
                           new Vector2(MapBoundarySettingsData.RightBoundary, MapBoundarySettingsData.BottomBoundary));
            Gizmos.DrawLine(new Vector2(MapBoundarySettingsData.RightBoundary, MapBoundarySettingsData.BottomBoundary),
                           new Vector2(MapBoundarySettingsData.LeftBoundary, MapBoundarySettingsData.BottomBoundary));
            Gizmos.DrawLine(new Vector2(MapBoundarySettingsData.LeftBoundary, MapBoundarySettingsData.BottomBoundary),
                           new Vector2(MapBoundarySettingsData.LeftBoundary, MapBoundarySettingsData.TopBoundary));

            // Draw safe zone boundary
            Gizmos.color = Color.green;
            Gizmos.DrawLine(new Vector2(MapBoundarySettingsData.SafeZoneLeftBoundary, MapBoundarySettingsData.SafeZoneTopBoundary),
                           new Vector2(MapBoundarySettingsData.SafeZoneRightBoundary, MapBoundarySettingsData.SafeZoneTopBoundary));
            Gizmos.DrawLine(new Vector2(MapBoundarySettingsData.SafeZoneRightBoundary, MapBoundarySettingsData.SafeZoneTopBoundary),
                           new Vector2(MapBoundarySettingsData.SafeZoneRightBoundary, MapBoundarySettingsData.SafeZoneBottomBoundary));
            Gizmos.DrawLine(new Vector2(MapBoundarySettingsData.SafeZoneRightBoundary, MapBoundarySettingsData.SafeZoneBottomBoundary),
                           new Vector2(MapBoundarySettingsData.SafeZoneLeftBoundary, MapBoundarySettingsData.SafeZoneBottomBoundary));
            Gizmos.DrawLine(new Vector2(MapBoundarySettingsData.SafeZoneLeftBoundary, MapBoundarySettingsData.SafeZoneBottomBoundary),
                           new Vector2(MapBoundarySettingsData.SafeZoneLeftBoundary, MapBoundarySettingsData.SafeZoneTopBoundary));

            // Draw cell-based grid system if enabled
            if (MapBoundarySettingsData.UseAutoChessGrid && CellGrid != null)
            {
                // Draw main cell boundaries
                Gizmos.color = Color.cyan;
                foreach (var cell in CellGrid.CellLookup.Values)
                {
                    DrawCellBounds(cell.Bounds);
                    
                    // Draw cell center
                    Gizmos.color = cell.IsOccupied ? Color.red : (cell.IsInSafeZone ? Color.green : Color.cyan);
                    Gizmos.DrawWireSphere(cell.CenterPosition, 0.2f);
                }

                // Draw sub-cell boundaries and centers
                Gizmos.color = Color.yellow;
                foreach (var subCell in CellGrid.SubCellLookup.Values)
                {
                    DrawCellBounds(subCell.Bounds);
                    
                    // Draw sub-cell center
                    Gizmos.color = subCell.IsOccupied ? Color.red : (subCell.IsInSafeZone ? Color.green : Color.yellow);
                    Gizmos.DrawSphere(subCell.CenterPosition, 0.1f);
                }
            }

            // Optionally draw legacy spawn points (limited number for performance)
            if (!MapBoundarySettingsData.UseAutoChessGrid && _allMapPoints != null && _allMapPoints.Count > 0)
            {
                int maxPointsToDraw = Mathf.Min(100, _allMapPoints.Count);
                for (int i = 0; i < maxPointsToDraw; i += 5) // Draw every 5th point to avoid cluttering
                {
                    MapPoint point = _allMapPoints[i];
                    Gizmos.color = point.IsOccupied ? Color.red : (point.IsInSafeZone ? Color.green : Color.blue);
                    Gizmos.DrawSphere(point.Position, 0.1f);
                }
            }
        }

        /// <summary>
        /// Helper method to draw cell bounds as wireframe
        /// </summary>
        private void DrawCellBounds(Bounds bounds)
        {
            Vector3 center = bounds.center;
            Vector3 size = bounds.size;

            Vector3 bl = center - new Vector3(size.x * 0.5f, size.y * 0.5f, 0);
            Vector3 br = center + new Vector3(size.x * 0.5f, -size.y * 0.5f, 0);
            Vector3 tr = center + new Vector3(size.x * 0.5f, size.y * 0.5f, 0);
            Vector3 tl = center + new Vector3(-size.x * 0.5f, size.y * 0.5f, 0);

            Gizmos.DrawLine(bl, br);
            Gizmos.DrawLine(br, tr);
            Gizmos.DrawLine(tr, tl);
            Gizmos.DrawLine(tl, bl);
        }

        #endregion
    }

    /// <summary>
    /// Data structure for map points
    /// </summary>
    public class MapPoint
    {
        public Vector2 Position { get; set; }
        public bool IsOccupied { get; set; }
        public bool IsInSafeZone { get; set; }
    }
}