using UnityEngine;

namespace Powerfish.StateMachineSystem.States.Data
{
    [CreateAssetMenu(fileName = "D_IdleState", menuName = "Data/State Data/Idle State Data")]
    public class D_IdleState : ScriptableObject
    {
        [Header("Idle State")]
        public float MinIdleTime = 1f;
        public float MaxIdleTime = 2f;
    }
}
