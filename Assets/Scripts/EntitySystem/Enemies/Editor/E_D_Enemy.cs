#if UNITY_EDITOR
using Powerfish.CoreSystem.CoreComponents;
using Powerfish.EntitySystem.Enemy.Data;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Powerfish.EntitySystem.Enemy.Editor
{
    [CustomEditor(typeof(D_Enemy))]
    public class E_D_Enemy : UnityEditor.Editor
    {
        private SerializedProperty enemyStatsProperty;
        private bool showStats = true;

        // Cache expensive operations
        private static readonly StatType[] AllStatTypes = System.Enum.GetValues(typeof(StatType)).Cast<StatType>().ToArray();
        private static readonly Dictionary<StatType, float> DefaultInitialValues = CreateDefaultInitialValues();
        private static readonly Dictionary<StatType, float> DefaultMaxValues = CreateDefaultMaxValues();
        private static readonly Dictionary<StatType, bool> DefaultHasCaps = CreateDefaultHasCaps();

        // Cache for property lookups
        private readonly Dictionary<int, CachedStatProperties> cachedProperties = new Dictionary<int, CachedStatProperties>();

        private struct CachedStatProperties
        {
            public SerializedProperty statType;
            public SerializedProperty initialValue;
            public SerializedProperty maxValue;
            public SerializedProperty hasCap;
        }

        protected virtual void OnEnable()
        {
            enemyStatsProperty = serializedObject.FindProperty("enemyStats");
            cachedProperties.Clear();
        }

        private void OnDisable()
        {
            cachedProperties.Clear();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            D_Enemy enemyData = (D_Enemy)target;

            // Draw default inspector for all fields except enemyStats
            DrawPropertiesExcluding(serializedObject, "enemyStats");

            // Custom Stats section
            EditorGUILayout.Space(10);
            DrawStatsSection(enemyData);

            serializedObject.ApplyModifiedProperties();
        }

        protected virtual void DrawStatsSection(D_Enemy enemyData)
        {
            EditorGUILayout.BeginVertical("box");

            EditorGUILayout.BeginHorizontal();
            showStats = EditorGUILayout.Foldout(showStats, $"Enemy Stats ({enemyStatsProperty.arraySize})", true, EditorStyles.foldoutHeader);

            if (GUILayout.Button("Reset to Defaults", GUILayout.Width(130)))
            {
                ResetAllStatsToDefaults(enemyData);
            }

            EditorGUILayout.EndHorizontal();

            if (showStats)
            {
                EditorGUI.indentLevel++;

                EditorGUILayout.HelpBox("Configure stats for this enemy. Add only the stats this enemy needs.", MessageType.Info);

                // Draw existing stats with cached properties
                for (int i = 0; i < enemyStatsProperty.arraySize; i++)
                {
                    var statProperty = enemyStatsProperty.GetArrayElementAtIndex(i);
                    DrawInitializationStat(statProperty, i, enemyData);
                    EditorGUILayout.Space(2);
                }

                EditorGUILayout.Space(10);

                // Draw "Add Stat Type" section
                DrawAddStatTypeSection(enemyData);

                EditorGUI.indentLevel--;
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawAddStatTypeSection(D_Enemy enemyData)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("Add Stat Type", EditorStyles.boldLabel);

            // Get currently present stat types
            var presentStatTypes = new HashSet<StatType>();
            for (int i = 0; i < enemyStatsProperty.arraySize; i++)
            {
                var statProperty = enemyStatsProperty.GetArrayElementAtIndex(i);
                var statTypeProperty = statProperty.FindPropertyRelative("statType");
                if (statTypeProperty != null && statTypeProperty.enumValueIndex >= 0 && statTypeProperty.enumValueIndex < AllStatTypes.Length)
                {
                    presentStatTypes.Add((StatType)statTypeProperty.enumValueIndex);
                }
            }

            // Get missing stat types
            var missingStatTypes = AllStatTypes.Except(presentStatTypes).ToList();

            if (missingStatTypes.Count == 0)
            {
                EditorGUILayout.HelpBox("All stat types are already added.", MessageType.Info);
            }
            else
            {
                EditorGUILayout.HelpBox($"Available stat types to add: {missingStatTypes.Count}", MessageType.None);

                // Create buttons in a grid layout (3 columns)
                int columnsPerRow = 3;
                int currentColumn = 0;

                EditorGUILayout.BeginHorizontal();

                foreach (StatType statType in missingStatTypes)
                {
                    if (currentColumn >= columnsPerRow)
                    {
                        EditorGUILayout.EndHorizontal();
                        EditorGUILayout.BeginHorizontal();
                        currentColumn = 0;
                    }

                    if (GUILayout.Button($"+ {statType}", GUILayout.Height(25)))
                    {
                        AddStatType(enemyData, statType);
                    }

                    currentColumn++;
                }

                // Fill remaining columns with flexible space
                while (currentColumn < columnsPerRow)
                {
                    GUILayout.FlexibleSpace();
                    currentColumn++;
                }

                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndVertical();
        }

        private void AddStatType(D_Enemy enemyData, StatType statType)
        {
            // Add new stat type
            enemyStatsProperty.InsertArrayElementAtIndex(enemyStatsProperty.arraySize);
            var newStatProperty = enemyStatsProperty.GetArrayElementAtIndex(enemyStatsProperty.arraySize - 1);

            // Set stat type
            var statTypeProperty = newStatProperty.FindPropertyRelative("statType");
            statTypeProperty.enumValueIndex = (int)statType;

            // Set default values using cached dictionaries
            var initialValueProperty = newStatProperty.FindPropertyRelative("initialValue");
            var maxValueProperty = newStatProperty.FindPropertyRelative("maxValue");
            var hasCapProperty = newStatProperty.FindPropertyRelative("hasCap");
            var currentValueProperty = newStatProperty.FindPropertyRelative("currentValue");
            var modifyValueProperty = newStatProperty.FindPropertyRelative("modifyValue");

            if (initialValueProperty != null) initialValueProperty.floatValue = DefaultInitialValues[statType];
            if (maxValueProperty != null) maxValueProperty.floatValue = DefaultMaxValues[statType];
            if (hasCapProperty != null) hasCapProperty.boolValue = DefaultHasCaps[statType];

            // Reset runtime values (not used in D_Enemy)
            if (currentValueProperty != null) currentValueProperty.floatValue = 0f;
            if (modifyValueProperty != null) modifyValueProperty.floatValue = 0f;

            // Clear cache since we changed structure
            cachedProperties.Clear();

            serializedObject.ApplyModifiedProperties();
            EditorUtility.SetDirty(enemyData);

            Debug.Log($"Added {statType} to {enemyData.name}");
        }

        private void RemoveStatType(D_Enemy enemyData, int index)
        {
            if (index >= 0 && index < enemyStatsProperty.arraySize)
            {
                var statProperty = enemyStatsProperty.GetArrayElementAtIndex(index);
                var statTypeProperty = statProperty.FindPropertyRelative("statType");
                StatType statType = (StatType)statTypeProperty.enumValueIndex;

                enemyStatsProperty.DeleteArrayElementAtIndex(index);

                // Clear cache since we changed structure
                cachedProperties.Clear();

                serializedObject.ApplyModifiedProperties();
                EditorUtility.SetDirty(enemyData);

                Debug.Log($"Removed {statType} from {enemyData.name}");
            }
        }

        private void DrawInitializationStat(SerializedProperty statProperty, int index, D_Enemy enemyData)
        {
            // Cache property lookups
            if (!cachedProperties.ContainsKey(index))
            {
                cachedProperties[index] = new CachedStatProperties
                {
                    statType = statProperty.FindPropertyRelative("statType"),
                    initialValue = statProperty.FindPropertyRelative("initialValue"),
                    maxValue = statProperty.FindPropertyRelative("maxValue"),
                    hasCap = statProperty.FindPropertyRelative("hasCap")
                };
            }

            var cached = cachedProperties[index];

            // Validate cached properties are still valid
            if (cached.statType == null || cached.initialValue == null || cached.maxValue == null || cached.hasCap == null)
            {
                EditorGUILayout.LabelField("Error: Missing stat properties");
                return;
            }

            EditorGUILayout.BeginVertical("box");

            // Row 1: Stat Type (full width) + Remove Button
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Stat Type", GUILayout.Width(80));
            EditorGUI.BeginDisabledGroup(true); // Stat type cannot be changed
            EditorGUILayout.PropertyField(cached.statType, GUIContent.none);
            EditorGUI.EndDisabledGroup();

            // Remove button
            GUI.backgroundColor = Color.red;
            if (GUILayout.Button("X", GUILayout.Width(25)))
            {
                RemoveStatType(enemyData, index);
                GUI.backgroundColor = Color.white;
                return; // Exit early since we're removing this element
            }
            GUI.backgroundColor = Color.white;

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(2f);

            // Row 2: Initial Value (left) + Has Cap (right)
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Initial", GUILayout.Width(80));
            EditorGUILayout.PropertyField(cached.initialValue, GUIContent.none, GUILayout.Width(120));

            GUILayout.Space(15);

            EditorGUILayout.LabelField("Has Cap", GUILayout.Width(65));
            EditorGUILayout.PropertyField(cached.hasCap, GUIContent.none, GUILayout.Width(30));
            GUILayout.FlexibleSpace(); // Takes up remaining space
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(2f);

            // Row 3: Max Value (only if has cap)
            if (cached.hasCap.boolValue)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Max Value", GUILayout.Width(80));
                EditorGUILayout.PropertyField(cached.maxValue, GUIContent.none);
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndVertical();
        }


        private void ResetAllStatsToDefaults(D_Enemy enemyData)
        {
            if (enemyStatsProperty.arraySize == 0)
            {
                Debug.LogWarning($"No stats found for {enemyData.name}. Use 'Update Stats' first to create stats.");
                return;
            }

            // Reset all existing stats to their default values
            for (int i = 0; i < enemyStatsProperty.arraySize; i++)
            {
                var statProperty = enemyStatsProperty.GetArrayElementAtIndex(i);
                var statTypeProperty = statProperty.FindPropertyRelative("statType");

                if (statTypeProperty != null && statTypeProperty.enumValueIndex >= 0 && statTypeProperty.enumValueIndex < AllStatTypes.Length)
                {
                    StatType statType = (StatType)statTypeProperty.enumValueIndex;

                    // Get property references
                    var initialValueProperty = statProperty.FindPropertyRelative("initialValue");
                    var maxValueProperty = statProperty.FindPropertyRelative("maxValue");
                    var hasCapProperty = statProperty.FindPropertyRelative("hasCap");
                    var currentValueProperty = statProperty.FindPropertyRelative("currentValue");
                    var modifyValueProperty = statProperty.FindPropertyRelative("modifyValue");

                    // Reset to default values
                    if (initialValueProperty != null) initialValueProperty.floatValue = DefaultInitialValues[statType];
                    if (maxValueProperty != null) maxValueProperty.floatValue = DefaultMaxValues[statType];
                    if (hasCapProperty != null) hasCapProperty.boolValue = DefaultHasCaps[statType];

                    // Reset runtime values
                    if (currentValueProperty != null) currentValueProperty.floatValue = 0f;
                    if (modifyValueProperty != null) modifyValueProperty.floatValue = 0f;
                }
            }

            serializedObject.ApplyModifiedProperties();
            EditorUtility.SetDirty(enemyData);

            Debug.Log($"Reset all stats to default values for {enemyData.name}");
        }

        #region Default Initialization
        // Static initialization methods for cached dictionaries
        private static Dictionary<StatType, float> CreateDefaultInitialValues()
        {
            return new Dictionary<StatType, float>
            {
                { StatType.Damage, 15f }, // Enemies typically have higher damage
                { StatType.Health, 80f },  // But lower health than characters
                { StatType.Armor, 30f },
                { StatType.HPRegeneration, 0f },
                { StatType.CritChance, 5f },
                { StatType.Lifesteal, 0f },
                { StatType.AttackSpeed, 0.8f },
                { StatType.AttackRange, 3f },
                { StatType.Dodge, 10f },
                { StatType.Knockback, 0f },
                //
                { StatType.CritDamage, 125f },
                { StatType.MovementSpeed, 3f },
                { StatType.ArmorPenetration, 0f },
            };
        }

        private static Dictionary<StatType, float> CreateDefaultMaxValues()
        {
            return new Dictionary<StatType, float>
            {
                { StatType.Damage, 1000f },
                { StatType.Health, 1000f },
                { StatType.Armor, 100f },
                { StatType.HPRegeneration, 50f },
                { StatType.CritChance, 100f },
                { StatType.Lifesteal, 100f },
                { StatType.AttackSpeed, 5f },
                { StatType.AttackRange, 40f },
                { StatType.Dodge, 60f },
                { StatType.Knockback, 100f },
                //
                { StatType.CritDamage, 500f },
                { StatType.MovementSpeed, 20f },
                { StatType.ArmorPenetration, 1f },
            };
        }

        private static Dictionary<StatType, bool> CreateDefaultHasCaps()
        {
            return new Dictionary<StatType, bool>
            {
                { StatType.Damage, false },
                { StatType.Health, false },
                { StatType.Armor, false },
                { StatType.HPRegeneration, false },
                { StatType.CritChance, true },
                { StatType.Lifesteal, true },
                { StatType.AttackSpeed, true },
                { StatType.AttackRange, true },
                { StatType.Dodge, true },
                { StatType.Knockback, false },
                //
                { StatType.CritDamage, false },
                { StatType.MovementSpeed, false },
                { StatType.ArmorPenetration, true }
            };
        }
        #endregion
    }
}
#endif