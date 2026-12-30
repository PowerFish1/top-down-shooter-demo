using Powerfish.CoreSystem.CoreComponents;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Powerfish.CoreSystem
{
    /// <summary>
    /// The GameObject representing the root of this entity. Core GameObject lays in a parent-child relationship with the entity GameObject.
    /// </summary>
    public class Core : MonoBehaviour
    {
        private GameObject root;
        public GameObject Root
        {
            get => root ?? (root = transform.parent.gameObject);
        }

        private readonly List<CoreComponent> CoreComponents = new List<CoreComponent>();

        private void Awake()
        {
            root = Root ? Root : transform.parent.gameObject;
        }

        private void Start()
        {
            foreach (CoreComponent component in CoreComponents)
            {
                component.Initialize();
            }
        }

        public void LogicUpdate()
        {
            foreach (CoreComponent component in CoreComponents)
            {
                component.LogicUpdate();
            }
        }

        public void AddComponent(CoreComponent component)
        {
            if (!CoreComponents.Contains(component))
            {
                CoreComponents.Add(component);
            }
        }

        public T GetCoreComponent<T>() where T : CoreComponent
        {
            var comp = CoreComponents.OfType<T>().FirstOrDefault();

            if (comp)
            {
                return comp;
            }

            comp = GetComponentInChildren<T>();

            if (comp)
            {
                return comp;
            }

            // Debug.LogWarning($"{typeof(T)} not found on {transform.parent.name}");
            return null;
        }

        public T GetCoreComponent<T>(ref T value) where T : CoreComponent
        {
            value = GetCoreComponent<T>();
            return value;
        }
    }
}