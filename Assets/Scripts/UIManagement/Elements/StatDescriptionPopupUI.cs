using Powerfish.CoreSystem.CoreComponents;
using Powerfish.CoreSystem.StatSystem.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Powerfish.UIManagement.Elements
{
    public class StatDescriptionPopupUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Popup UI Elements")]
        [SerializeField] private RectTransform popupUIParent;
        [SerializeField] private Image statSlotBorderImage;
        [SerializeField] private TextMeshProUGUI statTypeText;
        [SerializeField] private TextMeshProUGUI statDescriptionText;
        [SerializeField] private TextMeshProUGUI statAmountDetailText;

        [Header("Stat Description Data")]
        [SerializeField] private D_StatDescription statDescriptionData;

        private CharacterDetailsUI characterDetailsUI;

        private const float higlightedAlpha = 0.2f;
        private float initialValueOfStat;
        private float modifyValueOfStat;
        private bool doStatHasCap;
        private float maxValueOfStat;

        private void Start()
        {
            characterDetailsUI = UIManager.Instance.UserUIElements.CharacterDetailsUI;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (eventData.pointerEnter == null) return;

            if (statDescriptionData == null)
            {
                Debug.LogWarning("Stat Description Data is not assigned.");
                return;
            }

            popupUIParent.gameObject.SetActive(true);

            statTypeText.text = statDescriptionData.StatType.ToString();
            statDescriptionText.text = statDescriptionData.Description;

            GetStatValueDetail();

            Color borderColor = statSlotBorderImage.color;
            borderColor.a = higlightedAlpha;
            statSlotBorderImage.color = borderColor;

            popupUIParent.SetParent(transform, false);
            popupUIParent.anchorMin = new Vector2(0, 1);
            popupUIParent.anchorMax = new Vector2(0, 1);
            popupUIParent.pivot = new Vector2(1, 0);
            popupUIParent.anchoredPosition = new Vector2(-3f, 3f);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            popupUIParent.gameObject.SetActive(false);
            statSlotBorderImage.color = new Color(statSlotBorderImage.color.r, statSlotBorderImage.color.g, statSlotBorderImage.color.b, 0f);
        }

        private void GetStatValueDetail()
        {
            if (characterDetailsUI.Stats != null)
            {
                var stat = characterDetailsUI.Stats.GetStat(statDescriptionData.StatType);

                var format = FormatStatValue(statDescriptionData.StatType);

                initialValueOfStat = stat.InitialValue;
                modifyValueOfStat = stat.ModifyValue;
                doStatHasCap = stat.HasCap;

                var capLabel = "";
                if (doStatHasCap)
                {
                    maxValueOfStat = stat.MaxValue;
                    capLabel = $"(Max: {format}{maxValueOfStat})";
                }

                statAmountDetailText.text = $"{format}({initialValueOfStat} + {modifyValueOfStat})\n{capLabel}";
            }
        }

        /// <summary>
        /// Format stat values appropriately based on stat type
        /// </summary>
        private string FormatStatValue(StatType statType)
        {
            return statType switch
            {
                // Percentage stats
                StatType.CritChance or StatType.Lifesteal or StatType.Dodge or StatType.ArmorPenetration => "%",

                StatType.AttackSpeed => "x",

                // Integer stats
                StatType.Health or StatType.Damage => $"",

                // Decimal stats with 1 decimal place
                _ => "",
            };
        }
    }
}
