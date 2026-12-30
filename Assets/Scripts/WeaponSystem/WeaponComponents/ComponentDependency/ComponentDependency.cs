using System;
using UnityEngine;

namespace Powerfish.WeaponSystem.WeaponComponents
{
    [Serializable]
    public abstract class ComponentDependency
    {
        [SerializeField, HideInInspector] private string name;

        public Type Dependency { get; protected set; }

        public ComponentDependency()
        {
            SetComponentName();
            SetDependency();
        }

        public void SetComponentName() => name = GetType().Name;

        protected abstract void SetDependency();
        public virtual void SetComponentDataNames() { }
        public virtual void InitializeComponentData(int numberOfAttacks) { }
    }

    [Serializable]
    public abstract class ComponentDependency<T> : ComponentDependency where T : ComponentData
    {
        // True if component data is the same for every attack, avoiding the issue of having set up repeat data
        [SerializeField] private bool repeatData;

        [SerializeField] private T[] componentData;

        // Use this to get the data of a specific attack. Accounts for components that repeats data for all attacks
        public T GetComponentData(int index) => componentData[repeatData ? 0 : index];
        public T[] GetAllComponentData() => componentData;
        protected override void SetDependency()
        {
            Dependency = typeof(T);
        }
        public override void SetComponentDataNames()
        {
            base.SetComponentDataNames();

            for (var i = 0; i < componentData.Length; i++)
            {
                componentData[i].SetAttackName(i + 1);
            }
        }

        public override void InitializeComponentData(int numberOfDatas)
        {
            base.InitializeComponentData(numberOfDatas);

            var newLen = repeatData ? 1 : numberOfDatas;

            var oldLen = componentData != null ? componentData.Length : 0;

            if (oldLen == newLen)
                return;

            Array.Resize(ref componentData, newLen);

            if (oldLen < newLen)
            {
                for (var i = oldLen; i < componentData.Length; i++)
                {
                    var newObj = Activator.CreateInstance(typeof(T)) as T;
                    componentData[i] = newObj;
                }
            }

            SetComponentDataNames();
        }
    }
}