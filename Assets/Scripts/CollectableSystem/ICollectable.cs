using UnityEngine;

namespace Powerfish.CollectableSystem
{
    public interface ICollectable
    {
        void HandleCollected(GameObject gameObject);
    }
}
