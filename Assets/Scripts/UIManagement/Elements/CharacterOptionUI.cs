using Powerfish.EntitySystem.Character.Data;
using Powerfish.GameManagement.CharacterSelection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Powerfish.UIManagement.Elements
{
    public class CharacterOptionUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [field: SerializeField] public Button SelectCharacterButton { get; private set; }
        [field: SerializeField] public Image RarityBackgroundImage { get; private set; }
        [field: SerializeField] public Image CharacterIconImage { get; private set; }
        [field: SerializeField] public Image OptionHighlightImage { get; private set; }
        [field: SerializeField] public GameObject LockedImageObject { get; private set; }

        public D_Character CharacterData { get; private set; }

        public bool IsLocked { get; private set; }
        public bool IsSelected { get; private set; }
        public bool IsHighlighted { get; private set; }

        private void Awake()
        {
            if (SelectCharacterButton != null)
            {
                SelectCharacterButton.onClick.AddListener(OnCharacterSelected);
            }
        }

        public void Initialize(D_Character character)
        {
            CharacterData = character;

            // Check if character is locked (using IsUnlocked property)
            IsLocked = !character.IsUnlocked;

            // Set character icon
            if (CharacterIconImage != null && character.CharacterIcon != null)
            {
                CharacterIconImage.sprite = character.CharacterIcon;

                // Apply locked color tint if character is locked
                if (IsLocked)
                {
                    CharacterIconImage.color = D_Character.LockedCharacterHintColor;
                }
                else
                {
                    CharacterIconImage.color = Color.white;
                }
            }

            // Set rarity background color based on lock status
            if (RarityBackgroundImage != null)
            {
                if (IsLocked)
                {
                    RarityBackgroundImage.color = D_Character.LockedBackgroundColor;
                }
                else
                {
                    RarityBackgroundImage.color = character.GetRarityColor();
                }
            }

            // Show/hide locked image
            if (LockedImageObject != null)
            {
                LockedImageObject.SetActive(IsLocked);
            }

            // Keep button interactable even if locked (so we can show unlock info)
            if (SelectCharacterButton != null)
            {
                SelectCharacterButton.interactable = true;
            }

            // Initially not highlighted or selected
            UpdateHighlightVisual();
        }

        private void OnCharacterSelected()
        {
            if (CharacterData == null)
                return;

            // Notify the CharacterSelectionManager (handles both locked and unlocked)
            if (CharacterSelectionManager.Instance != null)
            {
                CharacterSelectionManager.Instance.SelectCharacter(CharacterData);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            IsHighlighted = true;
            UpdateHighlightVisual();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            IsHighlighted = false;
            UpdateHighlightVisual();
        }

        public void SetSelected(bool selected)
        {
            IsSelected = selected;
            UpdateHighlightVisual();
        }

        /// <summary>
        /// Updates highlight image based on selection and hover state
        /// </summary>
        private void UpdateHighlightVisual()
        {
            if (OptionHighlightImage != null)
            {
                // Show highlight if selected OR if being hovered
                bool shouldShowHighlight = IsSelected || IsHighlighted;
                OptionHighlightImage.enabled = shouldShowHighlight;
            }
        }

        private void OnDestroy()
        {
            if (SelectCharacterButton != null)
            {
                SelectCharacterButton.onClick.RemoveListener(OnCharacterSelected);
            }
        }
    }
}
