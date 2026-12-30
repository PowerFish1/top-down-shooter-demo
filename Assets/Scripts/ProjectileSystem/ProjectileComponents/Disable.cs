using Powerfish.Utilities;
using System;
using Powerfish.ObjectPoolSystem;
using Powerfish.ProjectileSystem.DataPackages;

namespace Powerfish.ProjectileSystem.ProjectileComponents
{
    public class Disable : ProjectileComponent
    {
        public event Action OnDisable;
        private float lifeTime;

        private bool isSubscribedToLifeTimeDisable;
        private bool isCountdownStarted;

        private Damage damage;
        private StickToLayer stickToLayer;
        private TimeNotifier timeNotifier;
        private ObjectPoolItem objectPoolItem;

        protected override void Awake()
        {
            base.Awake();

            damage = GetComponent<Damage>();
            stickToLayer = GetComponent<StickToLayer>();
            objectPoolItem = GetComponent<ObjectPoolItem>();

            timeNotifier = new TimeNotifier();
            isSubscribedToLifeTimeDisable = false;
            isCountdownStarted = false;

            damage.OnDamage += RestartTimer;
            stickToLayer.OnStuck += HandleStopTimer;
            stickToLayer.OnUnStuck += HandleDisable; // If the projectile is unstuck, disable it
        }

        protected override void Update()
        {
            base.Update();

            // Tick the timer
            timeNotifier.Tick();
        }

        protected override void Initialize()
        {
            base.Initialize();

            // Start the timer at start
            timeNotifier.Initialize(lifeTime);
            timeNotifier.OnNotify += HandleDisable;
            isSubscribedToLifeTimeDisable = true;
            isCountdownStarted = true;
        }

        // If the projectile hits an entity, reset the disable timer
        private void RestartTimer()
        {
            // If the projectile is already subscribed to the lifetime disable event, unsubscribe it to prevent multiple subscriptions
            if (isCountdownStarted)
            {
                timeNotifier.OnNotify -= HandleDisable;
                timeNotifier.Disable();
                isCountdownStarted = false;
                isSubscribedToLifeTimeDisable = false;
            }

            // Life Time countdown start
            timeNotifier.Initialize(lifeTime);
            timeNotifier.OnNotify += HandleDisable;
            isCountdownStarted = true;
            isSubscribedToLifeTimeDisable = true;
        }

        private void HandleStopTimer()
        {
            if (isCountdownStarted)
            {
                timeNotifier.OnNotify -= HandleDisable;
                timeNotifier.Disable();
                isCountdownStarted = false;
                isSubscribedToLifeTimeDisable = false;
            }
        }

        public void HandleDisable()
        {
            OnDisable?.Invoke();

            // Cleanup after disabling
            if (isSubscribedToLifeTimeDisable)
            {
                timeNotifier.OnNotify -= HandleDisable;
                isSubscribedToLifeTimeDisable = false;
            }
            
            timeNotifier.Disable();
            isCountdownStarted = false;

            objectPoolItem.ReturnItem(); // Return the projectile to the object pool
        }

        protected override void HandleReceiveDataPackage(ProjectileDataPackage dataPackage)
        {
            base.HandleReceiveDataPackage(dataPackage);

            if (dataPackage is not LifeTimeDataPackage package)
                return;

            lifeTime = package.LifeTime;
        }

        protected override void ResetProjectile()
        {
            base.ResetProjectile();

            // Reset timer state for object pool reuse
            if (isSubscribedToLifeTimeDisable)
            {
                timeNotifier.OnNotify -= HandleDisable;
                isSubscribedToLifeTimeDisable = false;
            }

            timeNotifier.Disable();
            isCountdownStarted = false;
            lifeTime = 0f;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            // Cleanup timer
            if (isSubscribedToLifeTimeDisable)
            {
                timeNotifier.OnNotify -= HandleDisable;
                isSubscribedToLifeTimeDisable = false;
            }
            isCountdownStarted = false;
        }
    }
}
