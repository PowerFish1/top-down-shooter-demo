using Powerfish.CoreSystem.CoreComponents;
using UnityEngine;

namespace Powerfish.CoreSystem
{
    public class CoreComponentHandler<T> where T : CoreComponent
    {
        private Core core;
        private T component;

        public T Component => component ? component : core.GetCoreComponent(ref component);

        public CoreComponentHandler(Core core)
        {
            if (core == null)
            {
                Debug.LogWarning($"Core is Null for component {typeof(T)}");
            }

            this.core = core;
        }
    }
}
