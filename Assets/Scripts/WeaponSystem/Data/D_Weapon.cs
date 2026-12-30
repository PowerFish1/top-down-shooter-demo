using System.Collections.Generic;
using UnityEngine;
using Powerfish.WeaponSystem.WeaponComponents;
using System.Linq;
using System;

namespace Powerfish.WeaponSystem.Data
{
    [CreateAssetMenu(fileName = "D_Weapon", menuName = "Data/Weapon Data")]
    public class D_Weapon : ScriptableObject
    {
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public string Description { get; private set; }
        [field: SerializeField] public int NumberOfAttacks { get; private set; }

        [field: SerializeField, HideInInspector] public WeaponType WeaponType { get; set; }
        [field: SerializeField, HideInInspector] public MeleeWeaponType MeleeWeaponType { get; set; }
        [field: SerializeField, HideInInspector] public RangedWeaponType RangedWeaponType { get; set; }
        [field: SerializeReference] public List<ComponentDependency> ComponentDependencyList { get; private set; }

        public T GetComponentDependency<T>()
        {
            return ComponentDependencyList.OfType<T>().FirstOrDefault();
        }

        public void AddComponentDependency(ComponentDependency data)
        {
            if (ComponentDependencyList.FirstOrDefault(t => t.GetType() == data.GetType()) != null)
                return;

            ComponentDependencyList.Add(data);
        }

        public List<Type> GetAllDependencies()
        {
            return ComponentDependencyList.Select(component => component.Dependency).ToList();
        }
    }

    public enum WeaponType
    {
        Melee,
        Ranged,
        Both
    }

    public enum MeleeWeaponType
    {
        Sword,
        Dagger,
        Axe
    }

    public enum RangedWeaponType
    {
        Pistol,
        Rifle,
        RPG,
        Bow
    }
}