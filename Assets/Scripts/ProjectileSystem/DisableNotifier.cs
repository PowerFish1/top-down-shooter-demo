using System;
using UnityEngine;

namespace Powerfish.ProjectileSystem
{
    /// <summary>
    /// This class fires off an event whenever the GameObject it is attached to is disabled or destroyed.
    /// </summary>
    public class DisableNotifier : MonoBehaviour
    {
        public event Action OnDisableEvent;

        private void OnDisable()
        {
            OnDisableEvent?.Invoke();
        }
    }
}
