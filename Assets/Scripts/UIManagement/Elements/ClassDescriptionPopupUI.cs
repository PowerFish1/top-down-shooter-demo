using Powerfish.ClassSystem;
using Powerfish.ClassSystem.Effects;
using Powerfish.EntitySystem.Character.Data;
using Powerfish.GameManagement.CharacterSelection;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Powerfish.UIManagement.Elements
{
    public class ClassDescriptionPopupUI : MonoBehaviour
    {
        [field: Header("Popup UI Elements")]
        [field: SerializeField] public RectTransform PopupUIParent { get; private set; }
        [field: SerializeField] public Image ClassIconImage { get; private set; }
        [field: SerializeField] public TextMeshProUGUI ClassNameText { get ; private set; }
        [field: SerializeField] public TextMeshProUGUI ClassDescriptionText { get; private set; }
        [field: SerializeField] public RectTransform ClassThresholdsParent { get; private set; }
        [field: SerializeField] public RectTransform ClassHoldersParent { get; private set; }

        [field: Header("Sample Elements")]
        [field: SerializeField] public GameObject ClassThresholdSample { get; private set; }
        [field: SerializeField] public GameObject ClassHolderSample { get; private set; }

        private List<GameObject> createdThresholds = new List<GameObject>();
        private List<GameObject> createdHolders = new List<GameObject>();

        public void Show(D_ClassEffect classData, int currentCount)
        {
            if (classData == null) return;

            // Set basic info
            if (ClassIconImage != null && classData.classIcon != null)
                ClassIconImage.sprite = classData.classIcon;

            if (ClassNameText != null)
                ClassNameText.text = classData.className;

            if (ClassDescriptionText != null)
                ClassDescriptionText.text = classData.description;

            // Create thresholds
            CreateThresholds(classData, currentCount);

            // Create class holders
            CreateClassHolders(classData);

            // Show popup
            PopupUIParent.gameObject.SetActive(true);
        }

        public void Hide()
        {
            PopupUIParent.gameObject.SetActive(false);
            ClearThresholds();
            ClearHolders();
        }

        private void CreateThresholds(D_ClassEffect classData, int currentCount)
        {
            ClearThresholds();

            // Get all threshold data using reflection (similar to GetAllThresholdCounts)
            var allThresholdData = GetAllThresholdData(classData);
            if (allThresholdData.Count == 0) return;

            foreach (var threshold in allThresholdData)
            {
                GameObject thresholdObj = Instantiate(ClassThresholdSample, ClassThresholdsParent);
                thresholdObj.SetActive(true);

                TextMeshProUGUI thresholdText = thresholdObj.GetComponent<TextMeshProUGUI>();
                if (thresholdText != null)
                {
                    string bonusText = $"({threshold.RequiredCount}) {threshold.BonusAmount}<sprite name=\"{threshold.TargetStat}Icon\">";
                    thresholdText.text = bonusText;

                    // Set color based on whether threshold is active
                    bool isActive = currentCount >= threshold.RequiredCount;
                    Color textColor = isActive ? Color.white : new Color(0.5f, 0.5f, 0.5f);
                    thresholdText.color = textColor;
                }

                createdThresholds.Add(thresholdObj);
            }
        }

        private List<ThresholdData> GetAllThresholdData(D_ClassEffect classData)
        {
            var allThresholds = new List<ThresholdData>();

            foreach (var effectData in classData.effectDependencyList)
            {
                // Use reflection to get threshold data from any EffectDependency<T> where T : ThresholdData
                var effectType = effectData.GetType();
                var baseType = effectType.BaseType;

                if (baseType != null && baseType.IsGenericType && baseType.GetGenericTypeDefinition() == typeof(EffectDependency<>))
                {
                    var thresholdType = baseType.GetGenericArguments()[0];
                    if (typeof(ThresholdData).IsAssignableFrom(thresholdType))
                    {
                        var method = effectType.GetMethod("GetAllThresholdData");
                        if (method != null)
                        {
                            var thresholdDataArray = method.Invoke(effectData, null) as ThresholdData[];
                            if (thresholdDataArray != null)
                            {
                                allThresholds.AddRange(thresholdDataArray.Where(t => t != null));
                            }
                        }
                    }
                }
            }

            // Sort by RequiredCount
            return allThresholds.OrderBy(t => t.RequiredCount).ToList();
        }

        private void CreateClassHolders(D_ClassEffect classData)
        {
            ClearHolders();

            if (CharacterSelectionManager.Instance == null) return;

            var characterRegistry = CharacterSelectionManager.Instance.CharacterRegistryData;
            if (characterRegistry == null) return;

            // Filter characters that have this class and sort by rarity
            var charactersWithClass = characterRegistry.AllCharacters
                .Where(character => character.CharacterClasses != null && character.CharacterClasses.Contains(classData))
                .OrderBy(character => character.CharacterRarity)
                .ToList();

            foreach (var character in charactersWithClass)
            {
                GameObject holderObj = Instantiate(ClassHolderSample, ClassHoldersParent);
                holderObj.SetActive(true);

                // Get parent image (rarity background)
                Image rarityBackgroundImage = holderObj.GetComponent<Image>();
                if (rarityBackgroundImage != null)
                {
                    rarityBackgroundImage.color = character.GetRarityColor();
                }

                // Get child image (character icon)
                Image iconImage = holderObj.transform.GetChild(0)?.GetComponent<Image>();
                if (iconImage != null && character.CharacterIcon != null)
                {
                    iconImage.sprite = character.CharacterIcon;
                }

                createdHolders.Add(holderObj);
            }
        }

        private void ClearThresholds()
        {
            foreach (var threshold in createdThresholds)
            {
                if (threshold != null)
                    Destroy(threshold);
            }
            createdThresholds.Clear();
        }

        private void ClearHolders()
        {
            foreach (var holder in createdHolders)
            {
                if (holder != null)
                    Destroy(holder);
            }
            createdHolders.Clear();
        }
    }
}
