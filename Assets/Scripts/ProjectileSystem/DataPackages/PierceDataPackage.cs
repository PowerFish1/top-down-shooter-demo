using System;
using UnityEngine;

namespace Powerfish.ProjectileSystem.DataPackages
{
    [Serializable]
    public class PierceDataPackage : ProjectileDataPackage
    {
        [field: SerializeField] public int Pierce;
    }
}
