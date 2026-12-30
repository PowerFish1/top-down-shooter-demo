using System;
using UnityEngine;

namespace Powerfish.WeaponSystem.WeaponComponents
{
    [Serializable]
    public class DamageData : ComponentData
    {
        public float DamageAmount { get; private set; }
        public float ArmorPenetrationPercentage { get; private set; }

        public void SetDamageData(float damageAmount, float armorPenetrationPercentage)
        {
            DamageAmount = damageAmount;
            ArmorPenetrationPercentage = armorPenetrationPercentage;
        }
    }
}
