#if UNITY_EDITOR
using Powerfish.CoreSystem.CoreComponents;
using Powerfish.CoreSystem.StatSystem;
using Powerfish.EntitySystem.Character.Data;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Powerfish.EntitySystem.Character.Editor
{
    [CustomEditor(typeof(D_Character))]
    public class E_D_Character : UnityEditor.Editor
    {
        private SerializedProperty characterStatsProperty;
        private bool showStats = true;

        // Cache expensive operations
        private static readonly StatType[] AllStatTypes = System.Enum.GetValues(typeof(StatType)).Cast<StatType>().ToArray();
        private static readonly Dictionary<StatType, float> DefaultInitialValues = CreateDefaultInitialValues();
        private static readonly Dictionary<StatType, float> DefaultMaxValues = CreateDefaultMaxValues();
        private static readonly Dictionary<StatType, bool> DefaultHasCaps = CreateDefaultHasCaps();

        // Cache for property lookups
        private readonly Dictionary<int, CachedStatProperties> cachedProperties = new Dictionary<int, CachedStatProperties>();

        // Performance tracking
        private List<StatType> missingStatsCache;
        private List<int> obsoleteStatsCache;
        private int lastStatsCount = -1;

        private struct CachedStatProperties
        {
            public SerializedProperty statType;
            public SerializedProperty initialValue;
            public SerializedProperty maxValue;
            public SerializedProperty hasCap;
            public SerializedProperty starLevelMultipliers;
        }

        protected virtual void OnEnable()
        {
            characterStatsProperty = serializedObject.FindProperty("characterStats");
            ClearCaches();
        }

        private void OnDisable()
        {
            ClearCaches();
        }

        private void ClearCaches()
        {
            cachedProperties.Clear();
            missingStatsCache = null;
            obsoleteStatsCache = null;
            lastStatsCount = -1;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            D_Character characterData = (D_Character)target;

            // Draw default inspector for all fields except characterStats
            DrawPropertiesExcluding(serializedObject, "characterStats");

            // Custom Stats section
            EditorGUILayout.Space(10);
            DrawStatsSection(characterData);

            serializedObject.ApplyModifiedProperties();
        }

        protected virtual void DrawStatsSection(D_Character characterData)
        {
            EditorGUILayout.BeginVertical("box");

            EditorGUILayout.BeginHorizontal();
            showStats = EditorGUILayout.Foldout(showStats, $"Character Stats ({characterStatsProperty.arraySize})", true, EditorStyles.foldoutHeader);

            if (GUILayout.Button("Update Stats", GUILayout.Width(100)))
            {
                UpdateAllStatsForCharacter(characterData);
            }

            if (GUILayout.Button("Reset to Defaults", GUILayout.Width(130)))
            {
                ResetAllStatsToDefaults(characterData);
            }

            EditorGUILayout.EndHorizontal();

            if (showStats)
            {
                EditorGUI.indentLevel++;

                EditorGUILayout.HelpBox("Configure initial values, max values, and caps for this character. These values are used to initialize stats at runtime. Click 'Update Stats' to sync with current StatType enum.", MessageType.Info);

                // Check if stats need initialization (cached)
                if (characterStatsProperty.arraySize == 0)
                {
                    EditorGUILayout.HelpBox("No stats configured. Click 'Update Stats' to create all stat types.", MessageType.Warning);
                }
                else
                {
                    // Only recalculate missing stats if the count changed
                    if (lastStatsCount != characterStatsProperty.arraySize)
                    {
                        UpdateMissingStatsCache();
                        lastStatsCount = characterStatsProperty.arraySize;
                    }

                    // Show specific warnings for different issues
                    bool hasIssues = false;

                    if (obsoleteStatsCache != null && obsoleteStatsCache.Count > 0)
                    {
                        EditorGUILayout.HelpBox($"Stats must be updated: Found {obsoleteStatsCache.Count} obsolete stat type(s) that no longer exist in StatType enum. Click 'Update Stats' to remove them.", MessageType.Error);
                        hasIssues = true;
                    }

                    if (missingStatsCache != null && missingStatsCache.Count > 0)
                    {
                        EditorGUILayout.HelpBox($"Missing {missingStatsCache.Count} stat type(s): {string.Join(", ", missingStatsCache)}. Click 'Update Stats' to add them.", MessageType.Warning);
                        hasIssues = true;
                    }

                    if (!hasIssues)
                    {
                        EditorGUILayout.HelpBox("All stat types are up to date.", MessageType.Info);
                    }
                }

                // Draw existing stats with cached properties
                for (int i = 0; i < characterStatsProperty.arraySize; i++)
                {
                    var statProperty = characterStatsProperty.GetArrayElementAtIndex(i);
                    DrawInitializationStat(statProperty, i);
                    EditorGUILayout.Space(2);
                }

                EditorGUI.indentLevel--;
            }

            EditorGUILayout.EndVertical();
        }

        private void UpdateMissingStatsCache()
        {
            var presentStatTypes = new HashSet<StatType>();
            var obsoleteStatTypes = new List<int>();

            for (int i = 0; i < characterStatsProperty.arraySize; i++)
            {
                var statProperty = characterStatsProperty.GetArrayElementAtIndex(i);
                var statTypeProperty = statProperty.FindPropertyRelative("statType");
                if (statTypeProperty != null)
                {
                    int enumIndex = statTypeProperty.enumValueIndex;
                    // Check if this enum index is valid in current StatType enum
                    if (enumIndex >= 0 && enumIndex < AllStatTypes.Length)
                    {
                        presentStatTypes.Add((StatType)enumIndex);
                    }
                    else
                    {
                        // This is an obsolete stat type that no longer exists
                        obsoleteStatTypes.Add(i);
                    }
                }
            }

            missingStatsCache = AllStatTypes.Except(presentStatTypes).ToList();
            obsoleteStatsCache = obsoleteStatTypes;
        }

        private void DrawInitializationStat(SerializedProperty statProperty, int index)
        {
            // Cache property lookups
            if (!cachedProperties.ContainsKey(index))
            {
                cachedProperties[index] = new CachedStatProperties
                {
                    statType = statProperty.FindPropertyRelative("statType"),
                    initialValue = statProperty.FindPropertyRelative("initialValue"),
                    maxValue = statProperty.FindPropertyRelative("maxValue"),
                    hasCap = statProperty.FindPropertyRelative("hasCap"),
                    starLevelMultipliers = statProperty.FindPropertyRelative("starLevelMultipliers")
                };
            }

            var cached = cachedProperties[index];

            // Validate cached properties are still valid
            if (cached.statType == null || cached.initialValue == null || cached.maxValue == null || cached.hasCap == null || cached.starLevelMultipliers == null)
            {
                EditorGUILayout.LabelField("Error: Missing stat properties");
                return;
            }

            EditorGUILayout.BeginVertical("box");

            // Row 1: Stat Type (full width)
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Stat Type", GUILayout.Width(80));
            EditorGUI.BeginDisabledGroup(true); // Stat type cannot be changed
            EditorGUILayout.PropertyField(cached.statType, GUIContent.none);
            EditorGUI.EndDisabledGroup();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(2f);

            // Row 2: Initial Value with Star Level Values (2-4 stars only)
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Initial", GUILayout.Width(80));
            EditorGUILayout.PropertyField(cached.initialValue, GUIContent.none, GUILayout.Width(60));

            // Show star level values next to initial value (only 2-4 stars)
            float baseValue = cached.initialValue.floatValue;

            // 2-4 star values (using multipliers)
            for (int i = 0; i < 3; i++)
            {
                if (cached.starLevelMultipliers.arraySize <= i)
                {
                    cached.starLevelMultipliers.arraySize = 3;
                }

                var multiplierProperty = cached.starLevelMultipliers.GetArrayElementAtIndex(i);
                float calculatedValue = baseValue * multiplierProperty.floatValue;
                EditorGUILayout.LabelField($"{calculatedValue:F1}", GUILayout.Width(80));

                if (i < 2) // Don't add | after the last value
                {
                    EditorGUILayout.LabelField("|", GUILayout.Width(10));
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(2f);

            // Row 2.5: StarLevel Multiply Header and Multipliers
            EditorGUILayout.LabelField("StarLevel Multiply");
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("", GUILayout.Width(140)); // Empty space for alignment to match 2-4 stars

            // Show 2-4 star multipliers (input fields only)
            for (int i = 0; i < 3; i++)
            {
                var multiplierProperty = cached.starLevelMultipliers.GetArrayElementAtIndex(i);
                EditorGUILayout.PropertyField(multiplierProperty, GUIContent.none, GUILayout.Width(80));

                if (i < 2) // Don't add spacing after the last value
                {
                    EditorGUILayout.LabelField("", GUILayout.Width(10));
                }
            }
            EditorGUILayout.EndHorizontal();

            // Row 2.6: Star labels (only 2-4 stars)
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("", GUILayout.Width(140)); // Empty space for alignment
            EditorGUILayout.LabelField("2★", GUILayout.Width(80));
            EditorGUILayout.LabelField("", GUILayout.Width(10));
            EditorGUILayout.LabelField("3★", GUILayout.Width(80));
            EditorGUILayout.LabelField("", GUILayout.Width(10));
            EditorGUILayout.LabelField("4★", GUILayout.Width(80));
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(2f);

            // Row 3: Has Cap
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Has Cap", GUILayout.Width(80));
            EditorGUILayout.PropertyField(cached.hasCap, GUIContent.none, GUILayout.Width(30));
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(2f);

            // Row 4: Max Value (only if has cap)
            if (cached.hasCap.boolValue)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Max Value", GUILayout.Width(80));
                EditorGUILayout.PropertyField(cached.maxValue, GUIContent.none);
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndVertical();
        }

        private void UpdateAllStatsForCharacter(D_Character characterData)
        {
            var validStatTypes = new HashSet<StatType>(AllStatTypes);
            var presentStatTypes = new HashSet<StatType>();
            var obsoleteIndices = new List<int>();

            // First pass: identify valid and obsolete stats
            for (int i = characterStatsProperty.arraySize - 1; i >= 0; i--)
            {
                var statProperty = characterStatsProperty.GetArrayElementAtIndex(i);
                var statTypeProperty = statProperty.FindPropertyRelative("statType");
                if (statTypeProperty != null)
                {
                    int enumIndex = statTypeProperty.enumValueIndex;
                    // Check if this enum index is valid in current StatType enum
                    if (enumIndex >= 0 && enumIndex < AllStatTypes.Length)
                    {
                        StatType statType = (StatType)enumIndex;
                        if (validStatTypes.Contains(statType))
                        {
                            presentStatTypes.Add(statType);
                        }
                        else
                        {
                            obsoleteIndices.Add(i);
                        }
                    }
                    else
                    {
                        // Invalid enum index, mark for removal
                        obsoleteIndices.Add(i);
                    }
                }
            }

            int removedCount = 0;
            int addedCount = 0;

            // Remove obsolete stats (iterate in reverse to maintain indices)
            foreach (int index in obsoleteIndices)
            {
                characterStatsProperty.DeleteArrayElementAtIndex(index);
                removedCount++;
            }

            // Add missing stat types
            var missingStatTypes = AllStatTypes.Except(presentStatTypes);
            foreach (StatType statType in missingStatTypes)
            {
                // Add new stat type
                characterStatsProperty.InsertArrayElementAtIndex(characterStatsProperty.arraySize);
                var newStatProperty = characterStatsProperty.GetArrayElementAtIndex(characterStatsProperty.arraySize - 1);

                // Set stat type
                var statTypeProperty = newStatProperty.FindPropertyRelative("statType");
                statTypeProperty.enumValueIndex = (int)statType;

                // Set default values using cached dictionaries
                var initialValueProperty = newStatProperty.FindPropertyRelative("initialValue");
                var maxValueProperty = newStatProperty.FindPropertyRelative("maxValue");
                var hasCapProperty = newStatProperty.FindPropertyRelative("hasCap");
                var currentValueProperty = newStatProperty.FindPropertyRelative("currentValue");
                var modifyValueProperty = newStatProperty.FindPropertyRelative("modifyValue");
                var starLevelMultipliersProperty = newStatProperty.FindPropertyRelative("starLevelMultipliers");

                if (initialValueProperty != null) initialValueProperty.floatValue = DefaultInitialValues[statType];
                if (maxValueProperty != null) maxValueProperty.floatValue = DefaultMaxValues[statType];
                if (hasCapProperty != null) hasCapProperty.boolValue = DefaultHasCaps[statType];

                // Reset runtime values (not used in D_Character)
                if (currentValueProperty != null) currentValueProperty.floatValue = 0f;
                if (modifyValueProperty != null) modifyValueProperty.floatValue = 0f;

                // Initialize star level multipliers array (for 2-4 stars only)
                if (starLevelMultipliersProperty != null)
                {
                    starLevelMultipliersProperty.arraySize = 3;
                    for (int i = 0; i < 3; i++)
                    {
                        var multiplierElement = starLevelMultipliersProperty.GetArrayElementAtIndex(i);
                        multiplierElement.floatValue = i == 1 ? 1.2f : (i == 1 ? 1.5f : 2.0f); // 2-star, 3-star, 4-star
                    }
                }

                addedCount++;
            }

            // Clear caches since we changed structure
            ClearCaches();

            serializedObject.ApplyModifiedProperties();
            EditorUtility.SetDirty(characterData);

            // Log results
            if (removedCount > 0 || addedCount > 0)
            {
                string message = $"Updated {characterData.name}: ";
                if (removedCount > 0) message += $"Removed {removedCount} obsolete stat(s). ";
                if (addedCount > 0) message += $"Added {addedCount} missing stat(s). ";
                message += $"Total stats: {characterStatsProperty.arraySize}";
                Debug.Log(message);
            }
            else
            {
                Debug.Log($"No updates needed for {characterData.name}. All stat types are current.");
            }
        }

        private void ResetAllStatsToDefaults(D_Character characterData)
        {
            if (characterStatsProperty.arraySize == 0)
            {
                Debug.LogWarning($"No stats found for {characterData.name}. Use 'Update Stats' first to create stats.");
                return;
            }

            // Reset all existing stats to their default values
            for (int i = 0; i < characterStatsProperty.arraySize; i++)
            {
                var statProperty = characterStatsProperty.GetArrayElementAtIndex(i);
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
            EditorUtility.SetDirty(characterData);

            Debug.Log($"Reset all stats to default values for {characterData.name}");
        }

        #region Default Initialization
        // Static initialization methods for cached dictionaries
        private static Dictionary<StatType, float> CreateDefaultInitialValues()
        {
            return new Dictionary<StatType, float>
            {
                { StatType.Damage, 10f },
                { StatType.Health, 100f },
                { StatType.Armor, 50f },
                { StatType.HPRegeneration, 0f },
                { StatType.CritChance, 15f },
                { StatType.Lifesteal, 0f },
                { StatType.AttackSpeed, 1f },
                { StatType.AttackRange, 5f },
                { StatType.Dodge, 5f },
                { StatType.Knockback, 5f },
                { StatType.Luck, 5f }, 
                //
                { StatType.CritDamage, 150f },
                { StatType.MovementSpeed, 5f },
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
                { StatType.Luck, 100f },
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
                { StatType.Luck, true },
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