using UnityEngine;

namespace Powerfish.CoreSystem.CoreComponents
{
    public class CoreComponent : MonoBehaviour, ILogicUpdate
    {
        public Core Core { get; private set; }

        protected virtual void OnEnable()
        {

        }

        protected virtual void Awake()
        {
            Core = transform.parent.GetComponent<Core>();

            if (Core == null)
            {
                Debug.LogError("There is no Core in the parent!");
            }

            Core.AddComponent(this);
        }

        public virtual void Initialize()
        {
        }

        public virtual void LogicUpdate()
        {

        }

        protected virtual void OnDisable()
        {

        }

        protected virtual void OnDestroy()
        {

        }
    }
}