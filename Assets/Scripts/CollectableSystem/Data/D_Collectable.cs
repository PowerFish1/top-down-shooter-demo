using UnityEngine;

namespace Powerfish.CollectableSystem.Data
{
    [CreateAssetMenu(fileName = "D_Collectable", menuName = "Data/Collectable Data")]
    public class D_Collectable : ScriptableObject
    {
        [field: Header("Collectable Info")]
        [field: SerializeField] public Sprite CollectableIcon { get; private set; }
    }
}
