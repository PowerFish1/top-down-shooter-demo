using Powerfish.CoreSystem;
using Powerfish.ProjectileSystem.DataPackages;
using System;
using UnityEngine;

namespace Powerfish.ProjectileSystem
{
    // This class is the interface between projectile components and any entity that spawns a projectile.
    public class Projectile : MonoBehaviour
    {
        public event Action OnInitialize;
        public event Action OnReset;

        public event Action<ProjectileDataPackage> OnReceiveDataPackage;

        public Rigidbody2D Rigidbody2D { get; private set; }
        public Core Core { get; private set; }

        public Core Source { get; set; }
        private void Awake()
        {
            Rigidbody2D = GetComponent<Rigidbody2D>();
            Core = GetComponentInChildren<Core>();
        }

        private void Start()
        {
        }

        public void Initialize()
        {
            OnInitialize?.Invoke();
        }

        public void Reset()
        {
            // Reset rigidbody state first before components
            if (Rigidbody2D != null)
            {
                Rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
                Rigidbody2D.velocity = Vector2.zero;
                Rigidbody2D.angularVelocity = 0f;
            }

            // Don't reset transform rotation - it's set by spawn manager

            OnReset?.Invoke();
        }

        // This function is called before Initialize from the weapon. Any weapon component can use this to function to pass along information that the
        // projectile might need that is weapon specific, such as: damage amount, etc.
        public void SendDataPackage(ProjectileDataPackage dataPackage)
        {
            OnReceiveDataPackage?.Invoke(dataPackage);
        }
    }
}

