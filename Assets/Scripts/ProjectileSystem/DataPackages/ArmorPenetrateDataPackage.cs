using System;
using UnityEngine;

namespace Powerfish.ProjectileSystem.DataPackages
{
    [Serializable]
    public class ArmorPenetrateDataPackage : ProjectileDataPackage
    {
        [field: SerializeField] public float PenetrationPercentege;

        public void SetArmorPenetrateData(float penetrationPercentege)
        {
            PenetrationPercentege = penetrationPercentege;
        }
    }
}
