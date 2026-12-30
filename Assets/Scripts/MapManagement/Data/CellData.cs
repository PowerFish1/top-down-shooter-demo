using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.MapManagement
{
    [System.Serializable]
    public class MapCell
    {
        public Vector2Int MapCellCoordinate { get; set; }
        public Vector2 CenterPosition { get; set; }
        public Bounds Bounds { get; set; }
        public List<SubCell> SubCells { get; set; } = new List<SubCell>();
        public bool IsOccupied { get; set; }
        public bool IsInSafeZone { get; set; }

        public MapCell(Vector2Int coordinate, Vector2 center, float cellWidth, float cellHeight)
        {
            MapCellCoordinate = coordinate;
            CenterPosition = center;
            Bounds = new Bounds(center, new Vector3(cellWidth, cellHeight, 0));
        }
    }

    [System.Serializable]
    public class SubCell
    {
        public Vector2Int SubCellCoordinate { get; set; }
        public Vector2Int ParentMapCellCoordinate { get; set; }
        public Vector2 CenterPosition { get; set; }
        public Bounds Bounds { get; set; }
        public bool IsOccupied { get; set; }
        public bool IsInSafeZone { get; set; }

        public SubCell(Vector2Int coordinate, Vector2Int parentCoordinate, Vector2 center, float size)
        {
            SubCellCoordinate = coordinate;
            ParentMapCellCoordinate = parentCoordinate;
            CenterPosition = center;
            Bounds = new Bounds(center, new Vector3(size, size, 0));
        }
    }

    public enum CellOccupancyType
    {
        Empty,
        Entity,
        Player,
        Obstacle,
        Collectable
    }

    [System.Serializable]
    public class CellGrid
    {
        public MapCell[,] MainCells { get; private set; }
        public SubCell[,] AllSubCells { get; private set; }
        public Dictionary<Vector2Int, MapCell> CellLookup { get; private set; }
        public Dictionary<Vector2Int, SubCell> SubCellLookup { get; private set; }

        private int mapCellRows;
        private int mapCellColumns;
        private int subCellRows;
        private int subCellColumns;
        private float cellSize;

        public CellGrid(int mapRows, int mapColumns, int cellRows, int cellColumns, float cellSize, Vector2 mapCenter)
        {
            this.mapCellRows = mapRows;
            this.mapCellColumns = mapColumns;
            this.subCellRows = cellRows;
            this.subCellColumns = cellColumns;
            this.cellSize = cellSize;

            InitializeGrid(mapCenter);
        }

        private void InitializeGrid(Vector2 mapCenter)
        {
            MainCells = new MapCell[mapCellRows, mapCellColumns];
            CellLookup = new Dictionary<Vector2Int, MapCell>();
            SubCellLookup = new Dictionary<Vector2Int, SubCell>();

            float totalMapWidth = mapCellColumns * subCellColumns * cellSize;
            float totalMapHeight = mapCellRows * subCellRows * cellSize;
            
            Vector2 startPosition = mapCenter - new Vector2(totalMapWidth * 0.5f, totalMapHeight * 0.5f);

            for (int row = 0; row < mapCellRows; row++)
            {
                for (int col = 0; col < mapCellColumns; col++)
                {
                    Vector2Int mapCellCoord = new Vector2Int(col, row);
                    float mapCellWidth = subCellColumns * cellSize;
                    float mapCellHeight = subCellRows * cellSize;
                    
                    Vector2 mapCellCenter = startPosition + new Vector2(
                        col * mapCellWidth + mapCellWidth * 0.5f,
                        row * mapCellHeight + mapCellHeight * 0.5f
                    );

                    MapCell mapCell = new MapCell(mapCellCoord, mapCellCenter, mapCellWidth, mapCellHeight);
                    
                    for (int subRow = 0; subRow < subCellRows; subRow++)
                    {
                        for (int subCol = 0; subCol < subCellColumns; subCol++)
                        {
                            Vector2Int subCellCoord = new Vector2Int(subCol, subRow);
                            Vector2 subCellCenter = mapCellCenter - new Vector2(mapCellWidth * 0.5f, mapCellHeight * 0.5f) + 
                                                  new Vector2(subCol * cellSize + cellSize * 0.5f, subRow * cellSize + cellSize * 0.5f);

                            SubCell subCell = new SubCell(subCellCoord, mapCellCoord, subCellCenter, cellSize);
                            mapCell.SubCells.Add(subCell);
                            
                            Vector2Int globalSubCellCoord = new Vector2Int(
                                col * subCellColumns + subCol,
                                row * subCellRows + subRow
                            );
                            SubCellLookup[globalSubCellCoord] = subCell;
                        }
                    }

                    MainCells[row, col] = mapCell;
                    CellLookup[mapCellCoord] = mapCell;
                }
            }
        }

        public MapCell GetMapCellAtPosition(Vector2 worldPosition)
        {
            foreach (var cell in CellLookup.Values)
            {
                if (cell.Bounds.Contains(worldPosition))
                    return cell;
            }
            return null;
        }

        public SubCell GetSubCellAtPosition(Vector2 worldPosition)
        {
            foreach (var subCell in SubCellLookup.Values)
            {
                if (subCell.Bounds.Contains(worldPosition))
                    return subCell;
            }
            return null;
        }

        public MapCell GetMapCellByCoordinate(Vector2Int coordinate)
        {
            CellLookup.TryGetValue(coordinate, out MapCell cell);
            return cell;
        }

        public SubCell GetSubCellByGlobalCoordinate(Vector2Int globalCoordinate)
        {
            SubCellLookup.TryGetValue(globalCoordinate, out SubCell subCell);
            return subCell;
        }

        public List<Vector2> GetAllMapCellCenters()
        {
            List<Vector2> centers = new List<Vector2>();
            foreach (var cell in CellLookup.Values)
            {
                centers.Add(cell.CenterPosition);
            }
            return centers;
        }

        public List<Vector2> GetAllSubCellCenters()
        {
            List<Vector2> centers = new List<Vector2>();
            foreach (var subCell in SubCellLookup.Values)
            {
                centers.Add(subCell.CenterPosition);
            }
            return centers;
        }

        public List<Vector2> GetEmptyMapCellCenters()
        {
            List<Vector2> centers = new List<Vector2>();
            foreach (var cell in CellLookup.Values)
            {
                if (!cell.IsOccupied)
                    centers.Add(cell.CenterPosition);
            }
            return centers;
        }

        public List<Vector2> GetEmptySubCellCenters()
        {
            List<Vector2> centers = new List<Vector2>();
            foreach (var subCell in SubCellLookup.Values)
            {
                if (!subCell.IsOccupied)
                    centers.Add(subCell.CenterPosition);
            }
            return centers;
        }
    }
}