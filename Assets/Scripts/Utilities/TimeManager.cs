using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.Utilities
{
    public static class TimeManager
    {
        public static void FreezeTime()
        {
            Time.timeScale = 0f; // Pauses the game by setting time scale to 0
            Debug.Log("here");
        }

        public static void UnfreezeTime()
        {
            Time.timeScale = 1f; // Resumes the game by setting time scale back to 1
        }

        public static void SetTimeScale(float scale)
        {
            if (scale < 0f)
            {
                Debug.LogWarning("Time scale cannot be negative. Setting to 0 instead.");
                scale = 0f;
            }
            Time.timeScale = scale; // Sets the time scale to the specified value
        }
    }
}
