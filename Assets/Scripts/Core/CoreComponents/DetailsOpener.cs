using Powerfish.EntitySystem._Player;
using Powerfish.EntitySystem.Character;
using Powerfish.UIManagement;
using Powerfish.UIManagement.Elements;

namespace Powerfish.CoreSystem.CoreComponents
{
    public class DetailsOpener : CoreComponent
    {
        private CharacterDetailsUI characterDetailsUI;

        private bool isCharacterDetailsOpen = false;

        protected override void Awake()
        {
            base.Awake();

            _Player.Instance.InputHandler.OnRightClickToCharacter += OpenDetailsPanel;
            _Player.Instance.InputHandler.OnLeftClick += CloseDetailsPanel;
            characterDetailsUI = UIManager.Instance.UserUIElements.CharacterDetailsUI;
        }

        private void OpenDetailsPanel(Character clickedCharacter)
        {
            if (clickedCharacter != null)
            {
                characterDetailsUI.BuildCard(clickedCharacter);

                UIManager.Instance.ShowCharacterDetailsUI(true);
                isCharacterDetailsOpen = true;
            }
            else if (clickedCharacter == null)
            {
                UIManager.Instance.ShowCharacterDetailsUI(false);
                isCharacterDetailsOpen = false;
            }
        }

        private void CloseDetailsPanel()
        {
            if (isCharacterDetailsOpen)
            {
                UIManager.Instance.ShowCharacterDetailsUI(false);
                isCharacterDetailsOpen = false;
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            if (_Player.Instance != null && _Player.Instance.InputHandler != null)
            {
                _Player.Instance.InputHandler.OnRightClickToCharacter -= OpenDetailsPanel;
                _Player.Instance.InputHandler.OnLeftClick -= CloseDetailsPanel;
            }
        }
    }
}
