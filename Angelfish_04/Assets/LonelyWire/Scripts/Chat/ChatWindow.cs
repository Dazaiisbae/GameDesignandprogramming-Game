using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// The Messenger window. Shows the conversation and your reply buttons.
// All the logic lives in ChatManager; this only draws it.
namespace LonelyWire
{
    public class ChatWindow : AppWindow
    {
        [Header("Messenger")]
        public GameObject hintBar;
        public TextMeshProUGUI hintText;
        public TextMeshProUGUI logText;
        public ScrollRect scroll;
        public TextMeshProUGUI typingText;
        public RectTransform choicesRoot;

        string shownChoices = "";

        public override void OnOpened() { shownChoices = null; Refresh(); }

        public void Refresh()
        {
            var cm = ChatManager.I;
            var sb = new StringBuilder();
            foreach (var m in cm.log)
            {
                if (m.who == "sys") sb.Append("<color=#6a7ba3><i>").Append(UIKit.Plain(m.text)).Append("</i></color>\n");
                else if (m.who == "a") sb.Append("<color=#c2187c><b>angelfish_04:</b></color> ").Append(UIKit.Plain(m.text)).Append("\n");
                else sb.Append(m.ghost ? "<color=#7a7a7a><b>nightmoth:</b></color> " : "<color=#3f6ee0><b>nightmoth:</b></color> ")
                        .Append(UIKit.Plain(m.text)).Append("\n");
            }
            logText.text = sb.ToString();
            typingText.text = cm.typing ? "angelfish_04 is typing..." : "";
            hintBar.SetActive(cm.waiting != null);
            hintText.text = cm.task;
            if (isActiveAndEnabled) StartCoroutine(ScrollToBottom());

            // Only rebuild the reply buttons when they actually change.
            string key = cm.choices != null ? string.Join("|", System.Array.ConvertAll(cm.choices, o => o.text)) : cm.chatDone ? "#logoff" : "";
            if (key == shownChoices) return;
            shownChoices = key;
            UIKit.Clear(choicesRoot);
            if (cm.choices != null)
            {
                foreach (var o in cm.choices)
                {
                    var opt = o;
                    UIKit.MakeButton(choicesRoot, o.text, 24, Palette.Gloss, Palette.Ink, () => ChatManager.I.Choose(opt), 60);
                }
            }
            else if (cm.chatDone)
            {
                UIKit.MakeButton(choicesRoot, "Log off for the night", 24, Palette.Gloss, Palette.Ink, () => GameManager.I.LogOff(), 60,
                    TextAlignmentOptions.Center);
            }
            choicesRoot.gameObject.SetActive(key != "");
        }

        IEnumerator ScrollToBottom()
        {
            yield return null;
            Canvas.ForceUpdateCanvases();
            scroll.verticalNormalizedPosition = 0;
        }
    }
}
