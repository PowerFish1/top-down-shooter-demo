using Powerfish.ObjectPoolSystem;
using Powerfish.ProjectileSystem;
using UnityEngine;

namespace Powerfish.SpawnerSystem
{
    [RequireComponent(typeof(ObjectPoolItem))]
    public class Particle : MonoBehaviour
    {
        private DisableNotifier disableNotifier;
        private ObjectPoolItem objectPoolItem;

        private void Awake()
        {
            disableNotifier = GetComponent<DisableNotifier>();
            objectPoolItem = GetComponent<ObjectPoolItem>();

            if (disableNotifier != null)
            {
                disableNotifier.OnDisableEvent += OnDisableEventHandler;
            }
        }

        private void OnDisableEventHandler()
        {
            objectPoolItem.ReturnItem();
        }
    }
}
