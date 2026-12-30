using Powerfish.EntitySystem._Player;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Powerfish.UIManagement.Elements
{
    public class GoldDescriptionPopupUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Popup UI Elements")]
        [SerializeField] private RectTransform popupUIParent;
        [SerializeField] private TextMeshProUGUI potentialTotalIncomeText;
        [SerializeField] private TextMeshProUGUI passiveIncomeText;
        [SerializeField] private TextMeshProUGUI bonusSavingsText;

        private const string PotentialTotalIncomeLabel = "Potential Total Income<size=250%> <sprite=8></size> ";
        private const string PassiveIncomeLabel = "Passive Income<size=250%> <sprite=8></size> ";
        private const string BonusSavingsLabel = "Bonus Savings<size=250%> <sprite=8></size> ";

        private int PassiveIncomeAmount => _Player.GOLD_PER_WAVE;
        private int BonusSavingsAmount => _Player.Instance.CalculateBonusGold(_Player.Instance.TotalGold);
        private int PotentialTotalIncomeAmount => PassiveIncomeAmount + BonusSavingsAmount;

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (eventData.pointerEnter == null) return;

            popupUIParent.gameObject.SetActive(true);
            potentialTotalIncomeText.text = $"{PotentialTotalIncomeLabel}{PotentialTotalIncomeAmount}";
            passiveIncomeText.text = $"{PassiveIncomeLabel}{PassiveIncomeAmount}";
            bonusSavingsText.text = $"{BonusSavingsLabel}{BonusSavingsAmount}";
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            popupUIParent.gameObject.SetActive(false);
        }
    }
}
