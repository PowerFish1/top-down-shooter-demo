using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Powerfish.WeaponSystem.WeaponComponents;
using Powerfish.WeaponSystem.Data;

namespace Powerfish.WeaponSystem
{
    public class WeaponGenerator : MonoBehaviour
    {
        [SerializeField] private Weapon weapon; // Drag and drop on Weapon object
        [SerializeField] private bool autoGenerateOnStart = true;

        public event Action OnWeaponGenerating;

        private List<WeaponComponent> componentsAlreadyOnWeapon = new();
        private List<WeaponComponent> componentsAddedToWeapon = new();
        private List<Type> componentDependencies = new();


        private void Start()
        {
            if (weapon == null)
            {
                Debug.LogWarning("Weapon is not initialized on inspector!");
                return;
            }

            if (autoGenerateOnStart)
            {
                GenerateWeaponFromCurrent();
            }
        }

        /// <summary>
        /// Manually generate weapon based on current weapon data
        /// </summary>
        public void GenerateWeaponFromCurrent()
        {
            if (weapon != null && weapon.WeaponData != null)
            {
                GenerateWeapon(weapon.WeaponData);
            }
        }

        private void GenerateWeapon(D_Weapon weaponData)
        {
            OnWeaponGenerating?.Invoke();

            if (weaponData == null)
            {
                Debug.LogWarning("No WeaponData found on Weapon");
                return;
            }

            // Clear the lists
            componentsAlreadyOnWeapon.Clear();
            componentsAddedToWeapon.Clear();
            componentDependencies.Clear();

            componentsAlreadyOnWeapon = GetComponents<WeaponComponent>().ToList();
            componentDependencies = weaponData.GetAllDependencies();

            foreach (var dependency in componentDependencies)
            {
                // If the component has the same dependency with the current WeaponData, continue
                if (componentsAddedToWeapon.FirstOrDefault(component => component.GetType() == dependency))
                {
                    continue;
                }

                // Check the component is already on the WeaponData or not
                var weaponComponent = componentsAlreadyOnWeapon.FirstOrDefault(component => component.GetType() == dependency);

                if (weaponComponent == null)
                {
                    weaponComponent = gameObject.AddComponent(dependency) as WeaponComponent;
                }

                weaponComponent.Initialize();
                componentsAddedToWeapon.Add(weaponComponent);
            }

            // Check for different components to remove
            var componentsToRemove = componentsAlreadyOnWeapon.Except(componentsAddedToWeapon);

            foreach (var weaponComponent in componentsToRemove)
            {
                Destroy(weaponComponent);
            }
        }
    }
}