using Powerfish.ItemSystem.Data;
using Powerfish.EntitySystem.Character;
using Powerfish.CoreSystem.CoreComponents;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Powerfish.ItemSystem.Items;

namespace Powerfish.UIManagement.Elements
{
    /// <summary>
    /// UI component for individual item slots in the items panel.
    /// Handles visualization and drag/drop repositioning.
    /// </summary>
    public class ItemSlotUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler, IDropHandler, IPointerDownHandler, IPointerUpHandler
    {
        [Header("Item Data")]
        [SerializeField] private D_Item itemData;

        [Header("UI References")]
        [SerializeField] private Image itemIconImage;
        [SerializeField] private Image backgroundImage; // For raycasting

        [Header("Popup UI Elements")]
        [SerializeField] private RectTransform popupUIParent;
        [SerializeField] private Image popupItemIconImage;
        [SerializeField] private TextMeshProUGUI itemNameText;
        [SerializeField] private TextMeshProUGUI targetText;
        [SerializeField] private TextMeshProUGUI itemDescriptionText;

        [Header("Drag Settings")]
        [SerializeField] private float scanRadius = 0.7f;

        private Canvas canvas;
        private RectTransform rectTransform;
        private CanvasGroup canvasGroup;
        private int slotIndex;

        // Drag visual
        private Image dragVisual;
        private bool isSelected = false;

        // For gizmo drawing during drag
        private Vector3 lastWorldPosition;
        private bool isDragging = false;

        // Track characters currently in range for glow effect
        private List<Transform> charactersInRange = new List<Transform>();

        public D_Item ItemData => itemData;
        public bool IsEmpty => itemData == null;
        public int SlotIndex { get => slotIndex; set => slotIndex = value; }

        // Events
        public System.Action<ItemSlotUI> OnSlotClicked;
        public System.Action<ItemSlotUI, ItemSlotUI> OnSlotSwapped; // (dragged slot, target slot)

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            canvasGroup = GetComponent<CanvasGroup>();

            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }

            // Find canvas in parents
            canvas = GetComponentInParent<Canvas>();

            // If itemIconImage not assigned, try to find it in children
            if (itemIconImage == null)
            {
                // Look for BorderImage child, then get its first Image child (the icon)
                Transform borderImage = transform.Find("BorderImage");
                if (borderImage != null)
                {
                    // Get all images and pick the one that's not the border itself
                    Image[] images = borderImage.GetComponentsInChildren<Image>();
                    if (images.Length > 0)
                    {
                        // If there are multiple images, the icon is usually the second one (index 1)
                        // If only one, use that
                        itemIconImage = images.Length > 1 ? images[1] : images[0];
                    }
                }
            }

            // Ensure we have a background image for raycasting (if not assigned, use self)
            if (backgroundImage == null)
            {
                backgroundImage = GetComponent<Image>();

                // If still null, add one
                if (backgroundImage == null)
                {
                    backgroundImage = gameObject.AddComponent<Image>();
                    backgroundImage.color = new Color(0, 0, 0, 0.01f); // Nearly invisible but raycastable
                }
            }

            // Ensure background can receive raycasts
            if (backgroundImage != null)
            {
                backgroundImage.raycastTarget = true;
            }

