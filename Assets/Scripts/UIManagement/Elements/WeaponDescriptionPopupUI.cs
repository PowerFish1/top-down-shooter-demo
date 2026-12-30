using Powerfish.CoreSystem.CoreComponents;
using Powerfish.WeaponSystem.Data;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

namespace Powerfish.UIManagement.Elements
{
    public class WeaponDescriptionPopupUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Popup UI Elements")]
        [SerializeField] private RectTransform popupUIParent;
        [SerializeField] Image weaponIconImage;
        [SerializeField] TextMeshProUGUI weaponNameText;
        [SerializeField] TextMeshProUGUI weaponDescriptionText;

        private CharacterDetailsUI characterDetailsUI;
        private D_Weapon weaponData;

        private void Start()
        {
            characterDetailsUI = UIManager.Instance.UserUIElements.CharacterDetailsUI;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (eventData.pointerEnter == null || characterDetailsUI == null) return;

            // Get weapon data from Character's Inventory if Character reference exists
            if (characterDetailsUI.Character != null)
            {
                var inventory = characterDetailsUI.Character.Core.GetCoreComponent<Inventory>();
                if (inventory != null)
                {
                    weaponData = inventory.WeaponData;
                }
            }
            if (weaponData == null)
            {
                return; // Don't show popup if no weapon data
            }

            popupUIParent.gameObject.SetActive(true);

            // Update popup content
            if (weaponIconImage != null)
                weaponIconImage.sprite = weaponData.Icon;
            if (weaponNameText != null)
                weaponNameText.text = weaponData.Name;
            if (weaponDescriptionText != null)
                weaponDescriptionText.text = weaponData.Description;

            popupUIParent.SetParent(transform, false);
            popupUIParent.anchorMin = new Vector2(0, 1);
            popupUIParent.anchorMax = new Vector2(0, 1);
            popupUIParent.pivot = new Vector2(1, 0);
            popupUIParent.anchoredPosition = new Vector2(-3f, 3f);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            popupUIParent.gameObject.SetActive(false);
        }
    }
}
