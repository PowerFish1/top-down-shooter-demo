using Powerfish.UIManagement;
using UnityEngine;

namespace Powerfish.UnlockingSystem.Conditions
{
    public class ShooterUnlocker : UnlockCondition
    {
        private const int requiredShooterCount = 2;
        [SerializeField] private int currentShooterCount = 0;

        public override void CheckCondition()
        {
            if (currentShooterCount >= requiredShooterCount && !isConditionMet)
            {
                isConditionMet = true;
                UnlockConditionData.SetConditionDone(isConditionMet);
                UnlockCharacter();
            }

            base.CheckCondition();
        }

        public override void Initialize()
        {
            base.Initialize();

            var userUIElements = UIManager.Instance.UserUIElements;
            var playerMarketPanel = userUIElements.PlayerMarketPanel;

            foreach (var marketCard in playerMarketPanel.MarketCardUIs)
            {
                marketCard.OnCharacterBought += (characterData) =>
                {
                    if (characterData == UnlockConditionData.UnlockingCharacterData)
                    {
                        currentShooterCount++;

                        RaiseConditionCheck();
                    }
                };
            }
        }
    }
}
