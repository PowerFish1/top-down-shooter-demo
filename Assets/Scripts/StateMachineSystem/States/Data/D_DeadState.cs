using UnityEngine;

namespace Powerfish.StateMachineSystem.States.Data
{
    [CreateAssetMenu(fileName = "D_DeadState", menuName = "Data/State Data/Dead State Data")]
    public class D_DeadState : ScriptableObject
    {
        [Header("Death State")]
        public int ScoreValue = 10;
    }
}
