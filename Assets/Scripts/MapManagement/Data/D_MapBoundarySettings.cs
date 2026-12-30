using UnityEngine;

namespace Powerfish.MapManagement.Data
{
    [CreateAssetMenu(fileName = "D_MapBoundarySettings", menuName = "Data/Map Data/Map Boundary Settings Data")]
    public class D_MapBoundarySettings : ScriptableObject
    {
        [field: Header("Cell-Based Grid System")]
        [field: SerializeField] public bool UseAutoChessGrid { get; private set; } = true;
        [field: SerializeField] public int CellSize { get; private set; } = 2;
        [field: SerializeField, Range(3, 15)] public int CellRowCount { get; private set; } = 3;
        [field: SerializeField, Range(3, 15)] public int CellColumnCount { get; private set; } = 3;
        [field: SerializeField, Range(3, 15)] public int MapCellRowsCount { get; private set; } = 7;
        [field: SerializeField, Range(3, 15)] public int MapCellColumnsCount { get; private set; } = 7;

        [field: Header("Spawn Area Control")]
        [field: SerializeField] public bool EnableUnspawnableArea { get; private set; } = true;

        [field: Header("Area Visualization")]
        [field: SerializeField] public bool ShowMainArea { get; private set; } = true;
        [field: SerializeField] public bool ShowUnspawnableArea { get; private set; } = true;
        [field: SerializeField] public bool ShowSpawnableArea { get; private set; } = true;

        [field: Header("Legacy Spatial Partitioning")]
        [field: SerializeField] public bool UseSpatialPartitioning { get; private set; } = true;
        [field: SerializeField] public float GridCellSize { get; private set; } = 5f;
        [field: SerializeField] public bool DebugDrawGrid { get; private set; } = true;

        [field: Header("Spawn Point Generation")]
        [field: SerializeField] public float SpawnPointDensity { get; private set; } = 1.0f;
        [field: SerializeField] public int MaxSpawnPointRetries { get; private set; } = 50;
        [field: SerializeField] public bool PreGenerateAllSpawnPoints { get; private set; } = true;

        public float TotalMapWidth => MapCellColumnsCount * CellColumnCount * CellSize;
        public float TotalMapHeight => MapCellRowsCount * CellRowCount * CellSize;
        public int TotalCellsCount => MapCellRowsCount * MapCellColumnsCount;
        public int SubCellsPerMainCell => CellRowCount * CellColumnCount;
        public int TotalSubCellsCount => TotalCellsCount * SubCellsPerMainCell;

        // Bottom center cell coordinates (safe zone)
        public Vector2Int CenterCellCoordinate => new Vector2Int(MapCellColumnsCount / 2, 0);

        // Map boundaries based on cell grid
        public float LeftBoundary => -TotalMapWidth * 0.5f;
        public float RightBoundary => TotalMapWidth * 0.5f;
        public float TopBoundary => TotalMapHeight * 0.5f;
        public float BottomBoundary => -TotalMapHeight * 0.5f;

        // Safe zone is the bottom center cell
        public float SafeZoneCellWidth => CellColumnCount * CellSize;
        public float SafeZoneCellHeight => CellRowCount * CellSize;
        public float SafeZoneLeftBoundary => -SafeZoneCellWidth * 0.5f;
        public float SafeZoneRightBoundary => SafeZoneCellWidth * 0.5f;
        public float SafeZoneTopBoundary => BottomBoundary + SafeZoneCellHeight;
        public float SafeZoneBottomBoundary => BottomBoundary;

        /// <summary>
        /// Check if a cell is the bottom center cell (safe zone)
        /// </summary>
        public bool IsBottomCenterCell(int col, int row)
        {
            return col == CenterCellCoordinate.x && row == CenterCellCoordinate.y;
        }

        /// <summary>
        /// Check if a cell is a neighbor of the bottom center cell (unspawnable if enabled)
        /// </summary>
        public bool IsNeighborOfBottomCenter(int col, int row)
        {
            var center = CenterCellCoordinate;
            int deltaCol = UnityEngine.Mathf.Abs(col - center.x);
            int deltaRow = UnityEngine.Mathf.Abs(row - center.y);

            // Check if it's an adjacent cell (including diagonals)
            return (deltaCol <= 1 && deltaRow <= 1) && !IsBottomCenterCell(col, row);
        }

