using System;
using UnityEngine;

namespace Powerfish.ProjectileSystem.DataPackages
{
    [Serializable]
    public class MovementDataPackage : ProjectileDataPackage
    {
        [field: SerializeField] public float MovementSpeed;
        public Vector2 MovementDirection { get; set; }
    }
}
