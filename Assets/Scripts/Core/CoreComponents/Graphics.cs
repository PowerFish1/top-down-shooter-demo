using UnityEngine;

namespace Powerfish.CoreSystem.CoreComponents
{
    /// <summary>
    /// This class is used to manage the putting the graphics of the GameObject's SpriteRenderer from ScriptableObjects.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class Graphics : CoreComponent
    {
        [HideInInspector] public ScriptableObject ScriptableObject;

        private SpriteRenderer spriteRenderer;

        protected override void Awake()
        {
            base.Awake();

            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            if (ScriptableObject is ISpriteProvider spriteProvider)
            {
                Sprite sprite = spriteProvider.GetSprite();
                if (sprite != null)
                {
                    spriteRenderer.sprite = sprite;
                }
                else
                {
                    Debug.LogWarning("Sprite is null in the provided ScriptableObject.", ScriptableObject);
                }
            }
            else
            {
                Debug.LogError("The assigned ScriptableObject does not implement ISpriteProvider.", this);
            }
        }
    }

    public interface ISpriteProvider
    {
        Sprite GetSprite();
    }
}
