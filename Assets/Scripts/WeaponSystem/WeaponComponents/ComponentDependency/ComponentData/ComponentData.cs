using UnityEngine;

namespace Powerfish.WeaponSystem.WeaponComponents
{
    public class ComponentData
    {
        [SerializeField, HideInInspector] private string name;

        public void SetAttackName(int i) => name = $"Attack {i}";
    }
}