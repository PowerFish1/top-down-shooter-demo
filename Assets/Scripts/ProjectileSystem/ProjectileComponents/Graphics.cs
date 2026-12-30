using Powerfish.ProjectileSystem.DataPackages;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.ProjectileSystem.ProjectileComponents
{
    /*
     * The Graphics projectile component is responsible for changing out the sprite on the sprite renderer on the Graphics
     * child GameObject based on what is passed to it from the weapon
    */
    public class Graphics : ProjectileComponent
    {
        private Sprite sprite;

        private SpriteRenderer spriteRenderer;
        private TrailRenderer trailRenderer;

        protected override void Awake()
        {
            base.Awake();

            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            trailRenderer = GetComponent<TrailRenderer>();
        }

        protected override void Initialize()
        {
            base.Initialize();

            spriteRenderer.sprite = sprite;
        }

        protected override void ResetProjectile()
        {
            base.ResetProjectile();

            trailRenderer.Clear();
        }

        protected override void HandleReceiveDataPackage(ProjectileDataPackage dataPackage)
        {
            base.HandleReceiveDataPackage(dataPackage);

            if (dataPackage is not SpriteDataPackage spriteDataPackage)
                return;
            
            sprite = spriteDataPackage.Sprite;
        }
    }
}
