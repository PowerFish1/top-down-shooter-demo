using Powerfish.ItemSystem.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

namespace Powerfish.ItemSystem.Data
{
    [CustomEditor(typeof(D_Item))]
    public class E_D_Item : Editor
    {
        private static List<Type> dataCompTypes = new List<Type>();
        private D_Item d_item;

        private bool showSetDependencyButtons;

        private void OnEnable()
        {
            d_item = target as D_Item;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            EditorGUI.BeginChangeCheck();

            showSetDependencyButtons = EditorGUILayout.Foldout(showSetDependencyButtons, "Set Item Dependency");

            if (showSetDependencyButtons)
            {
                DrawSetDependencyButtons();
            }

            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(d_item);
            }
        }

        private void DrawSetDependencyButtons()
        {
            foreach (var dataCompType in dataCompTypes)
            {
                if (GUILayout.Button("Set " + dataCompType.Name))
                {
                    SetItemDependency(dataCompType);
                }
            }
        }

        private void SetItemDependency(Type dataCompType)
        {
            var dependency = Activator.CreateInstance(dataCompType) as ItemDependency;
            if (dependency != null)
            {
                dependency.InitializeItemData();
                d_item.SetItemDependency(dependency);
                EditorUtility.SetDirty(d_item);
            }
        }

        [DidReloadScripts]
        private static void OnRecompile()
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            var types = assemblies.SelectMany(assembly => assembly.GetTypes());


            // Filter all the subclass of ComponentData
            var filteredTypes = types.Where(
                type => type.IsSubclassOf(typeof(ItemDependency)) && !type.ContainsGenericParameters && type.IsClass
            );

            /*// Filter all the subclass of ItemDependency
            var filteredTypes = types.Where(type =>
            {
                if (type.IsAbstract || type.IsInterface || type.ContainsGenericParameters || !type.IsClass)
                    return false;

                // Check if it inherits from ItemDependency (either directly or through generic)
                var baseType = type.BaseType;
                while (baseType != null)
                {
                    if (baseType == typeof(ItemDependency))
                        return true;

                    if (baseType.IsGenericType && baseType.GetGenericTypeDefinition() == typeof(ItemDependency<>))
                        return true;

                    baseType = baseType.BaseType;
                }

                return false;
            });*/

            dataCompTypes = filteredTypes.ToList();
        }
    }
}
