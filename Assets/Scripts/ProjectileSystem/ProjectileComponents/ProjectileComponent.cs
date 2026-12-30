using Powerfish.CoreSystem;
using Powerfish.CoreSystem.CoreComponents;
using Powerfish.ProjectileSystem.DataPackages;
using System.Collections;
using UnityEngine;

namespace Powerfish.ProjectileSystem.ProjectileComponents
{
     // Base class for any projectile component to implement repeated functionality   
    public class ProjectileComponent : MonoBehaviour
    {
        protected Projectile projectile;
        protected Core core => projectile.Core;
        protected Rigidbody2D rb => projectile.Rigidbody2D;

        public bool Active { get; private set; }

        protected virtual void Awake()
        {
            projectile = GetComponent<Projectile>();
            
            projectile.OnInitialize += Initialize;
            projectile.OnReset += ResetProjectile;
            projectile.OnReceiveDataPackage += HandleReceiveDataPackage;
        }

        protected virtual void Update()
        {
        }

        protected virtual void FixedUpdate()
        {
        }

        protected virtual void OnDestroy()
        {
            projectile.OnInitialize -= Initialize;
            projectile.OnReset -= ResetProjectile;
            projectile.OnReceiveDataPackage -= HandleReceiveDataPackage;
        }

        // This function is called whenever the projectile is fired, indicating the start of it's journey.
        protected virtual void Initialize()
        {
            SetActive(true);
        }

        protected virtual void ResetProjectile()
        {
            // Reset base component state
            SetActive(false);
        }

        /*
         * Handles receiving specific data from the weapon. Implemented in any component that needs to use it. Automatically subscribed for all projectile
         * components by this base class ().
         */
        protected virtual void HandleReceiveDataPackage(ProjectileDataPackage dataPackage)
        {

        }

        public virtual void SetActive(bool value) => Active = value;

        public virtual void SetActiveNextFrame(bool value)
        {
            StartCoroutine(SetActiveNextFrameCoRoutine(value));
        }

        public IEnumerator SetActiveNextFrameCoRoutine(bool value)
        {
            yield return null;
            SetActive(value);
        }


    }
}
