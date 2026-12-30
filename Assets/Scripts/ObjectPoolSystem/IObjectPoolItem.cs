using UnityEngine;

namespace Powerfish.ObjectPoolSystem
{
    public interface IObjectPoolItem
    {
        void SetObjectPool<T>(ObjectPool pool, T comp) where T : Component;
        void ReturnItem(float delay = 0f);
        void Release();
    }
}
