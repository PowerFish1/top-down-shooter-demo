using Powerfish.GameManagement.Data;
using UnityEngine;

namespace Powerfish.GameManagement
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [field: SerializeField] public D_GameSettings GameSettings { get; private set; }

        [field: SerializeField] public GameStates CurrentGameStatus { get; private set; } = GameStates.NotStarted;

        // Event
        public event System.Action<GameStates> OnGameStatusChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Update the current level status and trigger associated behaviors
        /// </summary>
        public void ChangeGameStatus(GameStates status)
        {
            CurrentGameStatus = status;

            GameStatusBehaviour(CurrentGameStatus); // Call the method to handle the level status change

            OnGameStatusChanged?.Invoke(CurrentGameStatus); // Trigger the event
        }


        /// <summary>
        /// Game status behavior handling
        /// </summary>
        private void GameStatusBehaviour(GameStates status)
        {
            switch (status)
            {
                case GameStates.NotStarted:
                    // Handle not started state
                    {

                    }
                    break;
                case GameStates.MainMenu:
                    // Handle main menu state
                    {
                    }
                    break;
                case GameStates.Playing:
                    // Handle started state
                    {

                    }
                    break;
            }
        }

        private void OnDestroy()
        {
            ChangeGameStatus(GameStates.NotStarted);
        }
    }

    public enum GameStates
    {
        NotStarted,
        MainMenu,
        Playing,
    }
}