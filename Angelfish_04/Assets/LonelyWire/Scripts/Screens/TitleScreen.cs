using UnityEngine;
using UnityEngine.UI;
using TMPro;

// The title screen: Begin / New game, Continue, and endings found.
namespace LonelyWire
{
    public class TitleScreen : MonoBehaviour
    {
        public Button beginButton;
        public TextMeshProUGUI beginLabel;
        public Button continueButton;
        public TextMeshProUGUI continueLabel;
        public TextMeshProUGUI foundText;

        void Awake()
        {
            beginButton.onClick.AddListener(() => GameManager.I.NewGame());
            continueButton.onClick.AddListener(() => GameManager.I.ContinueGame());
        }

        public void Show()
        {
            gameObject.SetActive(true);
            bool hasSave = SaveSystem.HasSave();
            continueButton.gameObject.SetActive(hasSave);
            if (hasSave) continueLabel.text = "Continue (Night " + SaveSystem.LoadGame().night + ")";
            beginLabel.text = hasSave ? "New game" : "Begin";
            int found = SaveSystem.EndingCount();
            foundText.text = (found > 0 ? "Endings found: " + found + " of " + GameText.TotalEndings + "\n" : "") + "Headphones help.";
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
