using Powerfish.ItemSystem.Data;
using Powerfish.ItemSystem.Items;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Powerfish.UIManagement.Elements
{
    public class ItemOptionUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [field: SerializeField] public D_Item ItemData { get; private set; }

        [SerializeField] private Image itemIconImage;
        [SerializeField] private Image highlightImage;
        [SerializeField] private Button selectItemButton;

        [SerializeField] private RectTransform popupUIParent;
        [SerializeField] private Image popupItemIconImage;
        [SerializeField] private TMPro.TextMeshProUGUI popupItemNameText;
        [SerializeField] private TMPro.TextMeshProUGUI popupItemTargetText;
        [SerializeField] private TMPro.TextMeshProUGUI popupItemDescriptionText;

        public event Action OnItemDataChanged;
        public event Action<D_Item> OnItemSelected;

        private void Awake()
        {
            // Wire up the select button
            if (selectItemButton != null)
            {
                selectItemButton.onClick.AddListener(SelectItem);
            }
        }

        private void OnEnable()
        {
            OnItemDataChanged += UpdateUI;
            UpdateUI();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (eventData.pointerEnter == null || ItemData == null) return;

            // Update popup UI with item data
            UpdatePopupUI();

            popupUIParent.gameObject.SetActive(true);
            highlightImage.gameObject.SetActive(true);

            popupUIParent.SetParent(transform, false);
            popupUIParent.anchorMin = new Vector2(0.5f, 0);
            popupUIParent.anchorMax = new Vector2(0.5f, 0);
            popupUIParent.pivot = new Vector2(0, 1);
            popupUIParent.anchoredPosition = new Vector2(0, -5f);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            popupUIParent.gameObject.SetActive(false);
            highlightImage.gameObject.SetActive(false);
        }

        public void SetItemData(D_Item itemData)
        {
            ItemData = itemData;

            OnItemDataChanged?.Invoke();
        }

        private void UpdateUI()
        {
            if (ItemData != null)
            {
                itemIconImage.sprite = ItemData.ItemIcon;
            }
            else
            {
                itemIconImage.sprite = null;
            }
        }

        private void UpdatePopupUI()
        {
            if (ItemData != null)
            {
                popupItemIconImage.sprite = ItemData.ItemIcon;
                popupItemNameText.text = ItemData.ItemName;
                popupItemTargetText.text = GetItemBonusText(ItemData);
                popupItemDescriptionText.text = ItemData.Description;
            }
            else
            {
                popupItemIconImage.sprite = null;
                popupItemNameText.text = string.Empty;
                popupItemTargetText.text = string.Empty;
                popupItemDescriptionText.text = string.Empty;
            }
        }

        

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

        /// <summary>
        /// Called when the select button is clicked
        /// </summary>
        private void SelectItem()
        {
            if (ItemData == null)
            {
                Debug.LogWarning("Cannot select item - ItemData is null!");
                return;
            }

            Debug.Log($"Item '{ItemData.ItemName}' selected!");
            OnItemSelected?.Invoke(ItemData);
        }

        private void OnDisable()
        {
            OnItemDataChanged -= UpdateUI;
        }

        private void OnDestroy()
        {
            // Clean up button listener
            if (selectItemButton != null)
            {
                selectItemButton.onClick.RemoveListener(SelectItem);
            }
        }
    }
}
