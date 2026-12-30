using System;
using UnityEngine;

namespace Powerfish.ProjectileSystem.DataPackages
{
    [Serializable]
    public class KnockbackDataPackage : ProjectileDataPackage
    {
        [field: SerializeField] public float Strength;

        public void SetKnocbackData(float strength)
        {
            Strength = strength;
        }
    }
}