        /// <summary>
        /// Get the cell type for spawning and visualization
        /// </summary>
        public MapCellType GetCellType(int col, int row)
        {
            if (IsBottomCenterCell(col, row))
                return MapCellType.SafeZone;

            if (EnableUnspawnableArea && IsNeighborOfBottomCenter(col, row))
                return MapCellType.UnspawnableNeighbor;

            return MapCellType.SpawnableArea;
        }

        /// <summary>
        /// Check if a cell coordinate is valid for enemy spawning
        /// </summary>
        public bool IsCellSpawnable(int col, int row)
        {
            // Check if cell is within grid bounds
            if (col < 0 || col >= MapCellColumnsCount || row < 0 || row >= MapCellRowsCount)
                return false;

            var cellType = GetCellType(col, row);
            return cellType == MapCellType.SpawnableArea;
        }

        /// <summary>
        /// Get all spawnable cell coordinates
        /// </summary>
        public System.Collections.Generic.List<Vector2Int> GetSpawnableCells()
        {
            var spawnableCells = new System.Collections.Generic.List<Vector2Int>();

            for (int row = 0; row < MapCellRowsCount; row++)
            {
                for (int col = 0; col < MapCellColumnsCount; col++)
                {
                    if (IsCellSpawnable(col, row))
                    {
                        spawnableCells.Add(new Vector2Int(col, row));
                    }
                }
            }

            return spawnableCells;
        }

        /// <summary>
        /// Get world position of a cell center
        /// </summary>
        public Vector2 GetCellWorldPosition(int col, int row)
        {
            Vector2 mapCenter = new Vector2(
                (LeftBoundary + RightBoundary) * 0.5f,
                (TopBoundary + BottomBoundary) * 0.5f
            );

            float totalMapWidth = TotalMapWidth;
            float totalMapHeight = TotalMapHeight;
            Vector2 startPosition = mapCenter - new Vector2(totalMapWidth * 0.5f, totalMapHeight * 0.5f);

            float mapCellWidth = CellColumnCount * CellSize;
            float mapCellHeight = CellRowCount * CellSize;

            return startPosition + new Vector2(
                col * mapCellWidth + mapCellWidth * 0.5f,
                row * mapCellHeight + mapCellHeight * 0.5f
            );
        }


        /// <summary>
        /// Safe zone (bottom center cell) içindeki tüm subcell'lerin dünya koordinatlarýný (Vector2) döndürür.
        /// </summary>
        public System.Collections.Generic.List<Vector2> GetSafeZoneSubCellWorldPositions()
        {
            var positions = new System.Collections.Generic.List<Vector2>();
            var center = CenterCellCoordinate;
            for (int subRow = 0; subRow < CellRowCount; subRow++)
            {
                for (int subCol = 0; subCol < CellColumnCount; subCol++)
                {
                    // Ana cell'in dünya pozisyonunu al
                    Vector2 mainCellWorldPos = GetCellWorldPosition(center.x, center.y);

                    // Subcell boyutlarý
                    float subCellWidth = CellSize;
                    float subCellHeight = CellSize;

                    // Ana cell'in sol alt köþe pozisyonu
                    float mainCellLeft = mainCellWorldPos.x - (CellColumnCount * subCellWidth) * 0.5f;
                    float mainCellBottom = mainCellWorldPos.y - (CellRowCount * subCellHeight) * 0.5f;

                    // Subcell'in merkez pozisyonu
                    float subCellCenterX = mainCellLeft + subCol * subCellWidth + subCellWidth * 0.5f;
                    float subCellCenterY = mainCellBottom + subRow * subCellHeight + subCellHeight * 0.5f;

                    positions.Add(new Vector2(subCellCenterX, subCellCenterY));
                }
            }
            return positions;
        }
    }

    /// <summary>
    /// Defines the type of map cell for spawning and visualization
    /// </summary>
    public enum MapCellType
    {
        SafeZone,           // Bottom center cell - cyan
        UnspawnableNeighbor, // Neighbor cells when unspawnable area is enabled - purple
        SpawnableArea       // All other cells - red (spawnable)
    }
}

