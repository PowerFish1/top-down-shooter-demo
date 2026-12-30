using Powerfish.Utilities;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.CombatSystem.Utilities
{
    public static class CombatKnockbackUtilities
    {
        public static bool TryKnockback(GameObject gameObject, KnockbackData data, out IKnockbackable knockbackable)
        {
            if (gameObject.TryGetComponentInChildren(out knockbackable))
            {
                knockbackable.Knockback(data);
                return true;
            }

            return false;
        }

        public static bool TryKnockback(Component component, KnockbackData data, out IKnockbackable knockbackable)
        {
            return TryKnockback(component.gameObject, data, out knockbackable);
        }

        public static bool TryKnockback(IEnumerable<GameObject> gameObjects, KnockbackData data, out List<IKnockbackable> knockbackables)
        {
            var hasKnockbacked = false;
            knockbackables = new List<IKnockbackable>();

            foreach (var gameObject in gameObjects)
            {
                if (TryKnockback(gameObject, data, out var knockbackable))
                {
                    knockbackables.Add(knockbackable);
                    hasKnockbacked = true;
                }
            }

            return hasKnockbacked;
        }

        public static bool TryKnockback(IEnumerable<Component> components, KnockbackData data, out List<IKnockbackable> knockbackables)
        {
            var hasKnockbacked = false;
            knockbackables = new List<IKnockbackable>();

            foreach (var component in components)
            {
                if (TryKnockback(component, data, out var knockbackable))
                {
                    knockbackables.Add(knockbackable);
                    hasKnockbacked = true;
                }
            }
            return hasKnockbacked;
        }
    }
}
