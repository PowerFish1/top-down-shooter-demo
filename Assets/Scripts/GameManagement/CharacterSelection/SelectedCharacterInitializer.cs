using Powerfish.GameManagement.Placement;
using Powerfish.CoreSystem.CoreComponents;
using UnityEngine;
using Powerfish.ObjectPoolSystem;

namespace Powerfish.GameManagement.CharacterSelection
{
    public class SelectedCharacterInitializer : MonoBehaviour
    {
        public void Initialize()
        {
            var selectedCharacter = CharacterSelectionManager.Instance.SelectedCharacter.CharacterPrefab;

            // Find existing CharacterParent or let PlacementController create it
            GameObject characterParent = GameObject.Find("CharacterParent");
            if (characterParent == null)
            {
                characterParent = new GameObject("CharacterParent");
            }

            if (selectedCharacter != null)
            {
                // Instantiate the character first
                var characterInstance = PoolManager.Instance.MainPools.GetObject(selectedCharacter);
                characterInstance.transform.SetParent(characterParent.transform);
                characterInstance.Initialize();

                // Get the Placeable component
                Placeable placeableComponent = characterInstance.GetComponentInChildren<Placeable>();

                if (placeableComponent != null && PlacementController.Instance != null)
                {
                    // Use the new placement logic: bench slots first (right to left), then random board slot
                    bool placed = PlacementController.Instance.TryPlaceCharacterAtOptimalSlot(placeableComponent);

                    if (!placed)
                    {
                        // Fallback to safe zone center if all slots are occupied
                        var safeZoneCenterPosition = Powerfish.MapManagement.BoundaryManager.Instance.GetCenterCellPosition();
                        characterInstance.transform.position = safeZoneCenterPosition;
                        Debug.LogWarning("All slots occupied - placed character at safe zone center as fallback");
                    }
                }
                else
                {
                    // Fallback to original behavior if no Placeable component or PlacementController
                    var safeZoneCenterPosition = Powerfish.MapManagement.BoundaryManager.Instance.GetCenterCellPosition();
                    characterInstance.transform.position = safeZoneCenterPosition;
                    Debug.LogWarning("No Placeable component or PlacementController found - using safe zone center");
                }
            }

            LevelManagement.LevelManager.Instance.ChangeLevelStatus(LevelManagement.LevelStates.WaitingForStart);
            UIManagement.UIManager.Instance.ShowPlayerMarketPanel(false);
            LevelManagement.LevelManager.Instance.ChangeLevelStatus(LevelManagement.LevelStates.Active);


            Destroy(gameObject);
        }
    }
}
