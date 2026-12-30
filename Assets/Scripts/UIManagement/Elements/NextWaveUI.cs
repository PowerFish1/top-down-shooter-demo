using Powerfish.LevelManagement;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Powerfish.UIManagement.Elements
{
    public class NextWaveUI : MonoBehaviour
    {
        [SerializeField] private Button nextWaveButton;
        [SerializeField] private TextMeshProUGUI waveNumberText;

        private void Start()
        {
            LevelManager.Instance.OnLevelStatusChanged += HandleLevelStatusChanged;
            nextWaveButton.onClick.AddListener(NextWaveButton);
        }

        private void HandleLevelStatusChanged(LevelStates status)
        {
            if (status == LevelStates.WaitingForStart)
            {
                if (LevelManager.Instance.CurrentWave.WaveNumber == 0) return;

                nextWaveButton.gameObject.SetActive(true);
                waveNumberText.gameObject.SetActive(true);
                waveNumberText.text = $"Wave {LevelManager.Instance.CurrentWave.WaveNumber + 1}";

                var uiManager = UIManager.Instance;
                var userUIElements = uiManager.UserUIElements;

                if (!userUIElements.PlayerMarketPanel.isActiveAndEnabled)
                {
                    UIManager.Instance.ShowPlayerMarketPanel(true);
                }
            }
            else if (status == LevelStates.Started || status == LevelStates.NotActive)
            {
                nextWaveButton.gameObject.SetActive(false);
                waveNumberText.gameObject.SetActive(false);
            }
        }

        private void NextWaveButton()
        {
            LevelManager.Instance.StartNextWave();
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            LevelManager.Instance.OnLevelStatusChanged -= HandleLevelStatusChanged;
        }
    }
}
