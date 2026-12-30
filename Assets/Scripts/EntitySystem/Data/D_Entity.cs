using UnityEngine;

namespace Powerfish.EntitySystem.Data
{
    public abstract class D_Entity : ScriptableObject
    {
        [Header("Entity Data")]
        public LayerMask CharacterLayerMask;
        public EntityType EntityType;

        [Header("Sprite Orientation")]
        [SerializeField] private Vector2 defaultFacingDirection = Vector2.right;

        public Vector2 DefaultFacingDirection => defaultFacingDirection;

        public float GetRotationAngle(Vector2 targetDirection)
        {
            float defaultAngle = Mathf.Atan2(defaultFacingDirection.y, defaultFacingDirection.x) * Mathf.Rad2Deg;
            float targetAngle = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg;
            return targetAngle - defaultAngle;
        }
    }

    public enum EntityType
    {
        Character,
        Enemy,
        Player,
        Neutral,
        Destructible
    }
}