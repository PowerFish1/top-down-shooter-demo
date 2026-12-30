using Powerfish.CoreSystem.CoreComponents;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Powerfish.ClassSystem.Effects.Data
{
    [CustomEditor(typeof(D_ClassEffect))]
    public class E_D_Class : Editor
    {
        private static List<Type> effectDataTypes = new List<Type>();
        private D_ClassEffect d_Class;
        private bool showAddEffectButtons;
        private bool showForceUpdateButtons;
        private int numberOfThresholds = 3;

        private void OnEnable()
        {
            d_Class = target as D_ClassEffect;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            EditorGUI.BeginChangeCheck();

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Threshold Management", EditorStyles.boldLabel);

            numberOfThresholds = EditorGUILayout.IntField("Number of Thresholds", numberOfThresholds);

            if (GUILayout.Button("Initialize Threshold Data"))
            {
                foreach (var effectData in d_Class.effectDependencyList)
                {
                    effectData.InitializeThresholdData(numberOfThresholds);
                }
            }

            EditorGUILayout.Space();
            showAddEffectButtons = EditorGUILayout.Foldout(showAddEffectButtons, "Add Effect Components");
            if (showAddEffectButtons)
            {
                DrawAddEffectButtons();
            }

            showForceUpdateButtons = EditorGUILayout.Foldout(showForceUpdateButtons, "Force Update Buttons");
            if (showForceUpdateButtons)
            {
                if (GUILayout.Button("Force Update Effect Names"))
                {
                    foreach (var effectData in d_Class.effectDependencyList)
                    {
                        effectData.SetEffectName();
                    }
                }
            }

            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(d_Class);
            }
        }

        private void DrawAddEffectButtons()
        {
            foreach (var effectDataType in effectDataTypes)
            {
                if (GUILayout.Button("Add " + effectDataType.Name))
                {
                    AddEffectToClassData(effectDataType);
                }
            }
        }

        private void AddEffectToClassData(Type effectDataType)
        {
            var effectData = Activator.CreateInstance(effectDataType) as EffectDependency;
            if (effectData != null)
            {
                effectData.InitializeThresholdData(numberOfThresholds);
                d_Class.AddData(effectData);
                EditorUtility.SetDirty(d_Class);
            }
        }

        [UnityEditor.Callbacks.DidReloadScripts]
        private static void OnRecompile()
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            var types = assemblies.SelectMany(assembly => assembly.GetTypes());
            var filteredTypes = types.Where(
                type => type.IsSubclassOf(typeof(EffectDependency)) &&
                        !type.ContainsGenericParameters &&
                        type.IsClass
            );
            effectDataTypes = filteredTypes.ToList();
        }
    }
}
