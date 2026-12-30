using Powerfish.UIManagement;
using UnityEngine;

namespace Powerfish.CoreSystem.CoreComponents
{
    // Component to add to GameObjects (Zombies, etc.)
    public class UIRegistrar : CoreComponent
    {
        protected override void OnEnable()
        {
            base.OnEnable();

            if (UIManager.Instance != null)
            {
                UIManager.Instance.RegisterEntity(Core.Root);
            }
            else
            {
                Debug.LogWarning("UIManager instance not found. Cannot register UI element.");
            }
        } 

        protected override void OnDisable()
        {
            base.OnDisable();

            if (UIManager.Instance != null)
            {
                UIManager.Instance.UnregisterEntity(Core.Root);
            }
        }
    }
}
