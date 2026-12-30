using Powerfish.EntitySystem.Character.Data;
using Powerfish.LevelManagement;
using Powerfish.MarketManagement;
using Powerfish.UIManagement.Elements;
using TMPro;
using Powerfish.EntitySystem._Player;
using UnityEngine;
using UnityEngine.UI;


namespace Powerfish.UIManagement.Controllers
{
    public class PlayerMarketPanelController : MonoBehaviour
    {
        [field: SerializeField] public MarketCardUI[] MarketCardUIs { get; private set; } = new MarketCardUI[5];
        [SerializeField] private TextMeshProUGUI currentLevelText;
        [SerializeField] private TextMeshProUGUI xpText;
        [SerializeField] private TextMeshProUGUI[] characterChancesTexts = new TextMeshProUGUI[4];
        [SerializeField] private TextMeshProUGUI goldText;
        [SerializeField] private SellingArea sellingArea;
        [SerializeField] private Image lockCurrentPageButtonImage;
        [SerializeField] private Sprite lockCurrentPageSprite;
        [SerializeField] private Sprite lockedSprite;

        private D_Character[] marketCharacters = new D_Character[5];

        private bool freeRefreshAvailable = true;
        private bool isPageLocked = false;


        private void Start()
        {
            _Player.Instance.OnLevelUp += UpdateUIElements;
            _Player.Instance.OnXPGained += UpdateXPUI;
            _Player.Instance.OnGoldChanged += UpdateGoldUI;

            LevelManagement.LevelManager.Instance.OnLevelStatusChanged += HandleLevelStatusChanged;

            RefreshPageButton();
            UpdateUIElements();
        }

        private void HandleLevelStatusChanged(LevelStates status)
        {
            // Reset lock button when game restarts/resets
            if (status == LevelStates.NotActive || status == LevelStates.Active || status == LevelStates.Failed || status == LevelStates.Win)
            {
                ResetLockButton();
            }

            if (status == LevelStates.WaitingForStart)
            {
                freeRefreshAvailable = true;

                if (!isPageLocked)
                {
                    RefreshPageButton();
                    UpdateUIElements();
                }
            }
        }

        /// <summary>
        /// Reset the lock button to unlocked state
        /// </summary>
        private void ResetLockButton()
        {
            isPageLocked = false;
            lockCurrentPageButtonImage.sprite = lockCurrentPageSprite;
        }

        private void UpdateUIElements()
        {
            UpdateLevelUI();
            UpdateXPUI();
            UpdateGoldUI();
            UpdateCharacterChancesUI();
        }

        

        public void BuyXPButton()
        {
            _Player.Instance.BuyXP();
        }

        public void RefreshPageButton()
        {
            D_Character[] page;

            if (freeRefreshAvailable)
            {
                freeRefreshAvailable = false;
                
                page = MarketController.Instance.RefreshMarket(true);
            }
            else
            {
                page = MarketController.Instance.RefreshMarket();
                LockCurrentPageButton();
            }
               
            if (page[0] == null)
            {
                return;
            }
            marketCharacters = page;


            for (int i = 0; i < MarketCardUIs.Length; i++)
            {
                MarketCardUIs[i].BuyCardButton.interactable = true;
                MarketCardUIs[i].DisabledDemonstratorImage.gameObject.SetActive(false);
                MarketCardUIs[i].SetCharacterData(marketCharacters[i]);
            }
        }

        public void LockCurrentPageButton()
        {
            isPageLocked = !isPageLocked;

            if (isPageLocked)
            {
                lockCurrentPageButtonImage.sprite = lockedSprite;
            }
            else if (!isPageLocked)
            {
                lockCurrentPageButtonImage.sprite = lockCurrentPageSprite;
            }
        }

        private void UpdateCharacterChancesUI()
        {
            for (int i = 0; i < characterChancesTexts.Length; i++)
            {
                characterChancesTexts[i].text = $"{MarketController.Instance.rollingCharacterProbablities[_Player.Instance.Level][i]}%";
            }
        }

        private void UpdateGoldUI()
        {
            goldText.text = _Player.Instance.TotalGold.ToString();
        }

        private void UpdateXPUI()
        {
            var player = _Player.Instance;
            int level = player.Level;
            int currentXP = player.TotalXP - player.totalXPThresholds[level - 1];
            int requiredXP = player.xpRequiredPerLevel[level];
            xpText.text = $"{currentXP}/{requiredXP} XP";
        }

        private void UpdateLevelUI()
        {
            currentLevelText.text = $"Lv.{_Player.Instance.Level.ToString()}";
        }

        private void OnDestroy()
        {
            _Player.Instance.OnLevelUp -= UpdateUIElements;
            _Player.Instance.OnXPGained -= UpdateXPUI;
            _Player.Instance.OnGoldChanged -= UpdateGoldUI;

            LevelManagement.LevelManager.Instance.OnLevelStatusChanged -= HandleLevelStatusChanged;
        }
    }
}
