using Powerfish.GameManagement;
using Powerfish.LevelManagement.Data;
using UnityEngine;

namespace Powerfish.LoadingSystem
{
    public class LevelLoadingController : MonoBehaviour
    {
        private void Awake()
        {
            // Check if WaveManager has current game settings
            if (GameManager.Instance.CurrentGameStatus == GameStates.Playing)
            {
                SetupLevelLoadingOperations(GameManager.Instance.GameSettings.LevelSettings);
            }
            else
            {
                SetupDefaultOperations();
            }
        }

        private void SetupLevelLoadingOperations(D_LevelSettings levelSettingsData)
        {
            LoadingManager.Instance.ClearLoadingOperations();

            if (levelSettingsData != null)
            {
                InitializeBoundaryOperation initializeBoundaryOperation = new InitializeBoundaryOperation(GameManager.Instance.GameSettings.MapBoundarySettings);

                // Add boundary initialization
                LoadingManager.Instance.AddLoadingOperation(initializeBoundaryOperation);
                Debug.Log("Added InitializeBoundaryOperation to loading operations.");
            }
        }

        private void SetupDefaultOperations()
        {
            LoadingManager.Instance.ClearLoadingOperations();
        }
    }
}