using Powerfish.CoreSystem.CoreComponents;
using UnityEngine;

namespace Powerfish.CoreSystem.StatSystem.Data
{
    [CreateAssetMenu(fileName = "D_StatDescription", menuName = "Data/Stat Description Data")]
    public class D_StatDescription : ScriptableObject
    {
        public StatType StatType;
        [TextArea(3, 10)]
        public string Description;
    }
}
