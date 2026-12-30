using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
using Powerfish.WeaponSystem.WeaponComponents;

namespace Powerfish.WeaponSystem.Data
{
    [CustomEditor(typeof(D_Weapon))]
    public class E_D_Weapon : Editor
    {
        private static List<Type> dataCompTypes = new List<Type>();
        private D_Weapon d_weapon;

        private bool showForceUpdateButtons;
        private bool showAddComponentButtons;

        private void OnEnable()
        {
            d_weapon = target as D_Weapon;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            EditorGUI.BeginChangeCheck();

            d_weapon.WeaponType = (WeaponType)EditorGUILayout.EnumPopup("Weapon Category", d_weapon.WeaponType);

            switch (d_weapon.WeaponType)
            {
                case WeaponType.Melee:
                    d_weapon.MeleeWeaponType = (MeleeWeaponType)EditorGUILayout.EnumPopup("Melee Type", d_weapon.MeleeWeaponType);
                    break;
                case WeaponType.Ranged:
                    d_weapon.RangedWeaponType = (RangedWeaponType)EditorGUILayout.EnumPopup("Ranged Type", d_weapon.RangedWeaponType);
                    break;
            }

            if (GUILayout.Button("Set Number of Attacks"))
            {
                foreach (var item in d_weapon.ComponentDependencyList)
                {
                    item.InitializeComponentData(d_weapon.NumberOfAttacks);
                }
            }

            showAddComponentButtons = EditorGUILayout.Foldout(showAddComponentButtons, "Add Components");

            if (showAddComponentButtons)
            {
                DrawAddComponentButtons();
            }

            showForceUpdateButtons = EditorGUILayout.Foldout(showForceUpdateButtons, "Force Update Buttons");

            if (showForceUpdateButtons)
            {
                if (GUILayout.Button("Force Update Component Names"))
                {
                    foreach (var item in d_weapon.ComponentDependencyList)
                    {
                        item.SetComponentName();
                    }
                }
            }

            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(d_weapon);
            }
        }

        private void DrawAddComponentButtons()
        {
            foreach (var dataCompType in dataCompTypes)
            {
                if (GUILayout.Button("Add " + dataCompType.Name))
                {
                    AddComponentToWeaponData(dataCompType);
                }
            }
        }

        private void AddComponentToWeaponData(Type dataCompType)
        {
            var component = Activator.CreateInstance(dataCompType) as ComponentDependency;
            if (component != null)
            {
                component.InitializeComponentData(d_weapon.NumberOfAttacks);
                d_weapon.AddComponentDependency(component);
                EditorUtility.SetDirty(d_weapon);
            }
        }

        [DidReloadScripts]
        private static void OnRecompile()
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            var types = assemblies.SelectMany(assembly => assembly.GetTypes());

            // Filter all the subclass of ComponentData
            var filteredTypes = types.Where(
                type => type.IsSubclassOf(typeof(ComponentDependency)) && !type.ContainsGenericParameters && type.IsClass
            );

            dataCompTypes = filteredTypes.ToList();
        }
    }
}
