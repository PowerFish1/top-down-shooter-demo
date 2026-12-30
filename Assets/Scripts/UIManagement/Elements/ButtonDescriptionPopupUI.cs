using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Powerfish.UIManagement.Elements
{
    public class ButtonDescriptionPopupUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Popup UI Elements")]
        [SerializeField] private RectTransform popupUIParent;
        [SerializeField] private TextMeshProUGUI buttonFunctionNameText;
        [SerializeField] private TextMeshProUGUI buttonDescriptionText;
        [SerializeField] private string buttonFunctionName;
        [SerializeField][TextArea(3, 5)] private string buttonDescription;


        #region Constants
        // Buy XP Button
        private const string buyXPButtonFunctionName = "Buy XP [F]";
        private const string buyXPButtonDescription = "You gain 4 XP for the next level." +
            " Leveling up gives you additional team size and allow you to find stronger characters in the market." +
            " Between every waves you gain 2 XP..";

        // Refresh Page Button
        private const string refreshButtonFunctionName = "Refresh [R]";
        private const string refreshButtonDescription = "Refresh the market for 2 Gold." +
            " The market offers 5 random characters to recruit." +
            " At the start of every wave market refreshes automatically for free.";
        #endregion

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (eventData.pointerEnter == null) return;

            popupUIParent.gameObject.SetActive(true);

            buttonFunctionNameText.text = buttonFunctionName;
            buttonDescriptionText.text = buttonDescription;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            popupUIParent.gameObject.SetActive(false);
        }
    }
}
