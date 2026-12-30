using Powerfish.EntitySystem.Character.Data;
using Powerfish.UIManagement.Elements;
using Powerfish.UnlockingSystem;
using Powerfish.UIManagement.Controllers;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Powerfish.GameManagement.CharacterSelection
{
    public class CharacterSelectionController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject characterOptionPrefab;
        // CharacterOptionUI (Parent - Image(Rarity Color Here!) - Button)
        // *CharacterIcon_Image (Child of CharacterOptionUI - Image(Character Icon Here!)
        // *Highlight_Image (Child of CharacterOptionUI - Image(When Highlighted Enable it, Otherwise Disable!))
        // *Locked_Image (Child of CharacterOptionUI - Initially Set Active False(If CharacterData is Unlocked Enable))
        [SerializeField] private CharacterDetailsUI characterDetails;
        [SerializeField] private GameObject characterDetailsBlocker; // To block interaction when no character is selected
        [SerializeField] private Transform characterOptionsParent;
        [SerializeField] private TextMeshProUGUI unlockConditionText; // Text on blocker showing unlock condition
        [SerializeField] private Button startButton; // Start button reference from MainMenuController

        [Header("Unlock Conditions")]
        [SerializeField] private D_UnlockConditionRegistry unlockConditionRegistry;

        private List<CharacterOptionUI> characterOptions = new List<CharacterOptionUI>();
        private CharacterOptionUI currentlySelectedOption;

        private bool isCharacterSelectedForTheFirstTime = false;

        private void OnEnable()
        {
            // Subscribe to character selection event
            if (CharacterSelectionManager.Instance != null)
            {
                CharacterSelectionManager.Instance.OnCharacterSelected += OnCharacterSelected;
            }
        }

        private void OnDisable()
        {
            // Unsubscribe from character selection event
            if (CharacterSelectionManager.Instance != null)
            {
                CharacterSelectionManager.Instance.OnCharacterSelected -= OnCharacterSelected;
            }
        }

        private void OnCharacterSelected(D_Character character)
        {
            // Clear previous selection highlight
            if (currentlySelectedOption != null)
            {
                currentlySelectedOption.SetSelected(false);
            }

            // Find and set the new selected option (for both locked and unlocked)
            currentlySelectedOption = characterOptions.FirstOrDefault(option => option.CharacterData == character);
            if (currentlySelectedOption != null)
            {
                currentlySelectedOption.SetSelected(true);
            }

            // Check if character is locked
            if (!character.IsUnlocked)
            {
                // Show unlock condition
                ShowUnlockCondition(character);

                // Disable start button
                if (startButton != null)
                {
                    startButton.interactable = false;
                }

                return;
            }

            // Character is unlocked - proceed with normal selection
            // Hide blocker for unlocked characters
            if (characterDetailsBlocker != null)
            {
                characterDetailsBlocker.SetActive(false);
            }

            if (!isCharacterSelectedForTheFirstTime)
            {
                isCharacterSelectedForTheFirstTime = true;
            }

            // Enable start button for unlocked character
            if (startButton != null)
            {
                startButton.interactable = true;
            }
        }

        /// <summary>
        /// Show unlock condition for locked character
        /// </summary>
        private void ShowUnlockCondition(D_Character character)
        {
            // Show blocker
            if (characterDetailsBlocker != null)
            {
                characterDetailsBlocker.SetActive(true);
            }

            // Get and display unlock condition
            if (unlockConditionRegistry != null && unlockConditionText != null)
            {
                D_UnlockCondition unlockCondition = unlockConditionRegistry.GetUnlockCondition(character.CharacterName);

                if (unlockCondition != null)
                {
                    unlockConditionText.text = unlockCondition.UnlockDescription;
                }
                else
                {
                    unlockConditionText.text = "Unlock condition not available.";
                    Debug.LogWarning($"No unlock condition found for character: {character.CharacterName}");
                }
            }
        }

        public void GenerateCharacterCards()
        {
            ClearCharacterCards();

            if (characterOptionPrefab == null || characterOptionsParent == null)
            {
                Debug.LogError("Option prefab or CharacterOptionsParent is not assigned!");
                return;
            }

            if (CharacterSelectionManager.Instance.CharacterRegistryData != null)
            {
                List<D_Character> allCharacters = CharacterSelectionManager.Instance.CharacterRegistryData.AllCharacters;

                var sortedCharacters = allCharacters
                    .OrderByDescending(c => c.IsUnlocked)  // Unlocked first
                    .ThenBy<D_Character, int>(c => c.IsUnlocked ? (int)c.CharacterRarity : int.MaxValue)  // Sort unlocked by rarity
                    .ThenBy<D_Character, int>(c => !c.IsUnlocked ? (int)c.CharacterRarity : int.MaxValue)  // Sort locked by rarity
                    .ToList();

                foreach (var character in sortedCharacters)
                {
                    // Instantiate the CharacterOptionUI prefab
                    GameObject optionObj = Instantiate(characterOptionPrefab, characterOptionsParent);

                    // Get the CharacterOptionUI component and initialize it
                    CharacterOptionUI characterOptionUI = optionObj.GetComponent<CharacterOptionUI>();
                    if (characterOptionUI != null)
                    {
                        characterOptionUI.Initialize(character);
                        characterOptions.Add(characterOptionUI);
                    }
                    else
                    {
                        Debug.LogError("CharacterOptionUI component missing on characterOptionPrefab!");
                    }
                }
            }
            else
            {
                Debug.LogError("CharacterRegistry is not assigned in CharacterSelectionManager!");
                return;
            }
        }

        private void ClearCharacterCards()
        {
            foreach (var option in characterOptions)
            {
                if (option != null)
                    Destroy(option.gameObject);
            }
            characterOptions.Clear();
            currentlySelectedOption = null;
        }
    }
}
