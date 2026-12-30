using UnityEngine;

namespace Powerfish.CombatSystem
{
    public class KnockbackData
    {
        public float Strength;
        public Vector2 Direction;

        public GameObject Source { get; private set; }

        public KnockbackData(float strength, Vector2 direction, GameObject source)
        {
            Strength = strength;
            Direction = direction;
            Source = source;
        }
    }
}
