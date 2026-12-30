using UnityEngine;
using System;

namespace Powerfish.Utilities
{
    /// <summary>
    /// TimeNotifier fires off an event after some duration once the timer has started. The timer can also be configured
    /// to automatically restart the timer once the duration has passed or to only trigger once.
    /// </summary>
    public class TimeNotifier
    {

        // Event will be invoked once duration has passed. If timer is set to restart, it will be invoked every time the duration passes
        public event Action OnNotify;

        private float duration;
        private float targetTime;

        private bool enabled;

        public void Initialize(float duration, bool autoRestart = false)
        {
            enabled = true;
            this.duration = duration;

            SetTargetTime();

            if (autoRestart)
            {
                // If the timer is set to auto restart, we will reset the target time every time the duration has passed
                OnNotify += SetTargetTime;
            }
            else
            {
                // Otherwise, we will disable the timer after the duration has passed
                OnNotify += Disable;
            }
        }

        private void SetTargetTime()
        {
            targetTime = Time.time + duration;
        }

        public void Disable()
        {
            enabled = false;

            OnNotify -= Disable;
        }

        public void Tick()
        {
            if (!enabled)
                return;
            

            if (Time.time >= targetTime)
            {
                OnNotify?.Invoke();
            }
        }
        public float GetProgress()
        {
            if (!enabled)
                return 1;

            return Mathf.Clamp01((Time.time - (targetTime - duration)) / duration);
        }
        
    }
}
