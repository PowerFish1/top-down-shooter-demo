using System;
using UnityEngine;

namespace Powerfish.ProjectileSystem.DataPackages
{
    [Serializable]
    public class LifeTimeDataPackage : ProjectileDataPackage
    {
        [field: SerializeField] public float LifeTime;
    }
}
