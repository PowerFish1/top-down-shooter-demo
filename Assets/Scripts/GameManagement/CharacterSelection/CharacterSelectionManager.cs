using Powerfish.EntitySystem.Character.Data;
using Powerfish.GameManagement.CharacterSelection.Data;
using UnityEngine;

namespace Powerfish.GameManagement.CharacterSelection
{
    public class CharacterSelectionManager : MonoBehaviour
    {
        public static CharacterSelectionManager Instance { get; private set; }

        [field: Header("Character Selection")]
        [field: SerializeField] public D_Character SelectedCharacter { get; private set; }
        [field: SerializeField] public D_CharacterRegistry CharacterRegistryData { get; private set; }

        // Event
        public System.Action<D_Character> OnCharacterSelected;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        public void SelectCharacter(D_Character character)
        {
            SelectedCharacter = character;
            OnCharacterSelected?.Invoke(character);
        }
    }
}