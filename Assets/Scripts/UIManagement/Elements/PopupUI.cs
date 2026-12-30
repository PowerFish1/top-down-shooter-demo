using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Powerfish.ObjectPoolSystem;

namespace Powerfish.UIManagement.Elements
{
    public class PopupUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private Image visualImage;
        [SerializeField] private CanvasGroup canvasGroup;

        [Header("Animation Settings")]
        [SerializeField] private float floatDistance = 15f;
        [SerializeField] private float duration = 1.0f;
        [SerializeField] private float fadeDelay = 0.25f;

        private RectTransform rectTransform;
        private Coroutine displayCoroutine;
        private float defaultFontSize;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            // Store default font size
            if (messageText != null)
                defaultFontSize = messageText.fontSize;
        }

        public void Initialize(string message, PopupType type, Sprite icon = null, Color? textColor = null)
        {
            SetMessage(message);
            SetType(type, textColor);
            SetIcon(icon);
        }

        public void SetMessage(string message)
        {
            if (messageText != null)
            {
                messageText.text = message;
            }
        }

        public void SetType(PopupType type, Color? customColor = null)
        {
            if (messageText == null) return;

            // Apply color based on type
            if (customColor.HasValue)
            {
                messageText.color = customColor.Value;
            }
            else
            {
                messageText.color = GetColorForType(type);
            }

            // Set font size based on type
            if (type == PopupType.Warning)
            {
                messageText.fontSize = defaultFontSize * 4f;
            }
            else
            {
                messageText.fontSize = defaultFontSize;
            }
        }

        public void SetIcon(Sprite sprite)
        {
            if (visualImage != null)
            {
                if (sprite != null)
                {
                    visualImage.sprite = sprite;
                    visualImage.enabled = true;
                }
                else
                {
                    visualImage.enabled = false;
                }
            }
        }

        public void Show(Vector3 worldPosition)
        {
            // Convert world position to screen position
            transform.position = worldPosition;

            // Reset state
            if (canvasGroup != null)
                canvasGroup.alpha = 1f;

            // Start display animation
            if (displayCoroutine != null)
                StopCoroutine(displayCoroutine);

            displayCoroutine = StartCoroutine(DisplayPopupUI());
        }

        private IEnumerator DisplayPopupUI()
        {
            Vector3 startPos = rectTransform.anchoredPosition;
            Vector3 endPos = startPos + Vector3.up * floatDistance;

            float elapsed = 0f;

            // Animate upward movement and fade
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;

                // Ease out quad for movement
                float moveT = 1f - (1f - t) * (1f - t);
                rectTransform.anchoredPosition = Vector3.Lerp(startPos, endPos, moveT);

                // Start fading after delay
                if (elapsed > fadeDelay && canvasGroup != null)
                {
                    float fadeT = (elapsed - fadeDelay) / (duration - fadeDelay);
                    // Ease in quad for fade
                    fadeT = fadeT * fadeT;
                    canvasGroup.alpha = 1f - fadeT;
                }

                yield return null;
            }

            // Return to pool
            ReturnToPool();
        }

        private void ReturnToPool()
        {
            // Reset state
            if (canvasGroup != null)
                canvasGroup.alpha = 1f;

            rectTransform.anchoredPosition = Vector3.zero;

            // Return to pool
            if (PoolManager.Instance?.MainPools != null)
            {
                PoolManager.Instance.MainPools.ReturnObject(this);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private Color GetColorForType(PopupType type)
        {
            switch (type)
            {
                case PopupType.Damage:
                    return Color.white;
                case PopupType.CriticalDamage:
                    return new Color(1f, 0.3f, 0f); // Orange-red
                case PopupType.Heal:
                    return new Color(0f, 1f, 0.3f); // Bright green
                case PopupType.Lifesteal:
                    return new Color(0.5f, 1f, 0.5f); // Light green
                case PopupType.Dodge:
                    return new Color(1f, 1f, 0f); // Yellow
                case PopupType.Positive:
                    return Color.green;
                case PopupType.Negative:
                    return Color.red;
                case PopupType.Neutral:
                    return Color.white;
                case PopupType.Warning:
                    return new Color(1f, 0.5f, 0f); // Orange
                default:
                    return Color.white;
            }
        }

        private void OnDisable()
        {
            // Stop coroutine when disabled
            if (displayCoroutine != null)
            {
                StopCoroutine(displayCoroutine);
                displayCoroutine = null;
            }
        }
    }

    public enum PopupType
    {
        Damage,
        CriticalDamage,
        Heal,
        Lifesteal,
        Dodge,
        Positive,
        Negative,
        Neutral,
        Warning
    }

    public class PopupData
    {
        public string Message;
        public PopupType Type;
        public Sprite Icon;
        public Color? CustomColor;
        public Vector3 WorldPosition;
    }
}
