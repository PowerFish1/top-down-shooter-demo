#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using Powerfish.CoreSystem.StatSystem;
using Powerfish.CoreSystem.CoreComponents;
using System.Collections.Generic;

namespace Powerfish.EntitySystem.Character.Editor
{
    [CustomEditor(typeof(Stats))]
    public class E_Stats : UnityEditor.Editor
    {
        private bool showStats = true;

        public override void OnInspectorGUI()
        {
            Stats statsComponent = (Stats)target;

            // Only show custom stats UI during play mode when stats are initialized
            if (Application.isPlaying && statsComponent.GetAllStats().Count > 0)
            {
                DrawPlayModeStats(statsComponent);
            }
            else if (!Application.isPlaying)
            {
                DrawEditModePreview(statsComponent);
            }
            else
            {
                EditorGUILayout.HelpBox("Stats not yet initialized", MessageType.Info);
            }

            // Draw default inspector for other fields (but exclude the stats list)
            EditorGUILayout.Space(10);
            DrawPropertiesExcluding(serializedObject, "stats");
        }

        private void DrawPlayModeStats(Stats statsComponent)
        {
            EditorGUILayout.BeginVertical("box");

            showStats = EditorGUILayout.Foldout(showStats, "Runtime Stats (Read-Only)", true, EditorStyles.foldoutHeader);

            if (showStats)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.HelpBox("All values are read-only during runtime. These show the current state of initialized stats.", MessageType.Info);

                var allStats = statsComponent.GetAllStats();

                // Draw each stat with full details like D_EntityEditor style
                foreach (var stat in allStats)
                {
                    if (stat != null)
                    {
                        DrawCompleteStatBox(stat);
                        EditorGUILayout.Space(2);
                    }
                }

                EditorGUI.indentLevel--;
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawCompleteStatBox(Stat stat)
        {
            EditorGUILayout.BeginVertical("box");

            // Row 1: Stat Type (full width, read-only)
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Stat Type", GUILayout.Width(80));
            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.EnumPopup(stat.StatType);
            EditorGUI.EndDisabledGroup();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(2);

            // Row 2: Initial Value (left) + Has Cap (right)
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Initial", GUILayout.Width(80));
            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.FloatField(stat.InitialValue, GUILayout.ExpandWidth(true));
            EditorGUI.EndDisabledGroup();

            GUILayout.Space(10);

            EditorGUILayout.LabelField("Has Cap", GUILayout.Width(60));
            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.Toggle(stat.HasCap, GUILayout.Width(20));
            EditorGUI.EndDisabledGroup();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(2);

            // Row 3: Max Value (only if has cap)
            if (stat.HasCap)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Max Value", GUILayout.Width(80));
                EditorGUI.BeginDisabledGroup(true);
                EditorGUILayout.FloatField(stat.MaxValue);
                EditorGUI.EndDisabledGroup();
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Space(2);
            }

            // Row 4: Modified Value (full width, read-only)
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Modified", GUILayout.Width(80));
            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.FloatField(stat.ModifyValue);
            EditorGUI.EndDisabledGroup();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(2);

            // Row 5: Current Value (full width, read-only) - Most important for runtime
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Current", GUILayout.Width(80));
            EditorGUI.BeginDisabledGroup(true);

            // Highlight current value with different color if it's different from initial
            var originalColor = GUI.contentColor;
            if (!Mathf.Approximately(stat.CurrentValue, stat.InitialValue + stat.ModifyValue))
            {
                GUI.contentColor = Color.yellow; // Highlight if modified during runtime
            }

            EditorGUILayout.FloatField(stat.CurrentValue);
            GUI.contentColor = originalColor;
            EditorGUI.EndDisabledGroup();

            // Show percentage if capped
            if (stat.HasCap && stat.MaxValue > 0)
            {
                float percentage = (stat.CurrentValue / stat.MaxValue) * 100f;
                EditorGUILayout.LabelField($"({percentage:F1}%)", GUILayout.Width(60));
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();
        }

        private void DrawEditModePreview(Stats statsComponent)
        {
            EditorGUILayout.BeginVertical("box");

            EditorGUILayout.LabelField("Stats Preview (Edit Mode)", EditorStyles.foldoutHeader);
            EditorGUILayout.HelpBox("Stats will be initialized from Entity Data when the game starts. Detailed stats view will appear during play mode.", MessageType.Info);

            // Try to get entity data to show what will be initialized
            var entity = statsComponent.Core?.transform.parent?.GetComponent<Powerfish.EntitySystem.Entity>();
            if (entity?.EntityData != null)
            {
                EditorGUILayout.Space(5);
                EditorGUILayout.LabelField($"Will initialize from: {entity.EntityData.name}", EditorStyles.centeredGreyMiniLabel);

                List<Stat> entityStats = null;

                // Check if it's a character or enemy to get stats
                if (entity.EntityData is Powerfish.EntitySystem.Character.Data.D_Character characterData)
                {
                    entityStats = characterData.GetAllStats();
                }
                else if (entity.EntityData is Powerfish.EntitySystem.Enemy.Data.D_Enemy enemyData)
                {
                    entityStats = enemyData.GetAllStats();
                }

                if (entityStats != null && entityStats.Count > 0)
                {
                    EditorGUILayout.Space(5);
                    EditorGUILayout.LabelField("Configured Stats:", EditorStyles.miniBoldLabel);

                    EditorGUI.indentLevel++;
                    foreach (var stat in entityStats)
                    {
                        if (stat != null)
                        {
                            EditorGUILayout.BeginHorizontal();
                            EditorGUILayout.LabelField(stat.StatType.ToString(), GUILayout.Width(120));
                            EditorGUILayout.LabelField($"Initial: {stat.InitialValue:F1}", GUILayout.Width(80));
                            if (stat.HasCap)
                            {
                                EditorGUILayout.LabelField($"Max: {stat.MaxValue:F1}", GUILayout.Width(80));
                            }
                            EditorGUILayout.EndHorizontal();
                        }
                    }
                    EditorGUI.indentLevel--;
                }
                else
                {
                    if (entityStats != null)
                    {
                        EditorGUILayout.LabelField("No stats configured in Entity Data", EditorStyles.centeredGreyMiniLabel);
                    }
                    else
                    {
                        EditorGUILayout.LabelField("Entity Data doesn't support stats (not a Character or Enemy)", EditorStyles.centeredGreyMiniLabel);
                    }
                }
            }
            else
            {
                EditorGUILayout.LabelField("No Entity Data found", EditorStyles.centeredGreyMiniLabel);
            }

            EditorGUILayout.EndVertical();
        }
    }
}
#endif