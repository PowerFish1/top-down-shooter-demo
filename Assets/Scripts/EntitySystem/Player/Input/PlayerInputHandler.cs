using Powerfish.CoreSystem.CoreComponents;
using Powerfish.GameManagement;
using Powerfish.LevelManagement;
using Powerfish.UIManagement;
using Powerfish.UIManagement.Elements;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Powerfish.EntitySystem._Player
{
    public class PlayerInputHandler : MonoBehaviour
    {
        private Camera mainCamera;

        public event Action OnResetCameraCall;
        public event Action OnPauseCall;
        public event Action<Vector2> OnCameraPanStarted;
        public event Action<Vector2> OnCameraPanning;
        public event Action OnCameraPanEnded;
        public event Action<Vector2> OnMoveToPosition;
        public event Action<Character.Character> OnRightClickToCharacter;
        public event Action OnLeftClick;
        public event Action<float> OnCameraZoom;
        public event Action OnStopOrder;

        public Vector2 TargetMovePosition { get; private set; }
        public bool HasMoveTarget { get; private set; }
        public bool IsCameraPanning { get; private set; }
        public bool IsResetCameraHeld { get; private set; }

        private void Awake()
        {
            mainCamera = Camera.main;
        }

        public void OnResetCamera(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                IsResetCameraHeld = true;
                if (GameManager.Instance.CurrentGameStatus == GameStates.Playing)
                {
                    OnResetCameraCall?.Invoke();
                }
            }
            else if (context.canceled)
            {
                IsResetCameraHeld = false;
            }
        }

        public void OnCameraPan(InputAction.CallbackContext context)
        {
            if (GameManager.Instance.CurrentGameStatus == GameStates.Playing)
            {
                if (context.started)
                {
                    IsCameraPanning = true;
                    Vector2 mousePosition = Mouse.current.position.ReadValue();
                    OnCameraPanStarted?.Invoke(mousePosition);
                }
                else if (context.performed)
                {
                    Vector2 mousePosition = Mouse.current.position.ReadValue();
                    OnCameraPanning?.Invoke(mousePosition);
                }
                else if (context.canceled)
                {
                    IsCameraPanning = false;
                    OnCameraPanEnded?.Invoke();
                }
            }
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (GameManager.Instance.CurrentGameStatus == GameStates.Playing)
                {
                    Vector2 mousePosition = Mouse.current.position.ReadValue();
                    Vector3 worldPosition = mainCamera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, -mainCamera.transform.position.z));

                    // Raycast to check if clicking on a character
                    RaycastHit2D hit = Physics2D.Raycast(worldPosition, Vector2.zero);

                    if (hit.collider != null)
                    {
                        // Check if the clicked object is a character
                        Character.Character character = hit.collider.GetComponentInParent<Character.Character>();
                        if (character != null)
                        {
                            OnRightClickToCharacter?.Invoke(character);
                            return;
                        }
                    }

                    // No character clicked, proceed with normal move command
                    TargetMovePosition = new Vector2(worldPosition.x, worldPosition.y);
                    HasMoveTarget = true;

                    OnMoveToPosition?.Invoke(TargetMovePosition);
                    OnRightClickToCharacter?.Invoke(null);
                }
            }
        }

        public void ClearMoveTarget()
        {
            HasMoveTarget = false;
        }

        public void OnCameraZoomInput(InputAction.CallbackContext context)
        {
            if (GameManager.Instance.CurrentGameStatus == GameStates.Playing)
            {
                float scrollValue = context.ReadValue<float>();

                if (scrollValue != 0f)
                {
                    OnCameraZoom?.Invoke(scrollValue);
                }
            }
        }

        public void OnStop(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (GameManager.Instance.CurrentGameStatus == GameStates.Playing)
                {
                    OnStopOrder?.Invoke();
                }
            }
        }

        public void OnPause(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (GameManager.Instance.CurrentGameStatus == GameStates.Playing)
                {
                    if (LevelManager.Instance.CurrentLevelStatus == LevelStates.Paused)
                    {
                        UIManager.Instance.ShowPausedPanel(false);
                    }
                    else if (LevelManager.Instance.CurrentLevelStatus == LevelStates.Started ||
                             LevelManager.Instance.CurrentLevelStatus == LevelStates.Resume || LevelManager.Instance.CurrentLevelStatus == LevelStates.WaitingForStart)
                    {
                        UIManager.Instance.ShowPausedPanel(true);
                    }
                    OnPauseCall?.Invoke();
                }
            }
        }

        public void OnLeftClickInput(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (GameManager.Instance.CurrentGameStatus == GameStates.Playing)
                {
                    OnLeftClick?.Invoke();
                }
            }
        }
    }
}