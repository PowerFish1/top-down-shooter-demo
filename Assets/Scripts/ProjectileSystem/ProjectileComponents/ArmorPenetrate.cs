using Powerfish.ProjectileSystem.DataPackages;
using UnityEngine;

namespace Powerfish.ProjectileSystem.ProjectileComponents
{
    public class ArmorPenetrate : ProjectileComponent
    {
        public float PenetratePercent { get; private set; }

        protected override void HandleReceiveDataPackage(ProjectileDataPackage dataPackage)
        {
            base.HandleReceiveDataPackage(dataPackage);

            if (dataPackage is not ArmorPenetrateDataPackage armorPenetrateDataPackage)
                return;

            if (armorPenetrateDataPackage.PenetrationPercentege < 0)
                Debug.LogError("Penetration percentage cannot be negative");

            PenetratePercent = armorPenetrateDataPackage.PenetrationPercentege;
        }
    }
}
