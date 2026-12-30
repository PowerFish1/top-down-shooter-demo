using System;
using UnityEngine;

namespace Powerfish.ProjectileSystem.DataPackages
{
    [Serializable]
    public class BlastDataPackage : ProjectileDataPackage
    {
        [field: SerializeField] public float ExplosionRadius;
        [field: SerializeField] public float ExplosionDamage;
        [field: SerializeField] public float KnockbackStrength;
    }
}
