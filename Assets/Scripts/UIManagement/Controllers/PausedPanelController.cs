using Powerfish.GameManagement;
using Powerfish.LevelManagement;
using Powerfish.LoadingSystem;
using Powerfish.Utilities;
using UnityEngine;

namespace Powerfish.UIManagement
{
    public class PausedPanelController : MonoBehaviour
    {
        private void OnEnable()
        {
            if (GameManager.Instance.CurrentGameStatus == GameStates.Playing)
            {
                LevelManager.Instance.ChangeLevelStatus(LevelStates.Paused);
            }
        }

        public void ResumeButton()
        {
            LevelManager.Instance.ChangeLevelStatus(LevelStates.Resume);
            transform.gameObject.SetActive(false);
        }

        public void RestartButton()
        {
            TimeManager.UnfreezeTime();
            LevelManager.Instance.ChangeLevelStatus(LevelStates.NotActive);
            LoadingManager.Instance.LoadScene("CombatScene");
            transform.gameObject.SetActive(false);
        }

        public void SettingsButton()
        {
            var selected = UnityEngine.EventSystems.EventSystem.current?.currentSelectedGameObject;

            var parent = selected.transform.parent;

            parent.gameObject.SetActive(false);
        }

        public void MainMenuButton()
        {
            TimeManager.UnfreezeTime();
            LevelManager.Instance.ChangeLevelStatus(LevelStates.NotActive);
            GameManager.Instance.ChangeGameStatus(GameStates.MainMenu);
            LoadingManager.Instance.LoadScene("MainMenuScene");
        }
    }
}