            // Initialize visuals
            UpdateSlotVisuals();
        }

        /// <summary>
        /// Set the item data and update the slot visuals
        /// </summary>
        public void SetItemData(D_Item data)
        {
            itemData = data;
            UpdateSlotVisuals();
        }


        /// <summary>
        /// Clear the slot
        /// </summary>
        public void ClearSlot()
        {
            itemData = null;
            UpdateSlotVisuals();
        }


        /// <summary>
        /// Update the visual representation of the slot
        /// </summary>
        [ContextMenu("Update Slot Visuals")]
        public void UpdateSlotVisuals()
        {
            if (itemData == null)
            {
                ShowEmptySlot();
            }
            else
            {
                ShowFilledSlot();
            }
        }

        /// <summary>
        /// Display empty slot state
        /// </summary>
        private void ShowEmptySlot()
        {
            // Hide item icon
            if (itemIconImage != null)
            {
                itemIconImage.enabled = false;
                itemIconImage.sprite = null;
            }
        }

        /// <summary>
        /// Display filled slot state
        /// </summary>
        private void ShowFilledSlot()
        {
            // Show and set item icon
            if (itemIconImage != null)
            {
                itemIconImage.enabled = true;
                itemIconImage.sprite = itemData.ItemIcon;
            }
        }

        #region Pointer Events

        public void OnPointerDown(PointerEventData eventData)
        {
            // Don't select empty slots
            if (IsEmpty)
                return;

            isSelected = true;

            // Hide the original icon
            if (itemIconImage != null)
            {
                itemIconImage.enabled = false;
            }

            // Create drag visual centered on cursor
            CreateDragVisual(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!isSelected)
                return;

            isSelected = false;

            // Destroy drag visual
            DestroyDragVisual();

            // Show the original icon again
            if (itemIconImage != null && itemData != null)
            {
                itemIconImage.enabled = true;
            }

            // Restore raycast state
            if (canvasGroup != null)
            {
                canvasGroup.blocksRaycasts = true;
            }
        }

        #endregion

        #region Drag and Drop Implementation

        public void OnBeginDrag(PointerEventData eventData)
        {
            // Don't drag empty slots
            if (IsEmpty)
                return;

            isDragging = true;

            // Disable raycasts on this slot so we can detect drop targets
            if (canvasGroup != null)
            {
                canvasGroup.blocksRaycasts = false;
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            // Don't drag empty slots or if not selected
            if (IsEmpty || dragVisual == null || !isSelected)
                return;

            // Ensure we have canvas reference
            if (canvas == null)
            {
                canvas = GetComponentInParent<Canvas>();
            }

            if (canvas == null)
                return;

            // Move drag visual to follow cursor (centered)
            Vector2 position;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                eventData.position,
                canvas.worldCamera,
                out position
            );

            dragVisual.GetComponent<RectTransform>().anchoredPosition = position;

            // Update world position for gizmo drawing
            Camera cam = Camera.main;
            if (cam != null)
            {
                lastWorldPosition = cam.ScreenToWorldPoint(eventData.position);
                lastWorldPosition.z = 0;

                // Update glow effects for characters in range
                UpdateCharacterGlowEffects();
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            // Don't process empty slots
            if (IsEmpty)
                return;

            isDragging = false;

            // Clear all glow effects before dropping
            ClearAllGlowEffects();

            // Try to drop item onto a character
            TryDropItemOnCharacter(eventData);

            // Note: Visual cleanup happens in OnPointerUp
        }

        /// <summary>
        /// Attempt to drop the item onto a character by raycasting to world
        /// </summary>
        private void TryDropItemOnCharacter(PointerEventData eventData)
        {
            if (itemData == null)
                return;

            // Get main camera
            Camera cam = Camera.main;
            if (cam == null)
                return;

            // Convert screen position to world position
            Vector3 worldPosition = cam.ScreenToWorldPoint(eventData.position);
            worldPosition.z = 0; // Ensure z is 0 for 2D


            // Perform circle cast to find nearby characters
            Collider2D[] hits = Physics2D.OverlapCircleAll(worldPosition, scanRadius);

            foreach (var hit in hits)
            {
                // Try to get Character component
                Character character = hit.GetComponent<Character>();

                if (character != null)
                {
                    Debug.Log("Found character: " + character.gameObject.name);

                    // Try to add item to character's inventory
                    Inventory inventory = character.Core.GetCoreComponent<Inventory>();

                    if (inventory != null && inventory.TryAddItem(itemData))
                    {
                        Debug.Log("Successfully added item to character inventory");
                        // Successfully added item, clear this slot
                        ClearSlot();
                        return;
                    }
                    else
                    {
                        Debug.Log("Failed to add item - inventory full or null");
                    }
                }
            }

        }

        public void OnDrop(PointerEventData eventData)
        {
            // Get the dragged slot from the pointer data
            GameObject draggedObject = eventData.pointerDrag;
            if (draggedObject == null)
                return;

            ItemSlotUI draggedSlot = draggedObject.GetComponent<ItemSlotUI>();

            if (draggedSlot != null && draggedSlot != this)
            {
                // Swap sibling indices in hierarchy
                int draggedIndex = draggedSlot.transform.GetSiblingIndex();
                int thisIndex = transform.GetSiblingIndex();

                draggedSlot.transform.SetSiblingIndex(thisIndex);
                transform.SetSiblingIndex(draggedIndex);

                // Also trigger event if something else needs to respond
                OnSlotSwapped?.Invoke(draggedSlot, this);
            }
        }

        #endregion

        #region Drag Visual

        /// <summary>
        /// Create a visual representation of the item being dragged, centered on cursor
        /// </summary>
        private void CreateDragVisual(PointerEventData eventData)
        {
            // Ensure we have canvas reference
            if (canvas == null)
            {
                canvas = GetComponentInParent<Canvas>();
            }

            if (canvas == null || itemData == null)
            {
                Debug.LogWarning($"Cannot create drag visual - canvas: {canvas != null}, itemData: {itemData != null}");
                return;
            }

            // Create new drag visual GameObject
            GameObject dragVisualObj = new GameObject("DragVisual");
            dragVisualObj.transform.SetParent(canvas.transform, false);
            dragVisualObj.transform.SetAsLastSibling(); // Ensure it's on top

            // Add Image component
            dragVisual = dragVisualObj.AddComponent<Image>();
            dragVisual.sprite = itemData.ItemIcon;
            dragVisual.raycastTarget = false;

            // Configure RectTransform
            RectTransform dragRect = dragVisualObj.GetComponent<RectTransform>();
            var borderRect = backgroundImage.transform.GetComponent<RectTransform>();
            dragRect.sizeDelta = borderRect.sizeDelta;

            // Add CanvasGroup to prevent raycast blocking
            CanvasGroup dragCanvasGroup = dragVisualObj.AddComponent<CanvasGroup>();
            dragCanvasGroup.blocksRaycasts = false;

            // Position at cursor
            Vector2 position;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                eventData.position,
                canvas.worldCamera,
                out position
            );
            dragRect.anchoredPosition = position;

        }

        /// <summary>
        /// Destroy the drag visual
        /// </summary>
        private void DestroyDragVisual()
        {
            if (dragVisual != null)
            {
                Destroy(dragVisual.gameObject);
                dragVisual = null;
            }
        }

        #endregion

        #region Hover Effects

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (eventData.pointerEnter == null || itemData == null) return;

            popupUIParent.gameObject.SetActive(true);
            // Update popup content
            if (popupItemIconImage != null)
                popupItemIconImage.sprite = itemData.ItemIcon;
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
            popupUIParent.anchorMin = new Vector2(1, 0);
            popupUIParent.anchorMax = new Vector2(1, 0);
            popupUIParent.pivot = new Vector2(0, 1);
            popupUIParent.anchoredPosition = new Vector2(3f, -3f);

        }

        public void OnPointerExit(PointerEventData eventData)
        {
            popupUIParent.gameObject.SetActive(false);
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

        #endregion

        #region Character Glow Effects

        /// <summary>
        /// Update glow effects for characters in scan range
        /// </summary>
        private void UpdateCharacterGlowEffects()
        {
            if (UIManager.Instance == null)
                return;

            // Find all characters with "Character" or "BenchedCharacter" tags
            GameObject[] characters = GameObject.FindGameObjectsWithTag("Character");
            GameObject[] benchedCharacters = GameObject.FindGameObjectsWithTag("BenchedCharacter");

            // Clear previous in-range list
            charactersInRange.Clear();

            // Check "Character" tagged objects
            foreach (var character in characters)
            {
                float distance = Vector3.Distance(character.transform.position, lastWorldPosition);
                if (distance <= scanRadius)
                {
                    charactersInRange.Add(character.transform);
                    EnableCharacterGlow(character, true);
                }
                else
                {
                    EnableCharacterGlow(character, false);
                }
            }

            // Check "BenchedCharacter" tagged objects
            foreach (var character in benchedCharacters)
            {
                float distance = Vector3.Distance(character.transform.position, lastWorldPosition);
                if (distance <= scanRadius)
                {
                    charactersInRange.Add(character.transform);
                    EnableCharacterGlow(character, true);
                }
                else
                {
                    EnableCharacterGlow(character, false);
                }
            }
        }

        /// <summary>
        /// Enable or disable glow effect for a specific character
        /// </summary>
        private void EnableCharacterGlow(GameObject character, bool enable)
        {
            if (UIManager.Instance == null)
                return;

            if (UIManager.Instance.entityUIElements.TryGetValue(character, out EntityUIElements elements))
            {
                if (elements.StatDashboardUI != null)
                {
                    elements.StatDashboardUI.EnableGlow(enable);
                }
            }
        }

        /// <summary>
        /// Clear all glow effects from characters
        /// </summary>
        private void ClearAllGlowEffects()
        {
            if (UIManager.Instance == null)
                return;

            // Find all characters with "Character" or "BenchedCharacter" tags
            GameObject[] characters = GameObject.FindGameObjectsWithTag("Character");
            GameObject[] benchedCharacters = GameObject.FindGameObjectsWithTag("BenchedCharacter");

            // Disable glow for all characters
            foreach (var character in characters)
            {
                EnableCharacterGlow(character, false);
            }

            foreach (var character in benchedCharacters)
            {
                EnableCharacterGlow(character, false);
            }

            charactersInRange.Clear();
        }

        #endregion

        #region Gizmos

        private void OnDrawGizmos()
        {
            if (isDragging)
            {
                // Draw the scan radius
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(lastWorldPosition, scanRadius);
            }
        }

        #endregion
    }
}
