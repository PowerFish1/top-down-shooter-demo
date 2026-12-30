using UnityEditor;
using UnityEngine;

namespace Powerfish.MapManagement.Data
{
    [CustomEditor(typeof(D_MapBoundarySettings))]
    public class E_D_MapBoundarySettings : Editor
    {
        private D_MapBoundarySettings settings;
        private bool showGridVisualization = true;

        private void OnEnable()
        {
            settings = (D_MapBoundarySettings)target;
            SceneView.duringSceneGui += OnSceneGUI;
        }

        private void OnDisable()
        {
            SceneView.duringSceneGui -= OnSceneGUI;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            // Draw Cell-Based Grid System with custom odd sliders
            DrawCellGridSystemFields();

            // Draw remaining fields normally
            DrawRemainingFields();

            // Display calculated values for the cell system
            if (settings.UseAutoChessGrid)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Calculated Cell Grid Information", EditorStyles.boldLabel);
                
                EditorGUI.BeginDisabledGroup(true);
                EditorGUILayout.FloatField("Total Map Width", settings.TotalMapWidth);
                EditorGUILayout.FloatField("Total Map Height", settings.TotalMapHeight);
                EditorGUILayout.IntField("Total Main Cells", settings.TotalCellsCount);
                EditorGUILayout.IntField("Sub-Cells per Main Cell", settings.SubCellsPerMainCell);
                EditorGUILayout.IntField("Total Sub-Cells", settings.TotalSubCellsCount);
                EditorGUILayout.Vector2IntField("Bottom Center Cell (Safe Zone)", settings.CenterCellCoordinate);
                EditorGUI.EndDisabledGroup();

                EditorGUILayout.Space();

                // Color legend
                EditorGUILayout.LabelField("Visualization Legend:", EditorStyles.boldLabel);
                EditorGUILayout.LabelField("• Green Lines: Main cell grid structure", EditorStyles.miniLabel);
                EditorGUILayout.LabelField("• Yellow Lines: Sub-cell grid structure", EditorStyles.miniLabel);
                EditorGUILayout.LabelField("• Area Frames: Individual map cell boundaries (toggle each type)", EditorStyles.miniLabel);
                EditorGUILayout.LabelField("  - Cyan Frame: Safe Zone", EditorStyles.miniLabel);
                if (settings.EnableUnspawnableArea)
                {
                    EditorGUILayout.LabelField("  - Purple Frame: Unspawnable Neighbor Cells", EditorStyles.miniLabel);
                    EditorGUILayout.LabelField("  - Red Frame: Spawnable Area", EditorStyles.miniLabel);
                }
                else
                {
                    EditorGUILayout.LabelField("  - Red Frame: All Spawnable Area (Unspawnable disabled)", EditorStyles.miniLabel);
                }

                EditorGUILayout.Space();

                showGridVisualization = EditorGUILayout.Toggle("Show Grid Visualization", showGridVisualization);
                
                if (GUILayout.Button("Update Grid Visualization"))
                {
                    showGridVisualization = true;
                    SceneView.RepaintAll();
                }
                
                if (GUILayout.Button("Hide Grid Visualization"))
                {
                    showGridVisualization = false;
                    SceneView.RepaintAll();
                }
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawCellGridSystemFields()
        {
            EditorGUILayout.LabelField("Cell-Based Grid System", EditorStyles.boldLabel);

            // UseAutoChessGrid
            var useAutoChessGridProp = serializedObject.FindProperty("<UseAutoChessGrid>k__BackingField");
            EditorGUILayout.PropertyField(useAutoChessGridProp, new GUIContent("Use Auto Chess Grid"));

            // CellSize
            var cellSizeProp = serializedObject.FindProperty("<CellSize>k__BackingField");
            EditorGUILayout.PropertyField(cellSizeProp, new GUIContent("Cell Size"));

            // Custom odd-only sliders
            DrawOddSlider("Cell Row Count", "<CellRowCount>k__BackingField", 3, 15);
            DrawOddSlider("Cell Column Count", "<CellColumnCount>k__BackingField", 3, 15);
            DrawOddSlider("Map Cell Rows Count", "<MapCellRowsCount>k__BackingField", 3, 15);
            DrawOddSlider("Map Cell Columns Count", "<MapCellColumnsCount>k__BackingField", 3, 15);

            EditorGUILayout.Space();

            // Spawn Area Control
            EditorGUILayout.LabelField("Spawn Area Control", EditorStyles.boldLabel);
            var enableUnspawnableProp = serializedObject.FindProperty("<EnableUnspawnableArea>k__BackingField");
            EditorGUILayout.PropertyField(enableUnspawnableProp, new GUIContent("Enable Unspawnable Area", "When enabled, neighbor cells of bottom center are unspawnable (purple). When disabled, all cells except safe zone are spawnable (red)."));

            EditorGUILayout.Space();

            // Area Visualization
            EditorGUILayout.LabelField("Area Visualization", EditorStyles.boldLabel);
            var showMainAreaProp = serializedObject.FindProperty("<ShowMainArea>k__BackingField");
            var showUnspawnableAreaProp = serializedObject.FindProperty("<ShowUnspawnableArea>k__BackingField");
            var showSpawnableAreaProp = serializedObject.FindProperty("<ShowSpawnableArea>k__BackingField");

            EditorGUILayout.PropertyField(showMainAreaProp, new GUIContent("Show Main Area", "Show cyan frames around safe zone cells"));
            EditorGUILayout.PropertyField(showUnspawnableAreaProp, new GUIContent("Show Unspawnable Area", "Show purple frames around unspawnable neighbor cells"));
            EditorGUILayout.PropertyField(showSpawnableAreaProp, new GUIContent("Show Spawnable Area", "Show red frames around spawnable cells"));
        }

        private void DrawOddSlider(string label, string propertyName, int min, int max)
        {
            var property = serializedObject.FindProperty(propertyName);
            if (property != null)
            {
                int currentValue = property.intValue;
                
                // Ensure current value is odd
                if (currentValue % 2 == 0)
                {
                    currentValue = Mathf.Clamp(currentValue + 1, min, max);
                    property.intValue = currentValue;
                }

                // Create list of odd values
                var oddValues = new System.Collections.Generic.List<int>();
                for (int i = min; i <= max; i += 2)
                {
                    oddValues.Add(i);
                }

                // Find current index
                int currentIndex = oddValues.IndexOf(currentValue);
                if (currentIndex == -1)
                {
                    currentIndex = 0;
                    property.intValue = oddValues[0];
                }

                // Draw slider with labels showing actual values
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(label, GUILayout.Width(150));
                
                int newIndex = EditorGUILayout.IntSlider(currentIndex, 0, oddValues.Count - 1);
                
                EditorGUILayout.LabelField($"{oddValues[newIndex]}", EditorStyles.miniLabel, GUILayout.Width(30));
                EditorGUILayout.EndHorizontal();
                
                // Update property if changed
                if (newIndex != currentIndex)
                {
                    property.intValue = oddValues[newIndex];
                }
            }
        }

        private void DrawRemainingFields()
        {
            EditorGUILayout.Space();
            
            // Legacy Spatial Partitioning
            EditorGUILayout.LabelField("Legacy Spatial Partitioning", EditorStyles.boldLabel);
            var useSpatialProp = serializedObject.FindProperty("<UseSpatialPartitioning>k__BackingField");
            var gridCellSizeProp = serializedObject.FindProperty("<GridCellSize>k__BackingField");
            var debugDrawProp = serializedObject.FindProperty("<DebugDrawGrid>k__BackingField");
            
            EditorGUILayout.PropertyField(useSpatialProp, new GUIContent("Use Spatial Partitioning"));
            EditorGUILayout.PropertyField(gridCellSizeProp, new GUIContent("Grid Cell Size"));
            EditorGUILayout.PropertyField(debugDrawProp, new GUIContent("Debug Draw Grid"));

            EditorGUILayout.Space();

            // Spawn Point Generation
            EditorGUILayout.LabelField("Spawn Point Generation", EditorStyles.boldLabel);
            var spawnDensityProp = serializedObject.FindProperty("<SpawnPointDensity>k__BackingField");
            var maxRetriesProp = serializedObject.FindProperty("<MaxSpawnPointRetries>k__BackingField");
            var preGenerateProp = serializedObject.FindProperty("<PreGenerateAllSpawnPoints>k__BackingField");
            
            EditorGUILayout.PropertyField(spawnDensityProp, new GUIContent("Spawn Point Density"));
            EditorGUILayout.PropertyField(maxRetriesProp, new GUIContent("Max Spawn Point Retries"));
            EditorGUILayout.PropertyField(preGenerateProp, new GUIContent("Pre Generate All Spawn Points"));
        }


        private void OnSceneGUI(SceneView sceneView)
        {
            if (settings == null) return;

            // Draw main boundary in red (calculated from cell grid)
            Handles.color = Color.red;
            DrawRect(
                settings.LeftBoundary,
                settings.BottomBoundary,
                settings.RightBoundary,
                settings.TopBoundary
            );

            // Draw cell grid if auto-chess grid is enabled and visualization is on
            if (settings.UseAutoChessGrid && showGridVisualization)
            {
                DrawCellGrid(settings);
            }
            // Draw legacy grid if enabled and visualization is on
            else if (settings.DebugDrawGrid && showGridVisualization)
            {
                Handles.color = Color.gray;
                DrawLegacyGrid(settings);
            }

            // No interactive handles since boundaries are now calculated from cell grid
        }

        private void DrawRect(float left, float bottom, float right, float top)
        {
            Vector3 bl = new Vector3(left, bottom, 0);
            Vector3 br = new Vector3(right, bottom, 0);
            Vector3 tr = new Vector3(right, top, 0);
            Vector3 tl = new Vector3(left, top, 0);

            Handles.DrawLine(bl, br);
            Handles.DrawLine(br, tr);
            Handles.DrawLine(tr, tl);
            Handles.DrawLine(tl, bl);
        }

        private void DrawCellGrid(D_MapBoundarySettings s)
        {
            // Calculate map center
            Vector2 mapCenter = new Vector2(
                (s.LeftBoundary + s.RightBoundary) * 0.5f,
                (s.TopBoundary + s.BottomBoundary) * 0.5f
            );

            float totalMapWidth = s.MapCellColumnsCount * s.CellColumnCount * s.CellSize;
            float totalMapHeight = s.MapCellRowsCount * s.CellRowCount * s.CellSize;
            Vector2 startPosition = mapCenter - new Vector2(totalMapWidth * 0.5f, totalMapHeight * 0.5f);

            // Draw main cell boundaries in GREEN
            Handles.color = Color.green;
            for (int row = 0; row <= s.MapCellRowsCount; row++)
            {
                float y = startPosition.y + row * s.CellRowCount * s.CellSize;
                Handles.DrawLine(
                    new Vector3(startPosition.x, y, 0), 
                    new Vector3(startPosition.x + totalMapWidth, y, 0)
                );
            }
            
            for (int col = 0; col <= s.MapCellColumnsCount; col++)
            {
                float x = startPosition.x + col * s.CellColumnCount * s.CellSize;
                Handles.DrawLine(
                    new Vector3(x, startPosition.y, 0), 
                    new Vector3(x, startPosition.y + totalMapHeight, 0)
                );
            }

            // Draw sub-cell boundaries in YELLOW
            Handles.color = Color.yellow;
            for (int row = 0; row <= s.MapCellRowsCount * s.CellRowCount; row++)
            {
                float y = startPosition.y + row * s.CellSize;
                Handles.DrawLine(
                    new Vector3(startPosition.x, y, 0), 
                    new Vector3(startPosition.x + totalMapWidth, y, 0)
                );
            }
            
            for (int col = 0; col <= s.MapCellColumnsCount * s.CellColumnCount; col++)
            {
                float x = startPosition.x + col * s.CellSize;
                Handles.DrawLine(
                    new Vector3(x, startPosition.y, 0), 
                    new Vector3(x, startPosition.y + totalMapHeight, 0)
                );
            }

            // Draw area frames if enabled
            DrawSeparateAreaFrames(s, startPosition, totalMapWidth, totalMapHeight);
        }

        private void DrawSeparateAreaFrames(D_MapBoundarySettings s, Vector2 startPosition, float totalMapWidth, float totalMapHeight)
        {
            float mapCellWidth = s.CellColumnCount * s.CellSize;
            float mapCellHeight = s.CellRowCount * s.CellSize;

            // Draw each map cell's frame based on its type and visibility settings
            for (int row = 0; row < s.MapCellRowsCount; row++)
            {
                for (int col = 0; col < s.MapCellColumnsCount; col++)
                {
                    var cellType = s.GetCellType(col, row);

                    // Check if this area type should be shown
                    bool shouldDraw = false;
                    Color frameColor = Color.white;

                    switch (cellType)
                    {
                        case MapCellType.SafeZone:
                            shouldDraw = s.ShowMainArea;
                            frameColor = Color.cyan;
                            break;
                        case MapCellType.UnspawnableNeighbor:
                            shouldDraw = s.ShowUnspawnableArea;
                            frameColor = new Color(0.6f, 0f, 0.8f); // Purple
                            break;
                        case MapCellType.SpawnableArea:
                            shouldDraw = s.ShowSpawnableArea;
                            frameColor = Color.red;
                            break;
                    }

                    if (!shouldDraw) continue;

                    // Calculate cell boundaries
                    float cellLeft = startPosition.x + col * mapCellWidth;
                    float cellRight = startPosition.x + (col + 1) * mapCellWidth;
                    float cellBottom = startPosition.y + row * mapCellHeight;
                    float cellTop = startPosition.y + (row + 1) * mapCellHeight;

                    // Draw the frame around this map cell
                    Handles.color = frameColor;
                    float thickness = 2f;

                    // Draw the rectangle frame
                    Vector3 bl = new Vector3(cellLeft, cellBottom, 0);
                    Vector3 br = new Vector3(cellRight, cellBottom, 0);
                    Vector3 tr = new Vector3(cellRight, cellTop, 0);
                    Vector3 tl = new Vector3(cellLeft, cellTop, 0);

                    Handles.DrawLine(bl, br, thickness);
                    Handles.DrawLine(br, tr, thickness);
                    Handles.DrawLine(tr, tl, thickness);
                    Handles.DrawLine(tl, bl, thickness);
                }
            }
        }

        private void DrawLegacyGrid(D_MapBoundarySettings s)
        {
            float step = s.GridCellSize;
            for (float x = s.LeftBoundary; x <= s.RightBoundary; x += step)
                Handles.DrawLine(new Vector3(x, s.BottomBoundary, 0), new Vector3(x, s.TopBoundary, 0));
            for (float y = s.BottomBoundary; y <= s.TopBoundary; y += step)
                Handles.DrawLine(new Vector3(s.LeftBoundary, y, 0), new Vector3(s.RightBoundary, y, 0));

            for (float x = s.SafeZoneLeftBoundary; x <= s.SafeZoneRightBoundary; x += step)
                Handles.DrawLine(new Vector3(x, s.SafeZoneBottomBoundary, 0), new Vector3(x, s.SafeZoneTopBoundary, 0));
            for (float y = s.SafeZoneBottomBoundary; y <= s.SafeZoneTopBoundary; y += step)
                Handles.DrawLine(new Vector3(s.SafeZoneLeftBoundary, y, 0), new Vector3(s.SafeZoneRightBoundary, y, 0));
        }
    }
}
