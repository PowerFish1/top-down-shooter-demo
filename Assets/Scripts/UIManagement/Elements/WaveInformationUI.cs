using Powerfish.EntitySystem._Player;
using Powerfish.LevelManagement;
using System.Collections;
using UnityEngine;

namespace Powerfish.UIManagement.Elements
{
    public class WaveInformationUI : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshProUGUI informationText;
        [SerializeField] private GameObject countdownObject;
        [SerializeField] private TMPro.TextMeshProUGUI countdownText;

        public event System.Action OnInformationCountdownComplete;

        private Coroutine activeCountdownCoroutine;

        private void OnEnable()
        {
            LevelManager.Instance.OnLevelStatusChanged += UpdateWaveStateText;
        }

        private void UpdateWaveStateText(LevelStates status)
        {
            if (status == LevelStates.Started)
            {
                informationText.text = $"Wave {LevelManager.Instance.CurrentWave.WaveNumber + 1}";
            }
            else if (status == LevelStates.Completed)
            {
                countdownObject.SetActive(false);
                informationText.text = "Wave Completed!";
            }
            else if (status == LevelStates.WaitingForStart)
            {
                informationText.text = $"Next Wave: {LevelManager.Instance.CurrentWave.WaveNumber + 1}";
            }
            else if (status == LevelStates.Failed)
            {
                // Stop any active countdown coroutines
                if (activeCountdownCoroutine != null)
                {
                    StopCoroutine(activeCountdownCoroutine);
                    activeCountdownCoroutine = null;
                }

                // Disable countdown object and show failed message
                countdownObject.SetActive(false);
                informationText.text = "Level Failed!";


                var uiManager = UIManagement.UIManager.Instance;
                uiManager.ShowItemsPanel(false);
                uiManager.ShowPlayerMarketPanel(false);
                StartCoroutine(WaveFailedCountdown());
            }
            else if (status == LevelStates.Win)
            {
                // Stop any active countdown coroutines
                if (activeCountdownCoroutine != null)
                {
                    StopCoroutine(activeCountdownCoroutine);
                    activeCountdownCoroutine = null;
                }

                // Disable countdown object and show win message
                countdownObject.SetActive(false);
                informationText.text = "Level Completed!";

                var uiManager = UIManagement.UIManager.Instance;
                uiManager.ShowItemsPanel(false);
                uiManager.ShowPlayerMarketPanel(false);
                StartCoroutine(WaveCompletedCountdown());
            }
        }

        public IEnumerator StartWaveCountdown()
        {
            countdownObject.SetActive(true);
            informationText.text = $"Wave {LevelManager.Instance.CurrentWave.WaveNumber + 1} Starting In:";
            countdownText.text = "3";
            yield return new WaitForSeconds(1f);
            countdownText.text = "2";
            yield return new WaitForSeconds(1f);
            countdownText.text = "1";
            yield return new WaitForSeconds(1f);
            informationText.text = $"Wave {LevelManager.Instance.CurrentWave.WaveNumber + 1} Started!";
            yield return new WaitForSeconds(1f);
            countdownObject.SetActive(false);

            OnInformationCountdownComplete?.Invoke();
        }

        public IEnumerator WaveProcessCountdown()
        {
            activeCountdownCoroutine = StartCoroutine(WaveProcessCountdownInternal());
            yield return activeCountdownCoroutine;
        }

        private IEnumerator WaveProcessCountdownInternal()
        {
            int duration = LevelManager.Instance.CurrentWave.WaveDuration;
            while (duration > 0 && (LevelManager.Instance.CurrentLevelStatus == LevelStates.Started || LevelManager.Instance.CurrentLevelStatus == LevelStates.Paused || LevelManager.Instance.CurrentLevelStatus == LevelStates.Resume))
            {
                // Only count down when not paused
                if (LevelManager.Instance.CurrentLevelStatus == LevelStates.Started || LevelManager.Instance.CurrentLevelStatus == LevelStates.Resume)
                {
                    countdownObject.SetActive(true);
                    countdownText.text = duration.ToString();
                    yield return new WaitForSeconds(1f);
                    duration--;
                }
                else
                {
                    // Wait while paused
                    yield return null;
                }
            }

            // Only complete normally if we weren't stopped by level failure
            if (LevelManager.Instance.CurrentLevelStatus == LevelStates.Started || LevelManager.Instance.CurrentLevelStatus == LevelStates.Resume)
            {
                countdownObject.SetActive(false);
                OnInformationCountdownComplete?.Invoke();
            }

            activeCountdownCoroutine = null;
        }

        public IEnumerator WaveEndedCountdown()
        {
            yield return new WaitForSeconds(2f);

            OnInformationCountdownComplete?.Invoke();
        }

        public IEnumerator WaveFailedCountdown()
        {
            yield return new WaitForSeconds(2f);

            // Show the failed panel after the countdown
            var uiManager = UIManagement.UIManager.Instance;
            uiManager.ShowFailedPanel(true);

            OnInformationCountdownComplete?.Invoke();
        }

        public IEnumerator WaveCompletedCountdown()
        {
            yield return new WaitForSeconds(2f);

            // Show the completed panel after the countdown
            var uiManager = UIManagement.UIManager.Instance;
            uiManager.ShowCompletedPanel(true);

            OnInformationCountdownComplete?.Invoke();
        }

        private void OnDisable()
        {
            LevelManager.Instance.OnLevelStatusChanged -= UpdateWaveStateText;
        }
    }
}
