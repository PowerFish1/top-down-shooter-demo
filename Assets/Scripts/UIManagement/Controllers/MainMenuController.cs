using Powerfish.GameManagement;
using Powerfish.GameManagement.CharacterSelection;
using Powerfish.LoadingSystem;
using Powerfish.EntitySystem.Character.Data;
using UnityEngine;

namespace Powerfish.UIManagement.Controllers
{
    public class MainMenuController : MonoBehaviour
    {
        [Header("Character Selection")]
        [SerializeField] private GameObject characterSelectionPanel;
        [SerializeField] private CharacterSelectionController characterSelectionController;
        [SerializeField] private UnityEngine.UI.Button startButton;

        [Header("Settings")]
        [SerializeField] private GameObject settingsPanel;

        private void OnEnable()
        {
            GameManager.Instance.ChangeGameStatus(GameStates.MainMenu);

            // Disable start button initially
            if (startButton != null)
            {
                startButton.interactable = false;
            }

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
            // Enable start button only if character is unlocked
            if (startButton != null)
            {
                startButton.interactable = character.IsUnlocked;
            }
        }

        public void PlayButton()
        {
            // Show character selection first
            if (characterSelectionPanel != null)
            {
                characterSelectionPanel.SetActive(true);
                characterSelectionController.GenerateCharacterCards();
            }
            else
            {
                Debug.LogWarning("CharacterSelectionPanel is not assigned in MainMenuController");
                return;
            }
        }

        public void StartButton()
        {
            // Load the combat scene
            LoadingManager.Instance.LoadScene(sceneName: "CombatScene");
        }

        public void SettingsButton()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(true);
            }
            else
            {
                Debug.LogWarning("SettingsPanel is not assigned in MainMenuController");
            }
        }

        public void CloseButton()
        {
            var selected = UnityEngine.EventSystems.EventSystem.current?.currentSelectedGameObject;

            var parent = selected.transform.parent;

            parent.gameObject.SetActive(false);
        }

        public void QuitButton()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}