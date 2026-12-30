using UnityEngine;

namespace Powerfish.StateMachineSystem.States.Data
{
    [CreateAssetMenu(fileName = "D_AttackState", menuName = "Data/State Data/Attack State Data")]
    public class D_AttackState : ScriptableObject
    {
        [Header("Attack State")]
        public float AttackRadius = 0.5f;
    }
}
