using Powerfish.ClassSystem;
using Powerfish.UIManagement.Controllers;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Powerfish.UIManagement.Elements
{
    public class ClassDashboardUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("UI Elements")]
        [SerializeField] private Image classIconImage;
        [SerializeField] private TextMeshProUGUI classNameText;
        [SerializeField] private TextMeshProUGUI currentCountText;
        [SerializeField] private TextMeshProUGUI nextThresholdText;

        private D_ClassEffect classData;
        private int currentCount;
        private int nextThresholdCount;
        private bool isSubscribed = false;

        private ClassesPanelController classesPanelController;
        private ClassDescriptionPopupUI classDescriptionPopupUI;

        public void Initialize(D_ClassEffect data, int count)
        {
            classData = data;
            currentCount = count;

            UpdateClassDashboardUI();
            SubscribeToEvents();

            classesPanelController = UIManager.Instance.UserUIElements.ClassesPanelController;
            classDescriptionPopupUI = classesPanelController.ClassDescriptionPopupUI;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {

            UpdateClassPopupUI();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (classDescriptionPopupUI != null)
            {
                classDescriptionPopupUI.Hide();
            }
        }

        private void UpdateClassPopupUI()
        {
            if (classDescriptionPopupUI != null && classData != null)
            {
                // Set popup as child of this ClassDashboardUI
                classDescriptionPopupUI.PopupUIParent.SetParent(transform, false);

                // Show popup with current class data and count
                classDescriptionPopupUI.Show(classData, currentCount);
            }
        }

        public void UpdateClassCount(int newCount)
        {
            currentCount = newCount;
            UpdateClassDashboardUI();
        }

        private void UpdateClassDashboardUI()
        {
            if (classData == null) return;

            transform.localScale = Vector3.one;
            UpdateBasicInfo();
            UpdateThresholdInfo();
        }

        private void UpdateBasicInfo()
        {
            if (classIconImage != null && classData.classIcon != null)
                classIconImage.sprite = classData.classIcon;

            if (classNameText != null)
                classNameText.text = classData.className;

            if (currentCountText != null)
                currentCountText.text = currentCount.ToString();
        }

        private void UpdateThresholdInfo()
        {
            var thresholds = classData.GetAllThresholdCounts();
            nextThresholdCount = GetNextThreshold(thresholds, currentCount);

            if (nextThresholdText != null)
            {
                if (nextThresholdCount > 0)
                {
                    nextThresholdText.text = $"{currentCount}/{nextThresholdCount}";
                }
                else
                {
                    nextThresholdText.text = $"{currentCount}/MAX";
                }
            }
        }



        private int GetNextThreshold(System.Collections.Generic.List<int> thresholds, int currentCount)
        {
            foreach (var threshold in thresholds)
            {
                if (threshold > currentCount)
                    return threshold;
            }
            return -1;
        }

        private int GetPreviousThreshold(System.Collections.Generic.List<int> thresholds, int currentCount)
        {
            int previous = 0;
            foreach (var threshold in thresholds)
            {
                if (threshold > currentCount)
                    break;
                previous = threshold;
            }
            return previous;
        }

        private void SubscribeToEvents()
        {
            if (!isSubscribed && ClassTracker.Instance != null)
            {
                ClassTracker.Instance.OnClassCountChanged += HandleClassCountChanged;
                isSubscribed = true;
            }
        }

        private void UnsubscribeFromEvents()
        {
            if (isSubscribed && ClassTracker.Instance != null)
            {
                ClassTracker.Instance.OnClassCountChanged -= HandleClassCountChanged;
                isSubscribed = false;
            }
        }

        private void HandleClassCountChanged(D_ClassEffect changedClass, int newCount)
        {
            if (changedClass == classData)
            {
                UpdateClassCount(newCount);
            }
        }

        private void OnDisable()
        {
            UnsubscribeFromEvents();
        }

        private void OnDestroy()
        {
            UnsubscribeFromEvents();
        }

        
    }
}
