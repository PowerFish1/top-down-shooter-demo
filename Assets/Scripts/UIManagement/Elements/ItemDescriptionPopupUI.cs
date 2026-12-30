using Powerfish.CoreSystem.CoreComponents;
using Powerfish.ItemSystem.Data;
using Powerfish.ItemSystem.Items;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Powerfish.UIManagement.Elements
{
    public class ItemDescriptionPopupUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Popup UI Elements")]
        [SerializeField] private RectTransform popupUIParent;
        [SerializeField] private Image itemIconImage;
        [SerializeField] private TextMeshProUGUI itemNameText;
        [SerializeField] private TextMeshProUGUI targetText;
        [SerializeField] private TextMeshProUGUI itemDescriptionText;

        [Header("Item Slot Index")]
        [SerializeField] private int itemSlotIndex = 0; // 0 or 1 for the two item slots

        private CharacterDetailsUI characterDetailsUI;
        private D_Item itemData;

        private void Start()
        {
            characterDetailsUI = UIManager.Instance.UserUIElements.CharacterDetailsUI;
            popupUIParent.gameObject.SetActive(false);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (eventData.pointerEnter == null || characterDetailsUI == null) return;

            // Get item data from the CharacterDetailsUI's character reference
            if (characterDetailsUI.Character != null)
            {
                var inventory = characterDetailsUI.Character.Core.GetCoreComponent<Inventory>();
                if (inventory != null && itemSlotIndex >= 0 && itemSlotIndex < inventory.ItemDatas.Length)
                {
                    itemData = inventory.ItemDatas[itemSlotIndex];
                }
            }

            if (itemData == null)
            {
                return; // Don't show popup if no item data
            }

            popupUIParent.gameObject.SetActive(true);

            // Update popup content
            if (itemIconImage != null)
                itemIconImage.sprite = itemData.ItemIcon;
            if (itemNameText != null)
                itemNameText.text = itemData.ItemName;
            if (itemDescriptionText != null)
                itemDescriptionText.text = itemData.Description;
            if (targetText != null)
            {
                // Get bonus information from ItemDependency
                string bonusText = GetItemBonusText(itemData);
                targetText.text = bonusText;
            }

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

        #region Reflection Methods
        private string GetItemBonusText(D_Item item)
        {
            if (item?.ItemDependency == null)
                return "";

            // Use reflection to get the ItemData dynamically
            var dependencyType = item.ItemDependency.GetType();
            var baseType = dependencyType.BaseType;

            // Check if it's an ItemDependency<T> where T is ItemData
            if (baseType != null && baseType.IsGenericType && baseType.GetGenericTypeDefinition() == typeof(ItemDependency<>))
            {
                var itemDataType = baseType.GetGenericArguments()[0];

                // Get the GetItemData property
                var property = dependencyType.BaseType.GetProperty("GetItemData");
                if (property != null)
                {
                    var itemData = property.GetValue(item.ItemDependency);
                    if (itemData != null)
                    {
                        return ExtractBonusFromItemData(itemData);
                    }
                }
            }

            return "";
        }

        private string ExtractBonusFromItemData(object itemData)
        {
            // Cast to ItemData base class to access StatType and Amount directly
            if (itemData is ItemData data)
            {
                return $"<sprite name=\"{data.StatType}Icon\">+{data.Amount}";
            }

            return "";
        }
        #endregion
    }
}
