using UnityEngine;

namespace Powerfish.WeaponSystem.WeaponComponents
{
    public class HitboxDependency : ComponentDependency<HitboxData>
    {
        [field: SerializeField] public LayerMask DetectableLayers { get; private set; }

        protected override void SetDependency()
        {
            Dependency = typeof(Hitbox);
        }
    }
}
