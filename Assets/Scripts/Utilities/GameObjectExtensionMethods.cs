using UnityEngine;

namespace Powerfish.Utilities
{
    public static class GameObjectExtensionMethods
    {
        public static bool TryGetComponentInChildren<T>(this GameObject gameObject, out T component)
        {
            component = gameObject.GetComponentInChildren<T>();
            return component != null;
        }

        public static bool TryGetComponentInParent<T>(this Component _component, out T component)
        {
            return TryGetComponentInChildren(_component.gameObject, out component);
        }
    }
}