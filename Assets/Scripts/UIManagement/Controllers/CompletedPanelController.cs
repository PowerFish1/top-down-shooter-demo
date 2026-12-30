using Powerfish.GameManagement;
using Powerfish.LevelManagement;
using Powerfish.LoadingSystem;
using UnityEngine;

namespace Powerfish.UIManagement.Controllers
{
    public class CompletedPanelController : MonoBehaviour
    {
        public void RestartButton()
        {
            LevelManager.Instance.ChangeLevelStatus(LevelStates.NotActive);
            LoadingManager.Instance.LoadScene("CombatScene");
            transform.gameObject.SetActive(false);
        }

        public void MainMenuButton()
        {
            LevelManager.Instance.ChangeLevelStatus(LevelStates.NotActive);
            GameManager.Instance.ChangeGameStatus(GameStates.MainMenu);
            LoadingManager.Instance.LoadScene("MainMenuScene");
            transform.gameObject.SetActive(false);
        }
    }
}
