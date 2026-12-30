using Powerfish.EntitySystem.Character.Data;
using UnityEngine;

namespace Powerfish.UnlockingSystem
{
    [CreateAssetMenu(fileName = "D_Character_UnlockCondition", menuName = "Data/Unlock Condition Data/Unlock Condition Data")]
    public class D_UnlockCondition : ScriptableObject
    {
        [field: SerializeField] public D_Character UnlockingCharacterData { get; private set; }
        [field: SerializeField, TextArea(3,5)] public string UnlockDescription { get; private set; }
        [field: SerializeField] public bool IsConditionDone { get; private set; } = false;

        public void SetConditionDone(bool isDone)
        {
            IsConditionDone = isDone;

            // If condition is done, unlock the character
            if (isDone && UnlockingCharacterData != null)
            {
                UnlockingCharacterData.SetUnlock(true);
                Debug.Log($"Character '{UnlockingCharacterData.CharacterName}' unlocked!");
            }
        }
    }
}
